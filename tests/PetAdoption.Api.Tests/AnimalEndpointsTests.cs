using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Animals;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

public class AnimalEndpointsTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public AnimalEndpointsTests(PetAdoptionApiFactory factory)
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

    private static CreateAnimalRequest Luna(string name = "Luna") =>
        new(name, "Cat", 2, "Female", "Healthy", PhotoUrl: "https://example.org/luna.jpg");

    [Fact]
    public async Task Staff_adds_an_animal_and_it_appears_in_the_list()
    {
        var staff = ClientAs("Staff");

        var response = await staff.PostAsJsonAsync("/animals", Luna("Luna-list"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AnimalResponse>(Json);
        Assert.Equal(AnimalStatus.Available, created!.Status);

        var list = await staff.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        Assert.Contains(list!, a => a.Id == created.Id);

        var single = await staff.GetFromJsonAsync<AnimalResponse>($"/animals/{created.Id}", Json);
        Assert.Equal("Luna-list", single!.Name);
    }

    [Fact]
    public async Task Animal_without_a_name_is_rejected_and_not_saved()
    {
        var staff = ClientAs("Staff");
        var before = await staff.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);

        var response = await staff.PostAsJsonAsync("/animals", Luna(name: ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var after = await staff.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        Assert.Equal(before!.Count, after!.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Applicant")]
    [InlineData("Volunteer")]
    public async Task Only_staff_and_manager_can_add_animals(string? role)
    {
        var response = await ClientAs(role).PostAsJsonAsync("/animals", Luna("Luna-forbidden"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Manager_can_add_an_animal()
    {
        var response = await ClientAs("Manager").PostAsJsonAsync("/animals", Luna("Luna-manager"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Applicants_see_only_available_animals_and_staff_see_all()
    {
        var available = Animal.Create("Max-available", "Dog", 3, "Male", "Healthy");
        var adopted = Animal.Create("Pamuk-adopted", "Cat", 5, "Female", "Healthy");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.AddRange(available, adopted);
            db.Entry(adopted).Property(a => a.Status).CurrentValue = AnimalStatus.Adopted;
            await db.SaveChangesAsync();
        }

        var applicantList = await ClientAs(null).GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        var staffList = await ClientAs("Staff").GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        var volunteerList = await ClientAs("Volunteer").GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);

        Assert.Contains(applicantList!, a => a.Id == available.Id);
        Assert.DoesNotContain(applicantList!, a => a.Id == adopted.Id);
        Assert.Contains(staffList!, a => a.Id == adopted.Id);
        Assert.Contains(volunteerList!, a => a.Id == adopted.Id);
    }

    [Fact]
    public async Task Unknown_animal_id_returns_not_found()
    {
        var response = await ClientAs(null).GetAsync($"/animals/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Animal_without_an_age_is_rejected_and_not_saved()
    {
        var staff = ClientAs("Staff");
        var before = await staff.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);

        var response = await staff.PostAsJsonAsync("/animals",
            new { name = "Luna-no-age", species = "Cat", gender = "Female", healthStatus = "Healthy" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var after = await staff.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        Assert.Equal(before!.Count, after!.Count);
    }

    [Fact]
    public async Task Too_long_name_gives_bad_request()
    {
        var response = await ClientAs("Staff").PostAsJsonAsync("/animals", Luna(new string('a', 101)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_role_is_treated_as_an_applicant()
    {
        var adopted = Animal.Create("Boncuk-adopted", "Cat", 4, "Male", "Healthy");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(adopted);
            db.Entry(adopted).Property(a => a.Status).CurrentValue = AnimalStatus.Adopted;
            await db.SaveChangesAsync();
        }

        var admin = ClientAs("Admin");

        var list = await admin.GetFromJsonAsync<List<AnimalResponse>>("/animals", Json);
        Assert.DoesNotContain(list!, a => a.Id == adopted.Id);

        var add = await admin.PostAsJsonAsync("/animals", Luna("Luna-admin"));
        Assert.Equal(HttpStatusCode.Forbidden, add.StatusCode);
    }
}
