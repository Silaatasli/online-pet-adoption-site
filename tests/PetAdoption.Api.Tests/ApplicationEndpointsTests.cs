using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

public class ApplicationEndpointsTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public ApplicationEndpointsTests(PetAdoptionApiFactory factory)
    {
        _factory = factory;
    }

    private HttpClient ClientAs(string? role)
    {
        var client = _factory.CreateClient();
        if (role is not null)
            client.DefaultRequestHeaders.Add("X-Role", role);
        return client;
    }

    private async Task<Guid> AddAnimal(string name, AnimalStatus status = AnimalStatus.Available)
    {
        var animal = Animal.Create(name, "Cat", 2, "Female", "Healthy");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        db.Entry(animal).Property(a => a.Status).CurrentValue = status;
        await db.SaveChangesAsync();
        return animal.Id;
    }

    private async Task<int> ApplicationCount(Guid animalId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        return await db.Applications.CountAsync(a => a.AnimalId == animalId);
    }

    private static SubmitApplicationRequest ApplicationFor(Guid animalId, string email = "applicant@example.com") =>
        new(animalId, "Test Applicant", "555-0100", email, "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly");

    [Fact]
    public async Task Applicant_submits_an_application_for_an_available_animal_and_it_is_saved()
    {
        var animalId = await AddAnimal("Luna-apply");

        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications", ApplicationFor(animalId));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ApplicationResponse>(Json);
        Assert.Equal(ApplicationStatus.Submitted, created!.Status);
        Assert.Equal(animalId, created.AnimalId);
        Assert.Equal(1, await ApplicationCount(animalId));
    }

    [Theory]
    [InlineData(AnimalStatus.NotAvailable)]
    [InlineData(AnimalStatus.Pending)]
    [InlineData(AnimalStatus.Adopted)]
    public async Task Application_for_an_animal_that_is_not_available_is_rejected_and_not_saved(AnimalStatus status)
    {
        var animalId = await AddAnimal($"Max-{status}", status);

        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications", ApplicationFor(animalId));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await ApplicationCount(animalId));
    }

    [Fact]
    public async Task Application_with_a_missing_field_is_rejected_and_not_saved()
    {
        var animalId = await AddAnimal("Luna-missing-phone");

        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications",
            ApplicationFor(animalId) with { Phone = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await ApplicationCount(animalId));
    }

    [Fact]
    public async Task Second_open_application_from_the_same_applicant_for_the_same_animal_is_rejected()
    {
        var animalId = await AddAnimal("Luna-twice");
        var applicant = ClientAs("Applicant");
        await applicant.PostAsJsonAsync("/applications", ApplicationFor(animalId, "same@example.com"));

        var second = await applicant.PostAsJsonAsync("/applications", ApplicationFor(animalId, "SAME@example.com"));

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(1, await ApplicationCount(animalId));
    }

    [Fact]
    public async Task Same_applicant_can_apply_for_a_different_animal()
    {
        var first = await AddAnimal("Luna-first");
        var second = await AddAnimal("Max-second");
        var applicant = ClientAs("Applicant");
        await applicant.PostAsJsonAsync("/applications", ApplicationFor(first, "two@example.com"));

        var response = await applicant.PostAsJsonAsync("/applications", ApplicationFor(second, "two@example.com"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Different_applicants_can_apply_for_the_same_animal()
    {
        var animalId = await AddAnimal("Luna-popular");
        var client = ClientAs("Applicant");
        await client.PostAsJsonAsync("/applications", ApplicationFor(animalId, "first@example.com"));

        var response = await client.PostAsJsonAsync("/applications", ApplicationFor(animalId, "second@example.com"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(2, await ApplicationCount(animalId));
    }

    [Fact]
    public async Task Application_for_an_unknown_animal_returns_not_found()
    {
        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications", ApplicationFor(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("Staff")]
    [InlineData("Manager")]
    [InlineData("Volunteer")]
    public async Task Only_applicants_can_submit_applications(string role)
    {
        var animalId = await AddAnimal($"Luna-{role}");

        var response = await ClientAs(role).PostAsJsonAsync("/applications", ApplicationFor(animalId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(0, await ApplicationCount(animalId));
    }
}
