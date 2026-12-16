namespace PetAdoption.Domain.Tests;

// SR-15: every status change records the old and new status, who made it, when, and the reason if there is one.
public class ApplicationHistoryTests
{
    private static readonly ApplicantDetails Applicant = new(
        "Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
        "Apartment", "None", "Had a cat before", "Calm and friendly");

    private static AdoptionApplication Submitted() =>
        AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available, Applicant);

    [Fact]
    public void Submitting_an_application_records_the_first_history_line_by_the_applicant()
    {
        var before = DateTimeOffset.UtcNow;

        var application = Submitted();

        var line = Assert.Single(application.History);
        Assert.Null(line.From);
        Assert.Equal(ApplicationStatus.Submitted, line.To);
        Assert.Equal("Applicant", line.Actor);
        Assert.InRange(line.At, before, DateTimeOffset.UtcNow);
        Assert.Null(line.Reason);
    }

    [Theory]
    [InlineData("Staff")]
    [InlineData("Manager")]
    public void Starting_a_review_records_the_role_that_started_it(string actor)
    {
        var application = Submitted();

        application.StartReview(actor);

        var line = application.History[^1];
        Assert.Equal(ApplicationStatus.Submitted, line.From);
        Assert.Equal(ApplicationStatus.UnderReview, line.To);
        Assert.Equal(actor, line.Actor);
    }

    [Theory]
    [InlineData("Applicant")]
    [InlineData("System")]
    [InlineData("")]
    public void Only_staff_or_the_manager_can_be_recorded_as_starting_a_review(string actor)
    {
        var application = Submitted();

        Assert.Throws<ArgumentException>(() => application.StartReview(actor));
        Assert.Equal(ApplicationStatus.Submitted, application.Status);
        Assert.Single(application.History);
    }

    [Fact]
    public void Rejection_is_recorded_with_the_manager_and_the_reason()
    {
        var application = Submitted();
        application.StartReview(Actors.Staff);

        application.Reject("  The home has no garden  ");

        // Submitted, Under Review, Rejected: one line for each status.
        Assert.Equal(3, application.History.Count);
        var line = application.History[^1];
        Assert.Equal(ApplicationStatus.UnderReview, line.From);
        Assert.Equal(ApplicationStatus.Rejected, line.To);
        Assert.Equal("Manager", line.Actor);
        Assert.Equal("The home has no garden", line.Reason);
    }

    [Fact]
    public void Closing_an_application_is_recorded_with_the_system_as_actor_and_the_closure_reason()
    {
        var application = Submitted();
        application.StartReview(Actors.Staff);
        application.Approve();

        application.Close(AdoptionApplication.PlacementCancelledReason);

        // Submitted, Under Review, Approved, Closed: one line for each status.
        Assert.Equal(4, application.History.Count);
        var line = application.History[^1];
        Assert.Equal(ApplicationStatus.Approved, line.From);
        Assert.Equal(ApplicationStatus.Closed, line.To);
        Assert.Equal("System", line.Actor);
        Assert.Equal("Placement cancelled", line.Reason);
    }
}
