namespace PetAdoption.Domain.Tests;

// SR-23: the applicant sees a simple label at every step (client interview 2, Q5; SRS review R-01).
public class ApplicantStatusTests
{
    private static AdoptionApplication Submitted() => AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available,
        new ApplicantDetails("Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
            "Apartment", "None", "Had a cat before", "Calm and friendly"));

    private static AdoptionApplication UnderReview()
    {
        var application = Submitted();
        application.StartReview(Actors.Staff);
        return application;
    }

    private static AdoptionApplication Approved()
    {
        var application = UnderReview();
        application.Approve();
        return application;
    }

    [Fact]
    public void Submitted_application_is_received()
    {
        Assert.Equal("Received", ApplicantStatus.LabelFor(Submitted(), null));
    }

    [Fact]
    public void Under_review_and_on_hold_are_both_in_review()
    {
        var onHold = Submitted();
        onHold.PutOnHold();

        Assert.Equal("In review", ApplicantStatus.LabelFor(UnderReview(), null));
        Assert.Equal("In review", ApplicantStatus.LabelFor(onHold, null));
    }

    [Fact]
    public void Approved_application_waits_for_the_home_visit()
    {
        Assert.Equal("Approved: home visit next", ApplicantStatus.LabelFor(Approved(), PlacementStatus.Pending));
    }

    [Fact]
    public void Approved_application_with_a_finalized_placement_is_completed()
    {
        Assert.Equal("Adoption completed", ApplicantStatus.LabelFor(Approved(), PlacementStatus.Finalized));
    }

    [Fact]
    public void Rejected_application_is_rejected()
    {
        var application = UnderReview();
        application.Reject("The home is too small for a large dog.");

        Assert.Equal("Rejected", ApplicantStatus.LabelFor(application, null));
    }

    [Fact]
    public void Closed_application_shows_the_closure_reason()
    {
        var adopted = Submitted();
        adopted.PutOnHold();
        adopted.Close(AdoptionApplication.AnimalAdoptedReason);
        var cancelled = Approved();
        cancelled.Close(AdoptionApplication.PlacementCancelledReason);

        Assert.Equal("Closed: animal adopted", ApplicantStatus.LabelFor(adopted, null));
        Assert.Equal("Closed: placement cancelled", ApplicantStatus.LabelFor(cancelled, PlacementStatus.Cancelled));
    }

    [Fact]
    public void Withdrawn_application_is_withdrawn()
    {
        var application = Submitted();
        application.Withdraw();

        Assert.Equal("Withdrawn", ApplicantStatus.LabelFor(application, null));
    }
}
