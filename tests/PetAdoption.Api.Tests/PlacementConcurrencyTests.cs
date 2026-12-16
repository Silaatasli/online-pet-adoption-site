using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// PA-9 acceptance criterion: two finalize requests for the same animal at the same time, only one succeeds (R7).
public class PlacementConcurrencyTests : IClassFixture<FileDatabaseApiFactory>
{
    private readonly FileDatabaseApiFactory _factory;

    public PlacementConcurrencyTests(FileDatabaseApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Two_approvals_for_the_same_animal_at_the_same_time_only_one_succeeds()
    {
        // Found in review of PR #14: without a check on the animal both approvals created a Pending placement.
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        var applications = new[] { "ayse@example.com", "mehmet@example.com" }.Select(email =>
        {
            var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
                "Test Applicant", "555-0100", email, "1 Test Street", "Apartment", "None",
                "Had a cat before", "Calm and friendly"));
            application.StartReview(Actors.Staff);
            return application;
        }).ToList();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.AddRange(applications);
            await db.SaveChangesAsync();
        }

        var responses = await Task.WhenAll(applications.Select(a =>
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Role", "Manager");
            return client.PostAsync($"/applications/{a.Id}/approve", null);
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            Assert.Single(await db.Placements.AsNoTracking().Where(p => p.AnimalId == animal.Id).ToListAsync());
        }
    }

    [Fact]
    public async Task Two_requests_for_the_same_placement_at_the_same_time_only_one_succeeds()
    {
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        animal.MarkPending();
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", "ayse@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        application.StartReview(Actors.Staff);
        application.Approve();
        var placement = VisitedPlacement(application);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.Add(application);
            db.Placements.Add(placement);
            await db.SaveChangesAsync();
        }

        // Finalize and cancel the same Pending placement at the same moment, a few times over.
        var responses = await Task.WhenAll(new[] { "finalize", "finalize", "cancel" }.Select(action =>
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Role", "Manager");
            return client.PostAsync($"/placements/{placement.Id}/{action}", null);
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.OK),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
    }

    [Fact]
    public async Task Two_finalize_requests_at_the_same_time_leave_one_finalized_placement()
    {
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        animal.MarkPending();
        var placements = new List<Placement>();
        var applications = new List<AdoptionApplication>();
        foreach (var applicant in new[] { "ayse@example.com", "mehmet@example.com" })
        {
            var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
                "Test Applicant", "555-0100", applicant, "1 Test Street", "Apartment", "None",
                "Had a cat before", "Calm and friendly"));
            application.StartReview(Actors.Staff);
            application.Approve();
            applications.Add(application);
            placements.Add(VisitedPlacement(application));
        }

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.AddRange(applications);
            db.Placements.AddRange(placements);
            await db.SaveChangesAsync();
        }

        var responses = await Task.WhenAll(placements.Select(p =>
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Role", "Manager");
            return client.PostAsync($"/placements/{p.Id}/finalize", null);
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            var saved = await db.Placements.AsNoTracking().Where(p => p.AnimalId == animal.Id).ToListAsync();
            Assert.Single(saved, p => p.Status == PlacementStatus.Finalized);
            Assert.Equal(AnimalStatus.Adopted,
                (await db.Animals.AsNoTracking().SingleAsync(a => a.Id == animal.Id)).Status);
        }
    }

    [Fact]
    public async Task Two_home_visits_for_the_same_placement_at_the_same_time_only_one_is_saved()
    {
        // Found in review of PR #18: a Passed visit does not change the status, so two visits at the same moment
        // could both be saved and the second replaced the first (SR-20: one result, it cannot be changed).
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");
        animal.MarkPending();
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", "ayse@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        application.StartReview(Actors.Staff);
        application.Approve();
        var placement = Placement.Create(application);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
            db.Animals.Add(animal);
            db.Applications.Add(application);
            db.Placements.Add(placement);
            await db.SaveChangesAsync();
        }

        // Several staff members record a visit for the same placement at the same moment.
        var responses = await Task.WhenAll(Enumerable.Range(1, 5).Select(i =>
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Role", "Staff");
            return client.PostAsJsonAsync($"/placements/{placement.Id}/visit",
                new { date = "2026-12-16", result = "Passed", note = $"Visit {i}" });
        }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.OK),
            r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
    }

    // A Pending placement with a Passed home visit, so the manager can finalize it (CH-2, SR-21).
    private static Placement VisitedPlacement(AdoptionApplication application)
    {
        var placement = Placement.Create(application);
        placement.RecordVisit(new DateOnly(2026, 12, 16), VisitResult.Passed, null);
        return placement;
    }
}
