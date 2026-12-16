using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// SR-15, NFR-3: staff and the manager see who changed an application's status, when and why; nobody can change it.
public class ApplicationHistoryEndpointTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public ApplicationHistoryEndpointTests(PetAdoptionApiFactory factory)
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

    // Adds an Available animal and a Submitted application for it.
    private async Task<Guid> AddApplication()
    {
        var animal = Animal.Create($"Animal-{Guid.NewGuid():N}", "Cat", 2, "Female", "Healthy");
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", "history@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        db.Applications.Add(application);
        await db.SaveChangesAsync();
        return application.Id;
    }

    [Theory]
    [InlineData("Staff")]
    [InlineData("Manager")]
    public async Task Staff_and_the_manager_see_the_whole_history_in_order(string role)
    {
        var id = await AddApplication();
        await ClientAs("Manager").PostAsync($"/applications/{id}/review", null);
        await ClientAs("Manager").PostAsJsonAsync($"/applications/{id}/reject", new { reason = "No garden" });

        var response = await ClientAs(role).GetAsync($"/applications/{id}/history");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var history = await response.Content.ReadFromJsonAsync<List<StatusChangeResponse>>(Json);
        Assert.Collection(history!,
            line =>
            {
                Assert.Null(line.From);
                Assert.Equal(ApplicationStatus.Submitted, line.To);
                Assert.Equal("Applicant", line.Actor);
            },
            line =>
            {
                Assert.Equal(ApplicationStatus.Submitted, line.From);
                Assert.Equal(ApplicationStatus.UnderReview, line.To);
                Assert.Equal("Manager", line.Actor);
            },
            line =>
            {
                Assert.Equal(ApplicationStatus.UnderReview, line.From);
                Assert.Equal(ApplicationStatus.Rejected, line.To);
                Assert.Equal("Manager", line.Actor);
                Assert.Equal("No garden", line.Reason);
            });
        Assert.True(history![0].At <= history[1].At && history[1].At <= history[2].At);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Applicant")]
    [InlineData("Volunteer")]
    public async Task Applicants_and_volunteers_cannot_see_the_history(string? role)
    {
        var id = await AddApplication();

        var response = await ClientAs(role).GetAsync($"/applications/{id}/history");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task History_of_an_unknown_application_is_not_found()
    {
        var response = await ClientAs("Manager").GetAsync($"/applications/{Guid.NewGuid()}/history");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task History_cannot_be_changed_or_deleted_through_the_api()
    {
        var id = await AddApplication();
        var manager = ClientAs("Manager");

        var put = await manager.PutAsJsonAsync($"/applications/{id}/history", new { });
        var delete = await manager.DeleteAsync($"/applications/{id}/history");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, put.StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, delete.StatusCode);
    }
}
