using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// PA-33: two status changes for the same application at the same moment, only one is saved.
public class ApplicationConcurrencyTests : IClassFixture<FileDatabaseApiFactory>
{
    private readonly FileDatabaseApiFactory _factory;

    public ApplicationConcurrencyTests(FileDatabaseApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Same_applicant_applies_for_the_same_animal_several_times_at_once_only_one_is_saved()
    {
        // PA-19, SR-8: the requests all pass the API check at the same moment; the database index decides, and the
        // others get 409 like a normal duplicate, not a server error.
        var animal = Animal.Create("Max", "Dog", 3, "Male", "Healthy");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            await db.SaveChangesAsync();
        }

        var responses = await Task.WhenAll(new[]
        {
            "zeynep.same@example.com", "Zeynep.Same@example.com", "zeynep.same@example.com",
            " zeynep.same@example.com", "ZEYNEP.SAME@EXAMPLE.COM"
        }.Select(email => _factory.CreateClient().PostAsJsonAsync("/applications", new
        {
            animalId = animal.Id, name = "Zeynep", phone = "555-0100", email, address = "1 Test Street",
            homeType = "Apartment", otherPets = "None", experience = "Had a dog before", reason = "Calm and friendly"
        })));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.Created),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            Assert.Single(await db.Applications.AsNoTracking().Where(a => a.AnimalId == animal.Id).ToListAsync());
        }
    }

    [Fact]
    public async Task Approve_and_reject_for_the_same_application_at_the_same_time_only_one_is_saved()
    {
        // Follow-up to PA-33 (D-7), suggested in review of PR #22: approve also reserves the animal and creates a
        // placement, so this is the riskier pair. It uses the same concurrency token, so the test passed at once.
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", "ayse.pair@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        application.StartReview(Actors.Staff);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.Add(application);
            await db.SaveChangesAsync();
        }

        var responses = await Task.WhenAll(new[] { "approve", "reject", "approve", "reject", "reject" }.Select(action =>
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Role", "Manager");
            return action == "approve"
                ? client.PostAsync($"/applications/{application.Id}/approve", null)
                : client.PostAsJsonAsync($"/applications/{application.Id}/reject", new { reason = "Not a good match" });
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.OK),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            var saved = await db.Applications.AsNoTracking().SingleAsync(a => a.Id == application.Id);
            Assert.Single(saved.History, c => c.From == ApplicationStatus.UnderReview);
            var placements = await db.Placements.AsNoTracking().Where(p => p.AnimalId == animal.Id).ToListAsync();
            var savedAnimal = await db.Animals.AsNoTracking().SingleAsync(a => a.Id == animal.Id);
            if (saved.Status == ApplicationStatus.Approved)
            {
                Assert.Single(placements);
                Assert.Equal(AnimalStatus.Pending, savedAnimal.Status);
            }
            else
            {
                Assert.Equal(ApplicationStatus.Rejected, saved.Status);
                Assert.Empty(placements);
                Assert.Equal(AnimalStatus.Available, savedAnimal.Status);
            }
        }
    }

    [Fact]
    public async Task Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved()
    {
        // Found in review of PR #20 (D-7): the application had no concurrency check, so a reject and a withdraw at the
        // same moment were both saved and the history showed two conflicting lines (SR-12, SR-15).
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", "ayse@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        application.StartReview(Actors.Staff);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.Add(application);
            await db.SaveChangesAsync();
        }

        // The manager rejects and the applicant withdraws the same application at the same moment, a few times over.
        var responses = await Task.WhenAll(new[] { "reject", "withdraw", "reject", "withdraw", "withdraw" }.Select(action =>
        {
            var client = _factory.CreateClient();
            if (action == "reject")
            {
                client.DefaultRequestHeaders.Add("X-Role", "Manager");
                return client.PostAsJsonAsync($"/applications/{application.Id}/reject",
                    new { reason = "Not a good match" });
            }

            return client.PostAsJsonAsync($"/applications/{application.Id}/withdraw",
                new { email = "ayse@example.com" });
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.OK),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            var saved = await db.Applications.AsNoTracking().SingleAsync(a => a.Id == application.Id);
            var decisions = saved.History.Where(c => c.From == ApplicationStatus.UnderReview).ToList();
            Assert.Single(decisions);
            Assert.Equal(saved.Status, decisions[0].To);
        }
    }
}
