using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// NFR-2, SR-20: only staff and the manager see the applicant's contact details.
public class ApplicationDetailsEndpointTests : IClassFixture<PetAdoptionApiFactory>
{
    private const string Phone = "555-0132";
    private const string Email = "contact@example.com";

    private readonly PetAdoptionApiFactory _factory;

    public ApplicationDetailsEndpointTests(PetAdoptionApiFactory factory)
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

    private async Task<Guid> AddApplication()
    {
        var animal = Animal.Create($"Animal-{Guid.NewGuid():N}", "Dog", 3, "Male", "Healthy");
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Contact Applicant", Phone, Email, "7 Garden Road", "House", "None",
            "Had a dog before", "Lives near a park"));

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
    public async Task Staff_and_the_manager_see_the_applicants_contact_details(string role)
    {
        var id = await AddApplication();

        var response = await ClientAs(role).GetAsync($"/applications/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(id, body.GetProperty("id").GetGuid());
        Assert.Equal("Contact Applicant", body.GetProperty("name").GetString());
        Assert.Equal(Phone, body.GetProperty("phone").GetString());
        Assert.Equal(Email, body.GetProperty("email").GetString());
        Assert.Equal("7 Garden Road", body.GetProperty("address").GetString());
    }

    [Theory]
    [InlineData("Volunteer")]
    [InlineData("Applicant")]
    [InlineData(null)]
    public async Task Other_roles_are_refused_and_get_no_contact_details(string? role)
    {
        var id = await AddApplication();

        var response = await ClientAs(role).GetAsync($"/applications/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(Phone, body);
        Assert.DoesNotContain(Email, body);
    }
}
