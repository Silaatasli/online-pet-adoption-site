namespace PetAdoption.Domain.Tests;

public class ApplicationStatusTransitionTests
{
    private static readonly ApplicantDetails Applicant = new(
        "Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
        "Apartment", "None", "Had a cat before", "Calm and friendly");

    private static AdoptionApplication NewApplication() =>
        AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available, Applicant);

    [Fact]
    public void Rejected_application_cannot_be_approved()
    {
        var application = NewApplication();
        application.MoveTo(ApplicationStatus.UnderReview);
        application.MoveTo(ApplicationStatus.Rejected);

        Assert.Throws<InvalidOperationException>(() => application.MoveTo(ApplicationStatus.Approved));
        Assert.Equal(ApplicationStatus.Rejected, application.Status);
    }

    [Fact]
    public void Submitted_application_cannot_be_approved_without_review()
    {
        var application = NewApplication();

        Assert.Throws<InvalidOperationException>(() => application.MoveTo(ApplicationStatus.Approved));
        Assert.Equal(ApplicationStatus.Submitted, application.Status);
    }

    [Theory]
    [InlineData(ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.Rejected)]
    public void Application_cannot_be_withdrawn_after_a_decision(ApplicationStatus decision)
    {
        var application = NewApplication();
        application.MoveTo(ApplicationStatus.UnderReview);
        application.MoveTo(decision);

        Assert.Throws<InvalidOperationException>(() => application.Withdraw());
        Assert.Equal(decision, application.Status);
    }

    [Fact]
    public void Withdrawn_application_cannot_change_status()
    {
        var application = NewApplication();
        application.Withdraw();

        Assert.Throws<InvalidOperationException>(() => application.MoveTo(ApplicationStatus.UnderReview));
        Assert.Equal(ApplicationStatus.Withdrawn, application.Status);
    }

    [Fact]
    public void Submitted_application_can_move_to_under_review()
    {
        var application = NewApplication();

        application.MoveTo(ApplicationStatus.UnderReview);

        Assert.Equal(ApplicationStatus.UnderReview, application.Status);
    }

    private static AdoptionApplication OnHoldApplication()
    {
        var application = NewApplication();
        application.MoveTo(ApplicationStatus.UnderReview);
        application.MoveTo(ApplicationStatus.OnHold);
        return application;
    }

    [Theory]
    [InlineData(ApplicationStatus.UnderReview)]
    [InlineData(ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.Withdrawn)]
    [InlineData(ApplicationStatus.Closed)]
    public void On_hold_application_can_move_to(ApplicationStatus target)
    {
        var application = OnHoldApplication();

        application.MoveTo(target);

        Assert.Equal(target, application.Status);
    }

    [Fact]
    public void Staff_can_start_a_review_of_a_submitted_application()
    {
        var application = NewApplication();

        application.StartReview(Actors.Staff);

        Assert.Equal(ApplicationStatus.UnderReview, application.Status);
    }

    // On Hold goes back to Under Review only when a placement is cancelled (INT-2 Q1), not by a staff review.
    [Fact]
    public void Staff_cannot_start_a_review_of_an_on_hold_application()
    {
        var application = OnHoldApplication();

        Assert.Throws<InvalidOperationException>(() => application.StartReview(Actors.Staff));
        Assert.Equal(ApplicationStatus.OnHold, application.Status);
    }

    [Fact]
    public void On_hold_application_cannot_be_approved_without_review()
    {
        var application = OnHoldApplication();

        Assert.Throws<InvalidOperationException>(() => application.MoveTo(ApplicationStatus.Approved));
        Assert.Equal(ApplicationStatus.OnHold, application.Status);
    }

    [Theory]
    [InlineData(ApplicationStatus.UnderReview)]
    [InlineData(ApplicationStatus.OnHold)]
    [InlineData(ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.Withdrawn)]
    public void Closed_application_cannot_change_status(ApplicationStatus target)
    {
        var application = OnHoldApplication();
        application.MoveTo(ApplicationStatus.Closed);

        Assert.Throws<InvalidOperationException>(() => application.MoveTo(target));
        Assert.Equal(ApplicationStatus.Closed, application.Status);
    }
}
