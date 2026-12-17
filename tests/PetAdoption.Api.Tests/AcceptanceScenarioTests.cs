using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PetAdoption.Api.Animals;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Placements;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

// PA-21: acceptance scenarios AS-1 to AS-3 for the main workflow (SRS section 10).
// Each test goes through the API only, the same way the shelter would use it.
public class AcceptanceScenarioTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public AcceptanceScenarioTests(PetAdoptionApiFactory factory)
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

    private async Task<Guid> StaffAddsAnimal(string name, string species)
    {
        var response = await ClientAs("Staff").PostAsJsonAsync("/animals",
            new { name, species, age = 2, gender = "Female", healthStatus = "Healthy" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<AnimalResponse>(Json))!.Id;
    }

    private async Task<Guid> Apply(Guid animalId, string name, string email)
    {
        var response = await ClientAs("Applicant").PostAsJsonAsync("/applications", new
        {
            animalId, name, phone = "555-0100", email, address = "1 Test Street", homeType = "House with garden",
            otherPets = "None", experience = "Had pets before", reason = "We want to give a home"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ApplicationResponse>(Json))!.Id;
    }

    private async Task StaffReviews(Guid applicationId)
    {
        var response = await ClientAs("Staff").PostAsync($"/applications/{applicationId}/review", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<ApplicationStatus> StatusOf(Guid applicationId)
    {
        var history = await ClientAs("Manager").GetFromJsonAsync<List<StatusChangeResponse>>(
            $"/applications/{applicationId}/history", Json);
        return history![^1].To;
    }

    private async Task<ApplicantStatusResponse> ApplicantSees(Guid applicationId, string email) =>
        (await ClientAs("Applicant").GetFromJsonAsync<ApplicantStatusResponse>(
            $"/applications/{applicationId}/status?email={email}", Json))!;

    private async Task<AnimalStatus> AnimalStatusOf(Guid animalId) =>
        (await ClientAs("Staff").GetFromJsonAsync<AnimalResponse>($"/animals/{animalId}", Json))!.Status;

    private async Task<PlacementResponse> PlacementOf(Guid applicationId) =>
        (await ClientAs("Manager").GetFromJsonAsync<PlacementResponse>(
            $"/applications/{applicationId}/placement", Json))!;

    private Task<HttpResponseMessage> RecordVisit(Guid placementId, string result, string? note) =>
        ClientAs("Staff").PostAsJsonAsync($"/placements/{placementId}/visit",
            new { date = "2026-12-20", result, note });

    [Fact]
    public async Task AS1_Luna_two_applicants_one_adopts_after_a_passed_visit_and_the_other_is_closed()
    {
        // Given Luna is Available and Ayse and Mehmet both applied and are Under Review
        var luna = await StaffAddsAnimal("Luna", "Cat");
        var ayse = await Apply(luna, "Ayse", "ayse.as1@example.com");
        var mehmet = await Apply(luna, "Mehmet", "mehmet.as1@example.com");
        await StaffReviews(ayse);
        await StaffReviews(mehmet);

        // When the manager approves Ayse
        var approve = await ClientAs("Manager").PostAsync($"/applications/{ayse}/approve", null);

        // Then Luna is Pending, Mehmet is On Hold and a second approval is refused
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(luna));
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(mehmet));
        Assert.Equal("In review", (await ApplicantSees(mehmet, "mehmet.as1@example.com")).Label);
        var secondApprove = await ClientAs("Manager").PostAsync($"/applications/{mehmet}/approve", null);
        Assert.Equal(HttpStatusCode.Conflict, secondApprove.StatusCode);
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(mehmet));

        // And finalizing before the home visit is refused
        var placement = await PlacementOf(ayse);
        var earlyFinalize = await ClientAs("Manager").PostAsync($"/placements/{placement.Id}/finalize", null);
        Assert.Equal(HttpStatusCode.Conflict, earlyFinalize.StatusCode);
        Assert.Equal(PlacementStatus.Pending, (await PlacementOf(ayse)).Status);

        // When staff record a Passed visit and the manager finalizes
        Assert.Equal(HttpStatusCode.OK, (await RecordVisit(placement.Id, "Passed", null)).StatusCode);
        var finalize = await ClientAs("Manager").PostAsync($"/placements/{placement.Id}/finalize", null);

        // Then Luna is Adopted, Ayse sees "Adoption completed" and Mehmet is Closed with the reason
        Assert.Equal(HttpStatusCode.OK, finalize.StatusCode);
        Assert.Equal(AnimalStatus.Adopted, await AnimalStatusOf(luna));
        Assert.Equal("Adoption completed", (await ApplicantSees(ayse, "ayse.as1@example.com")).Label);
        Assert.Equal(ApplicationStatus.Closed, await StatusOf(mehmet));
        Assert.Equal("Closed: animal adopted", (await ApplicantSees(mehmet, "mehmet.as1@example.com")).Label);

        // And Luna cannot be finalized a second time
        var again = await ClientAs("Manager").PostAsync($"/placements/{placement.Id}/finalize", null);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task AS2_Rejection_needs_a_reason_and_the_applicant_sees_it()
    {
        // Given Max is Available and Zeynep's application is Under Review
        var max = await StaffAddsAnimal("Max", "Dog");
        var zeynep = await Apply(max, "Zeynep", "zeynep.as2@example.com");
        await StaffReviews(zeynep);

        // When staff try to reject, or the manager rejects without a reason
        var byStaff = await ClientAs("Staff").PostAsJsonAsync($"/applications/{zeynep}/reject",
            new { reason = "No garden" });
        var noReason = await ClientAs("Manager").PostAsJsonAsync($"/applications/{zeynep}/reject",
            new { reason = " " });

        // Then both are refused and the application stays Under Review
        Assert.Equal(HttpStatusCode.Forbidden, byStaff.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, noReason.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(zeynep));

        // When the manager rejects with a reason
        var reject = await ClientAs("Manager").PostAsJsonAsync($"/applications/{zeynep}/reject",
            new { reason = "Max needs a home with a garden" });

        // Then Zeynep sees the rejection with the reason and the history shows who decided
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        var seen = await ApplicantSees(zeynep, "zeynep.as2@example.com");
        Assert.Equal("Rejected", seen.Label);
        Assert.Equal("Max needs a home with a garden", seen.RejectionReason);
        var history = await ClientAs("Manager").GetFromJsonAsync<List<StatusChangeResponse>>(
            $"/applications/{zeynep}/history", Json);
        Assert.Equal("Manager", history![^1].Actor);
        Assert.Equal("Max needs a home with a garden", history[^1].Reason);

        // And she can no longer withdraw, and Max is still Available
        var withdraw = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{zeynep}/withdraw",
            new { email = "zeynep.as2@example.com" });
        Assert.Equal(HttpStatusCode.Conflict, withdraw.StatusCode);
        Assert.Equal(ApplicationStatus.Rejected, await StatusOf(zeynep));
        Assert.Equal(AnimalStatus.Available, await AnimalStatusOf(max));
    }

    [Fact]
    public async Task AS3_Failed_visit_cancels_the_placement_and_the_others_are_reviewed_again()
    {
        // Given Pamuk is Available, Can and Elif are Under Review and Deniz is still Submitted
        var pamuk = await StaffAddsAnimal("Pamuk", "Rabbit");
        var can = await Apply(pamuk, "Can", "can.as3@example.com");
        var elif = await Apply(pamuk, "Elif", "elif.as3@example.com");
        var deniz = await Apply(pamuk, "Deniz", "deniz.as3@example.com");
        await StaffReviews(can);
        await StaffReviews(elif);

        // When the manager approves Can
        var approveCan = await ClientAs("Manager").PostAsync($"/applications/{can}/approve", null);

        // Then Pamuk is Pending, and Elif and Deniz are On Hold (A-7)
        Assert.Equal(HttpStatusCode.OK, approveCan.StatusCode);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(pamuk));
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(elif));
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(deniz));
        var placement = await PlacementOf(can);

        // When staff record a Failed visit without a note
        var noNote = await RecordVisit(placement.Id, "Failed", null);

        // Then it is refused and the placement stays Pending
        Assert.Equal(HttpStatusCode.BadRequest, noNote.StatusCode);
        Assert.Equal(PlacementStatus.Pending, (await PlacementOf(can)).Status);

        // When staff record a Failed visit with a note
        var failed = await RecordVisit(placement.Id, "Failed", "No safe place for a rabbit");

        // Then the placement is Cancelled, Pamuk is Available and Can's application is Closed
        Assert.Equal(HttpStatusCode.OK, failed.StatusCode);
        Assert.Equal(PlacementStatus.Cancelled, (await PlacementOf(can)).Status);
        Assert.Equal(AnimalStatus.Available, await AnimalStatusOf(pamuk));
        Assert.Equal("Closed: placement cancelled", (await ApplicantSees(can, "can.as3@example.com")).Label);

        // And Elif and Deniz (Submitted when Can was approved) are Under Review again
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(elif));
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(deniz));

        // And the cancelled placement cannot be finalized, but the manager can approve Elif
        var finalize = await ClientAs("Manager").PostAsync($"/placements/{placement.Id}/finalize", null);
        Assert.Equal(HttpStatusCode.Conflict, finalize.StatusCode);
        var approveElif = await ClientAs("Manager").PostAsync($"/applications/{elif}/approve", null);
        Assert.Equal(HttpStatusCode.OK, approveElif.StatusCode);
        Assert.Equal(AnimalStatus.Pending, await AnimalStatusOf(pamuk));
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(deniz));
    }
}
