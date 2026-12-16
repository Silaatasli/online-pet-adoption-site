using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Api.Placements;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// Approval, finalization and cancellation of placements (SR-4, SR-16, SR-17, SR-18, SR-19; INT-2 Q1).
public class PlacementEndpointsTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public PlacementEndpointsTests(PetAdoptionApiFactory factory)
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

    private PetAdoptionDbContext NewDb(IServiceScope scope) =>
        scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();

    private async Task<Guid> AddAnimal(AnimalStatus status = AnimalStatus.Available)
    {
        var animal = Animal.Create($"Luna-{Guid.NewGuid():N}", "Cat", 2, "Female", "Healthy");
        using var scope = _factory.Services.CreateScope();
        var db = NewDb(scope);
        db.Animals.Add(animal);
        db.Entry(animal).Property(a => a.Status).CurrentValue = status;
        await db.SaveChangesAsync();
        return animal.Id;
    }

    private async Task<Guid> AddApplication(Guid animalId, ApplicationStatus status)
    {
        var application = AdoptionApplication.Submit(animalId, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", $"{Guid.NewGuid():N}@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        using var scope = _factory.Services.CreateScope();
        var db = NewDb(scope);
        db.Applications.Add(application);
        db.Entry(application).Property(a => a.Status).CurrentValue = status;
        await db.SaveChangesAsync();
        return application.Id;
    }

    // An approved application with its Pending placement, as the approve endpoint leaves them. With passedVisit,
    // the placement also has a Passed home visit, so the manager can finalize it (CH-2, SR-21).
    private async Task<(Guid ApplicationId, Guid PlacementId)> AddPendingPlacement(Guid animalId,
        bool passedVisit = false)
    {
        var application = AdoptionApplication.Submit(animalId, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", $"{Guid.NewGuid():N}@example.com", "1 Test Street", "Apartment", "None",
            "Had a cat before", "Calm and friendly"));
        application.StartReview(Actors.Staff);
        application.Approve();
        var placement = Placement.Create(application);
        if (passedVisit)
            placement.RecordVisit(new DateOnly(2026, 12, 16), VisitResult.Passed, null);

        using var scope = _factory.Services.CreateScope();
        var db = NewDb(scope);
        db.Applications.Add(application);
        db.Placements.Add(placement);
        await db.SaveChangesAsync();
        return (application.Id, placement.Id);
    }

    // Records a home visit on 2026-12-16 through the API (SR-20).
    private Task<HttpResponseMessage> PostVisit(string? role, Guid placementId, string result, string? note = null) =>
        ClientAs(role).PostAsJsonAsync($"/placements/{placementId}/visit", new { date = "2026-12-16", result, note });

    private async Task<AdoptionApplication> ApplicationOf(Guid id)
    {
        using var scope = _factory.Services.CreateScope();
        return await NewDb(scope).Applications.AsNoTracking().SingleAsync(a => a.Id == id);
    }

    private async Task<AnimalStatus> AnimalStatusOf(Guid id)
    {
        using var scope = _factory.Services.CreateScope();
        return (await NewDb(scope).Animals.AsNoTracking().SingleAsync(a => a.Id == id)).Status;
    }

    private async Task<List<Placement>> PlacementsFor(Guid animalId)
    {
        using var scope = _factory.Services.CreateScope();
        return await NewDb(scope).Placements.AsNoTracking().Where(p => p.AnimalId == animalId).ToListAsync();
    }

    [Fact]
    public async Task Approval_creates_a_pending_placement_reserves_the_animal_and_puts_the_others_on_hold()
    {
        var animalId = await AddAnimal();
        var approved = await AddApplication(animalId, ApplicationStatus.UnderReview);
        var submitted = await AddApplication(animalId, ApplicationStatus.Submitted);
        var underReview = await AddApplication(animalId, ApplicationStatus.UnderReview);

        var response = await ClientAs("Manager").PostAsync($"/applications/{approved}/approve", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(animalId));
        Assert.Equal(ApplicationStatus.OnHold, (await ApplicationOf(submitted)).Status);
        Assert.Equal(ApplicationStatus.OnHold, (await ApplicationOf(underReview)).Status);

        var placement = await ClientAs("Manager").GetFromJsonAsync<PlacementResponse>(
            $"/applications/{approved}/placement", Json);
        Assert.Equal(PlacementStatus.Pending, placement!.Status);
        Assert.Equal(animalId, placement.AnimalId);
    }

    [Fact]
    public async Task Approval_is_refused_when_the_animal_is_already_reserved()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var application = await AddApplication(animalId, ApplicationStatus.UnderReview);

        var response = await ClientAs("Manager").PostAsync($"/applications/{application}/approve", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, (await ApplicationOf(application)).Status);
        Assert.Empty(await PlacementsFor(animalId));
    }

    [Fact]
    public async Task Manager_finalizes_a_placement_the_animal_is_adopted_and_the_others_are_closed()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId, passedVisit: true);
        var onHold = await AddApplication(animalId, ApplicationStatus.OnHold);

        var response = await ClientAs("Manager").PostAsync($"/placements/{placementId}/finalize", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PlacementResponse>(Json);
        Assert.Equal(PlacementStatus.Finalized, body!.Status);
        Assert.Equal(AnimalStatus.Adopted, await AnimalStatusOf(animalId));
        var closed = await ApplicationOf(onHold);
        Assert.Equal(ApplicationStatus.Closed, closed.Status);
        Assert.Equal("Animal adopted", closed.ClosureReason);
    }

    [Fact]
    public async Task Luna_a_second_placement_cannot_be_finalized_for_the_same_animal()
    {
        // Two Pending placements for one animal can only come from two approvals at the same moment.
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, first) = await AddPendingPlacement(animalId, passedVisit: true);
        var (_, second) = await AddPendingPlacement(animalId, passedVisit: true);

        var firstResponse = await ClientAs("Manager").PostAsync($"/placements/{first}/finalize", null);
        var secondResponse = await ClientAs("Manager").PostAsync($"/placements/{second}/finalize", null);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
        var placements = await PlacementsFor(animalId);
        Assert.Single(placements, p => p.Status == PlacementStatus.Finalized);
        Assert.Equal(PlacementStatus.Pending, placements.Single(p => p.Id == second).Status);
    }

    [Fact]
    public async Task Manager_cancels_a_placement_and_the_animal_and_applications_go_back()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (approved, placementId) = await AddPendingPlacement(animalId);
        var onHold = await AddApplication(animalId, ApplicationStatus.OnHold);

        var response = await ClientAs("Manager").PostAsync($"/placements/{placementId}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PlacementStatus.Cancelled, (await PlacementsFor(animalId)).Single().Status);
        Assert.Equal(AnimalStatus.Available, await AnimalStatusOf(animalId));
        var cancelled = await ApplicationOf(approved);
        Assert.Equal(ApplicationStatus.Closed, cancelled.Status);
        Assert.Equal("Placement cancelled", cancelled.ClosureReason);
        Assert.Equal(ApplicationStatus.UnderReview, (await ApplicationOf(onHold)).Status);
    }

    [Fact]
    public async Task Cancelled_placement_cannot_be_finalized()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId, passedVisit: true);
        await ClientAs("Manager").PostAsync($"/placements/{placementId}/cancel", null);

        var response = await ClientAs("Manager").PostAsync($"/placements/{placementId}/finalize", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(AnimalStatus.Available, await AnimalStatusOf(animalId));
    }

    [Theory]
    [InlineData(null, "finalize")]
    [InlineData("Applicant", "finalize")]
    [InlineData("Volunteer", "finalize")]
    [InlineData("Staff", "finalize")]
    [InlineData(null, "cancel")]
    [InlineData("Applicant", "cancel")]
    [InlineData("Volunteer", "cancel")]
    [InlineData("Staff", "cancel")]
    public async Task Only_the_manager_can_finalize_or_cancel_a_placement(string? role, string action)
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await ClientAs(role).PostAsync($"/placements/{placementId}/{action}", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(PlacementStatus.Pending, (await PlacementsFor(animalId)).Single().Status);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(animalId));
    }

    [Fact]
    public async Task Unknown_placement_returns_not_found()
    {
        var unknown = Guid.NewGuid();

        var finalize = await ClientAs("Manager").PostAsync($"/placements/{unknown}/finalize", null);
        var cancel = await ClientAs("Manager").PostAsync($"/placements/{unknown}/cancel", null);
        var placement = await ClientAs("Manager").GetAsync($"/applications/{unknown}/placement");

        Assert.Equal(HttpStatusCode.NotFound, finalize.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, placement.StatusCode);
    }

    [Fact]
    public async Task Database_refuses_a_second_finalized_placement_for_the_same_animal()
    {
        // The rule also holds without the domain check, for example when two requests save at the same moment.
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, first) = await AddPendingPlacement(animalId);
        var (_, second) = await AddPendingPlacement(animalId);

        using var scope = _factory.Services.CreateScope();
        var db = NewDb(scope);
        foreach (var id in new[] { first, second })
        {
            var placement = await db.Placements.SingleAsync(p => p.Id == id);
            db.Entry(placement).Property(p => p.Status).CurrentValue = PlacementStatus.Finalized;
        }

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

        [Theory]
    [InlineData("Staff")]
    [InlineData("Manager")]
    public async Task Staff_and_the_manager_record_a_passed_home_visit(string role)
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await PostVisit(role, placementId, "Passed");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var placement = (await PlacementsFor(animalId)).Single();
        Assert.Equal(VisitResult.Passed, placement.VisitResult);
        Assert.Equal(new DateOnly(2026, 12, 16), placement.VisitDate);
        Assert.Equal(PlacementStatus.Pending, placement.Status);
    }

    [Fact]
    public async Task Failed_home_visit_without_a_note_is_refused_and_not_saved()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await PostVisit("Staff", placementId, "Failed", note: "");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null((await PlacementsFor(animalId)).Single().VisitResult);
    }

    [Theory]
    [InlineData("Volunteer")]
    [InlineData("Applicant")]
    [InlineData(null)]
    public async Task Volunteers_and_applicants_cannot_record_a_home_visit(string? role)
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await PostVisit(role, placementId, "Passed");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null((await PlacementsFor(animalId)).Single().VisitResult);
    }

    [Fact]
    public async Task Placement_without_a_passed_home_visit_cannot_be_finalized()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await ClientAs("Manager").PostAsync($"/placements/{placementId}/finalize", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(PlacementStatus.Pending, (await PlacementsFor(animalId)).Single().Status);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(animalId));
    }

    [Fact]
    public async Task Failed_home_visit_cancels_the_placement_and_the_animal_and_applications_go_back()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (approved, placementId) = await AddPendingPlacement(animalId);
        var onHold = await AddApplication(animalId, ApplicationStatus.OnHold);

        var response = await PostVisit("Staff", placementId, "Failed", note: "No safe place for a cat");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PlacementStatus.Cancelled, (await PlacementsFor(animalId)).Single().Status);
        Assert.Equal(AnimalStatus.Available, await AnimalStatusOf(animalId));
        var approvedApplication = await ApplicationOf(approved);
        Assert.Equal(ApplicationStatus.Closed, approvedApplication.Status);
        Assert.Equal(AdoptionApplication.PlacementCancelledReason, approvedApplication.ClosureReason);
        Assert.Equal(ApplicationStatus.UnderReview, (await ApplicationOf(onHold)).Status);
    }

    [Fact]
    public async Task Second_home_visit_is_refused_and_the_first_result_stays()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId, passedVisit: true);

        var response = await PostVisit("Staff", placementId, "Failed", note: "Changed my mind");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var placement = (await PlacementsFor(animalId)).Single();
        Assert.Equal(VisitResult.Passed, placement.VisitResult);
        Assert.Equal(PlacementStatus.Pending, placement.Status);
    }

    [Fact]
    public async Task Home_visit_note_longer_than_the_limit_is_refused_and_not_saved()
    {
        var animalId = await AddAnimal(AnimalStatus.Pending);
        var (_, placementId) = await AddPendingPlacement(animalId);

        var response = await PostVisit("Staff", placementId, "Failed",
            note: new string('x', Placement.VisitNoteMaxLength + 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var placement = (await PlacementsFor(animalId)).Single();
        Assert.Null(placement.VisitResult);
        Assert.Equal(PlacementStatus.Pending, placement.Status);
    }
}
