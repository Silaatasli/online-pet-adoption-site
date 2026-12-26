using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// NFR-2, SR-20: only staff and the manager see the applicant's contact details and answers.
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

    private async Task<Guid> AddAnimal()
    {
        var animal = Animal.Create($"Animal-{Guid.NewGuid():N}", "Dog", 3, "Male", "Healthy");

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        await db.SaveChangesAsync();
        return animal.Id;
    }

    // Submits an application through the API and checks that the response has no applicant data.
    private async Task<Guid> Submit()
    {
        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications", new
        {
            animalId = await AddAnimal(),
            name = "Contact Applicant",
            phone = Phone,
            email = Email,
            address = "7 Garden Road",
            homeType = "House",
            otherPets = "None",
            experience = "Had a dog before",
            reason = "Lives near a park"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await AssertNoContactDetails(response);
        return JsonDocument.Parse(body).RootElement.GetProperty("id").GetGuid();
    }

    private static async Task<string> AssertNoContactDetails(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(Phone, body);
        Assert.DoesNotContain(Email, body);
        Assert.DoesNotContain("7 Garden Road", body);
        AssertNoAnswers(body);
        return body;
    }

    private static void AssertNoAnswers(string body)
    {
        Assert.DoesNotContain("homeType", body);
        Assert.DoesNotContain("otherPets", body);
        Assert.DoesNotContain("Had a dog before", body);
        Assert.DoesNotContain("Lives near a park", body);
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
    [InlineData("Staff")]
    [InlineData("Manager")]
    public async Task Staff_and_the_manager_see_the_applicants_answers(string role)
    {
        var id = await AddApplication();

        var response = await ClientAs(role).GetAsync($"/applications/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        var answers = new[] { "homeType", "otherPets", "experience", "reason" }
            .Select(field => body.TryGetProperty(field, out var value) ? value.GetString() : null);
        Assert.Equal(new[] { "House", "None", "Had a dog before", "Lives near a park" }, answers);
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
        AssertNoAnswers(body);
    }

    [Fact]
    public async Task Unknown_application_gives_404()
    {
        var response = await ClientAs("Staff").GetAsync($"/applications/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Other_application_endpoints_do_not_return_contact_details()
    {
        var approved = await Submit();
        var review = await ClientAs("Staff").PostAsync($"/applications/{approved}/review", null);
        Assert.Equal(HttpStatusCode.OK, review.StatusCode);
        await AssertNoContactDetails(review);
        var approve = await ClientAs("Manager").PostAsync($"/applications/{approved}/approve", null);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        await AssertNoContactDetails(approve);

        var rejected = await Submit();
        await ClientAs("Staff").PostAsync($"/applications/{rejected}/review", null);
        var reject = await ClientAs("Manager").PostAsJsonAsync($"/applications/{rejected}/reject",
            new { reason = "No garden" });
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        await AssertNoContactDetails(reject);

        var withdrawn = await Submit();
        var withdraw = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{withdrawn}/withdraw",
            new { email = Email });
        Assert.Equal(HttpStatusCode.OK, withdraw.StatusCode);
        await AssertNoContactDetails(withdraw);
    }
}
