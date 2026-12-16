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
