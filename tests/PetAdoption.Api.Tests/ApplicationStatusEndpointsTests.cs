using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Tests;

public class ApplicationStatusEndpointsTests : IClassFixture<PetAdoptionApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PetAdoptionApiFactory _factory;

    public ApplicationStatusEndpointsTests(PetAdoptionApiFactory factory)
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

    // Adds an Available animal and a Submitted application for it; optionally moves the application to another status.
    private async Task<Guid> AddApplication(string email, ApplicationStatus? status = null)
    {
        var animal = Animal.Create($"Animal-{Guid.NewGuid():N}", "Cat", 2, "Female", "Healthy");
        var application = AdoptionApplication.Submit(animal.Id, AnimalStatus.Available, new ApplicantDetails(
            "Test Applicant", "555-0100", email, "1 Test Street", "Apartment", "None", "Had a cat before",
            "Calm and friendly"));

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        db.Animals.Add(animal);
        db.Applications.Add(application);
        if (status is not null)
            db.Entry(application).Property(a => a.Status).CurrentValue = status.Value;
        await db.SaveChangesAsync();
        return application.Id;
    }

    private async Task<ApplicationStatus> StatusOf(Guid id)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();
        return (await db.Applications.AsNoTracking().SingleAsync(a => a.Id == id)).Status;
    }

    [Theory]
    [InlineData("Staff")]
    [InlineData("Manager")]
    public async Task Staff_and_manager_move_a_submitted_application_to_under_review(string role)
    {
        var id = await AddApplication($"review-{role}@example.com");

        var response = await ClientAs(role).PostAsync($"/applications/{id}/review", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApplicationResponse>(Json);
        Assert.Equal(ApplicationStatus.UnderReview, body!.Status);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Applicant")]
    [InlineData("Volunteer")]
    public async Task Only_staff_and_manager_can_start_a_review(string? role)
    {
        var id = await AddApplication($"review-forbidden-{role}@example.com");

        var response = await ClientAs(role).PostAsync($"/applications/{id}/review", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(ApplicationStatus.Submitted, await StatusOf(id));
    }

    [Fact]
    public async Task Review_of_a_rejected_application_is_refused_and_status_is_unchanged()
    {
        var id = await AddApplication("review-rejected@example.com", ApplicationStatus.Rejected);

        var response = await ClientAs("Staff").PostAsync($"/applications/{id}/review", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ApplicationStatus.Rejected, await StatusOf(id));
    }

    [Fact]
    public async Task Review_of_an_on_hold_application_is_refused_and_status_is_unchanged()
    {
        var id = await AddApplication("review-on-hold@example.com", ApplicationStatus.OnHold);

        var response = await ClientAs("Staff").PostAsync($"/applications/{id}/review", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ApplicationStatus.OnHold, await StatusOf(id));
    }

    [Theory]
    [InlineData(ApplicationStatus.Submitted)]
    [InlineData(ApplicationStatus.UnderReview)]
    public async Task Applicant_withdraws_their_application_before_a_decision(ApplicationStatus status)
    {
        var id = await AddApplication($"withdraw-{status}@example.com", status);

        var response = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{id}/withdraw",
            new WithdrawApplicationRequest($"WITHDRAW-{status}@example.com"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(ApplicationStatus.Withdrawn, await StatusOf(id));
    }

    [Theory]
    [InlineData(ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.Rejected)]
    public async Task Withdrawal_after_a_decision_is_refused_and_status_is_unchanged(ApplicationStatus decision)
    {
        var id = await AddApplication($"withdraw-late-{decision}@example.com", decision);

        var response = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{id}/withdraw",
            new WithdrawApplicationRequest($"withdraw-late-{decision}@example.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(decision, await StatusOf(id));
    }

    [Fact]
    public async Task Applicant_cannot_withdraw_someone_elses_application()
    {
        var id = await AddApplication("owner@example.com");

        var response = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{id}/withdraw",
            new WithdrawApplicationRequest("someone-else@example.com"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(ApplicationStatus.Submitted, await StatusOf(id));
    }

    [Fact]
    public async Task Staff_cannot_withdraw_an_application()
    {
        var id = await AddApplication("withdraw-staff@example.com");

        var response = await ClientAs("Staff").PostAsJsonAsync($"/applications/{id}/withdraw",
            new WithdrawApplicationRequest("withdraw-staff@example.com"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(ApplicationStatus.Submitted, await StatusOf(id));
    }

    [Fact]
    public async Task Unknown_application_returns_not_found()
    {
        var unknown = Guid.NewGuid();

        var review = await ClientAs("Staff").PostAsync($"/applications/{unknown}/review", null);
        var withdraw = await ClientAs("Applicant").PostAsJsonAsync($"/applications/{unknown}/withdraw",
            new WithdrawApplicationRequest("nobody@example.com"));
        var approve = await ClientAs("Manager").PostAsync($"/applications/{unknown}/approve", null);
        var reject = await ClientAs("Manager").PostAsJsonAsync($"/applications/{unknown}/reject",
            new RejectApplicationRequest("Not suitable"));

        Assert.Equal(HttpStatusCode.NotFound, review.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, withdraw.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
    }

    [Fact]
    public async Task Manager_approves_an_application_under_review()
    {
        var id = await AddApplication("approve-manager@example.com", ApplicationStatus.UnderReview);

        var response = await ClientAs("Manager").PostAsync($"/applications/{id}/approve", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(ApplicationStatus.Approved, await StatusOf(id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Applicant")]
    [InlineData("Volunteer")]
    [InlineData("Staff")]
    public async Task Only_the_manager_can_approve_an_application(string? role)
    {
        var id = await AddApplication($"approve-{role ?? "none"}@example.com", ApplicationStatus.UnderReview);

        var response = await ClientAs(role).PostAsync($"/applications/{id}/approve", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(id));
    }

    [Theory]
    [InlineData(ApplicationStatus.UnderReview)]
    [InlineData(ApplicationStatus.OnHold)]
    public async Task Manager_rejects_an_application_with_a_reason(ApplicationStatus status)
    {
        var id = await AddApplication($"reject-{status}@example.com", status);

        var response = await ClientAs("Manager").PostAsJsonAsync($"/applications/{id}/reject",
            new RejectApplicationRequest("Garden is not fenced"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApplicationResponse>(Json);
        Assert.Equal(ApplicationStatus.Rejected, body!.Status);
        Assert.Equal("Garden is not fenced", body.RejectionReason);
        Assert.Equal(ApplicationStatus.Rejected, await StatusOf(id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Rejection_without_a_reason_is_refused_and_status_is_unchanged(string reason)
    {
        var id = await AddApplication($"reject-no-reason-{reason.Length}@example.com", ApplicationStatus.UnderReview);

        var response = await ClientAs("Manager").PostAsJsonAsync($"/applications/{id}/reject",
            new RejectApplicationRequest(reason));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(id));
    }

    [Fact]
    public async Task Rejection_with_a_reason_longer_than_500_characters_is_refused()
    {
        var id = await AddApplication("reject-too-long@example.com", ApplicationStatus.UnderReview);

        var response = await ClientAs("Manager").PostAsJsonAsync($"/applications/{id}/reject",
            new RejectApplicationRequest(new string('a', 501)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Applicant")]
    [InlineData("Volunteer")]
    [InlineData("Staff")]
    public async Task Only_the_manager_can_reject_an_application(string? role)
    {
        var id = await AddApplication($"reject-{role ?? "none"}@example.com", ApplicationStatus.UnderReview);

        var response = await ClientAs(role).PostAsJsonAsync($"/applications/{id}/reject",
            new RejectApplicationRequest("Not suitable"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(ApplicationStatus.UnderReview, await StatusOf(id));
    }

    [Theory]
    [InlineData(ApplicationStatus.Submitted)]
    [InlineData(ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.Withdrawn)]
    public async Task Approval_from_a_status_the_table_does_not_allow_is_refused(ApplicationStatus status)
    {
        var id = await AddApplication($"approve-not-allowed-{status}@example.com", status);

        var response = await ClientAs("Manager").PostAsync($"/applications/{id}/approve", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(status, await StatusOf(id));
    }

    [Theory]
    [InlineData(ApplicationStatus.Submitted)]
    [InlineData(ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.Closed)]
    public async Task Rejection_from_a_status_the_table_does_not_allow_is_refused(ApplicationStatus status)
    {
        var id = await AddApplication($"reject-not-allowed-{status}@example.com", status);

        var response = await ClientAs("Manager").PostAsJsonAsync($"/applications/{id}/reject",
            new RejectApplicationRequest("Not suitable"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(status, await StatusOf(id));
    }
}
