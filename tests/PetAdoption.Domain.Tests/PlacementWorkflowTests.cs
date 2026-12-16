namespace PetAdoption.Domain.Tests;

// The status changes the system makes around a placement (SR-4, SR-16, SR-17, SR-19; client interview 2, Q1).
public class PlacementWorkflowTests
{
    private static readonly ApplicantDetails Applicant = new(
        "Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
        "Apartment", "None", "Had a cat before", "Calm and friendly");

    private static Animal NewAnimal() => Animal.Create("Luna", "Cat", 2, "Female", "Healthy");

    private static AdoptionApplication NewApplication() =>
        AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available, Applicant);

    [Fact]
    public void Available_animal_becomes_pending_when_reserved()
    {
        var animal = NewAnimal();

        animal.MarkPending();

        Assert.Equal(AnimalStatus.Pending, animal.Status);
    }

    [Fact]
    public void Animal_that_is_already_pending_cannot_be_reserved_again()
    {
        var animal = NewAnimal();
        animal.MarkPending();

        Assert.Throws<InvalidOperationException>(() => animal.MarkPending());
    }

    [Fact]
    public void Pending_animal_becomes_available_again_when_released()
    {
        var animal = NewAnimal();
        animal.MarkPending();

        animal.Release();

        Assert.Equal(AnimalStatus.Available, animal.Status);
    }

    [Fact]
    public void Only_a_pending_animal_can_be_released()
    {
        var animal = NewAnimal();

        Assert.Throws<InvalidOperationException>(() => animal.Release());
        Assert.Equal(AnimalStatus.Available, animal.Status);
    }

    [Fact]
    public void Submitted_and_under_review_applications_are_put_on_hold()
    {
        var submitted = NewApplication();
        var underReview = NewApplication();
        underReview.StartReview(Actors.Staff);

        submitted.PutOnHold();
        underReview.PutOnHold();

        Assert.Equal(ApplicationStatus.OnHold, submitted.Status);
        Assert.Equal(ApplicationStatus.OnHold, underReview.Status);
    }

    [Fact]
    public void Decided_application_cannot_be_put_on_hold()
    {
        var application = NewApplication();
        application.StartReview(Actors.Staff);
        application.Approve();

        Assert.Throws<InvalidOperationException>(() => application.PutOnHold());
        Assert.Equal(ApplicationStatus.Approved, application.Status);
    }

    [Fact]
    public void Application_on_hold_is_closed_with_a_reason()
    {
        var application = NewApplication();
        application.PutOnHold();

        application.Close(AdoptionApplication.AnimalAdoptedReason);

        Assert.Equal(ApplicationStatus.Closed, application.Status);
        Assert.Equal("Animal adopted", application.ClosureReason);
    }

    [Fact]
    public void Approved_application_is_closed_when_its_placement_is_cancelled()
    {
        var application = NewApplication();
        application.StartReview(Actors.Staff);
        application.Approve();

        application.Close(AdoptionApplication.PlacementCancelledReason);

        Assert.Equal(ApplicationStatus.Closed, application.Status);
        Assert.Equal("Placement cancelled", application.ClosureReason);
    }

    [Fact]
    public void Submitted_application_cannot_be_closed()
    {
        var application = NewApplication();

        Assert.Throws<InvalidOperationException>(() => application.Close(AdoptionApplication.AnimalAdoptedReason));
        Assert.Equal(ApplicationStatus.Submitted, application.Status);
        Assert.Null(application.ClosureReason);
    }

    [Fact]
    public void Application_on_hold_returns_to_review()
    {
        var application = NewApplication();
        application.PutOnHold();

        application.ReturnToReview();

        Assert.Equal(ApplicationStatus.UnderReview, application.Status);
    }

    [Fact]
    public void Only_an_application_on_hold_returns_to_review()
    {
        var application = NewApplication();

        Assert.Throws<InvalidOperationException>(() => application.ReturnToReview());
        Assert.Equal(ApplicationStatus.Submitted, application.Status);
    }
}
