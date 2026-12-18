using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// PA-19, SR-8: the database itself refuses a second open application from the same applicant for the same animal,
// so the rule holds even when the API check is skipped or two requests pass it at the same moment.
public class OpenApplicationDatabaseRuleTests : IClassFixture<PetAdoptionApiFactory>
{
    private readonly PetAdoptionApiFactory _factory;

    public OpenApplicationDatabaseRuleTests(PetAdoptionApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("ayse.db@example.com", "ayse.db@example.com")]
    [InlineData("ayse.case@example.com", " Ayse.Case@Example.com ")]
    public async Task Database_refuses_a_second_open_application_for_the_same_animal_and_email(
        string firstEmail, string secondEmail)
    {
        var animal = await AddAnimal();
        await Save(NewApplication(animal.Id, firstEmail));

        await Assert.ThrowsAsync<DbUpdateException>(() => Save(NewApplication(animal.Id, secondEmail)));
    }

    [Fact]
    public async Task Database_allows_a_new_application_when_the_earlier_one_is_closed()
    {
        var animal = await AddAnimal();
        var withdrawn = NewApplication(animal.Id, "mehmet.db@example.com");
        withdrawn.Withdraw();
        await Save(withdrawn);

        await Save(NewApplication(animal.Id, "mehmet.db@example.com"));
    }

    [Fact]
    public async Task Database_allows_open_applications_for_different_animals_or_different_emails()
    {
        var luna = await AddAnimal();
        var max = await AddAnimal();
        await Save(NewApplication(luna.Id, "zeynep.db@example.com"));

        await Save(NewApplication(max.Id, "zeynep.db@example.com"));
        await Save(NewApplication(luna.Id, "can.db@example.com"));
    }

    private async Task<Animal> AddAnimal()
    {
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        await db.SaveChangesAsync();
        return animal;
    }

    private async Task Save(AdoptionApplication application)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Applications.Add(application);
        await db.SaveChangesAsync();
    }

    private static AdoptionApplication NewApplication(Guid animalId, string email) =>
        AdoptionApplication.Submit(animalId, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", email, "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
}
