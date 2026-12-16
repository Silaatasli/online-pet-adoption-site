using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// SR-23 and NFR-2: the applicant follows their own application, identified by email (A-9).
public class ApplicantStatusEndpointTests : IClassFixture<PetAdoptionApiFactory>
{
    private readonly PetAdoptionApiFactory _factory;

    public ApplicantStatusEndpointTests(PetAdoptionApiFactory factory)
    {
        _factory = factory;
    }

    private static Animal NewAnimal() => Animal.Create($"Luna-{Guid.NewGuid():N}", "Cat", 2, "Female", "Healthy");

    private static AdoptionApplication NewApplication(Guid animalId, string email) =>
        AdoptionApplication.Submit(animalId, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", email, "1 Test Street", "Apartment", "None", "Had a cat before",
            "Calm and friendly"));

    private async Task Save(Animal animal, AdoptionApplication application, Placement? placement = null)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        db.Applications.Add(application);
        if (placement is not null)
            db.Placements.Add(placement);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task Applicant_sees_the_label_of_their_own_application_without_contact_data()
    {
        var animal = NewAnimal();
        var application = NewApplication(animal.Id, "owner@example.com");
        await Save(animal, application);

        var response = await _factory.CreateClient()
            .GetAsync($"/applications/{application.Id}/status?email=OWNER@example.com");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var status = await response.Content.ReadFromJsonAsync<ApplicantStatusResponse>();
        Assert.Equal("Received", status!.Label);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("555-0100", body);
        Assert.DoesNotContain("1 Test Street", body);
    }

    [Fact]
    public async Task Rejected_application_shows_the_reason_to_the_applicant()
    {
        var animal = NewAnimal();
        var application = NewApplication(animal.Id, "rejected@example.com");
        application.StartReview(Actors.Staff);
        application.Reject("The home is too small for a large dog.");
        await Save(animal, application);

        var status = await _factory.CreateClient().GetFromJsonAsync<ApplicantStatusResponse>(
            $"/applications/{application.Id}/status?email=rejected@example.com");

        Assert.Equal("Rejected", status!.Label);
        Assert.Equal("The home is too small for a large dog.", status.RejectionReason);
    }

    [Fact]
    public async Task Applicant_sees_adoption_completed_when_the_placement_is_finalized()
    {
        var animal = NewAnimal();
        var application = NewApplication(animal.Id, "adopter@example.com");
        application.StartReview(Actors.Staff);
        application.Approve();
        var placement = Placement.Create(application);
        placement.RecordVisit(new DateOnly(2026, 12, 16), VisitResult.Passed, null);
        placement.MarkFinalized(animal);
        await Save(animal, application, placement);

        var status = await _factory.CreateClient().GetFromJsonAsync<ApplicantStatusResponse>(
            $"/applications/{application.Id}/status?email=adopter@example.com");

        Assert.Equal("Adoption completed", status!.Label);
    }

    [Fact]
    public async Task Someone_else_cannot_see_the_application()
    {
        var animal = NewAnimal();
        var application = NewApplication(animal.Id, "private@example.com");
        await Save(animal, application);

        var response = await _factory.CreateClient()
            .GetAsync($"/applications/{application.Id}/status?email=someone-else@example.com");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.DoesNotContain("Received", await response.Content.ReadAsStringAsync());
    }
}
