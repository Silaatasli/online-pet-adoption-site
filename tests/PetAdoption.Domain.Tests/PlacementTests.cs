namespace PetAdoption.Domain.Tests;

public class PlacementTests
{
    private static readonly ApplicantDetails Applicant = new(
        "Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
        "Apartment", "None", "Had a cat before", "Calm and friendly");

    private static AdoptionApplication ApplicationUnderReview()
    {
        var application = AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available, Applicant);
        application.StartReview();
        return application;
    }

    [Fact]
    public void Placement_for_an_approved_application_starts_as_pending()
    {
        var application = ApplicationUnderReview();
        application.Approve();

        var placement = Placement.Create(application);

        Assert.Equal(PlacementStatus.Pending, placement.Status);
        Assert.Equal(application.Id, placement.ApplicationId);
        Assert.Equal(application.AnimalId, placement.AnimalId);
    }

    [Fact]
    public void Placement_cannot_be_created_for_an_application_that_is_not_approved()
    {
        var application = ApplicationUnderReview();

        Assert.Throws<InvalidOperationException>(() => Placement.Create(application));
    }

        private static Animal Luna() => Animal.Create("Luna", "Cat", 2, "Female", "Healthy");

    private static Placement PendingPlacement()
    {
        var application = ApplicationUnderReview();
        application.Approve();
        return Placement.Create(application);
    }

    [Fact]
    public void Pending_placement_can_be_finalized_and_the_animal_becomes_adopted()
    {
        var placement = PendingPlacement();
        var animal = Luna();

        placement.MarkFinalized(animal);

        Assert.Equal(PlacementStatus.Finalized, placement.Status);
        Assert.Equal(AnimalStatus.Adopted, animal.Status);
    }

    [Fact]
    public void Pending_placement_can_be_cancelled()
    {
        var placement = PendingPlacement();

        placement.Cancel();

        Assert.Equal(PlacementStatus.Cancelled, placement.Status);
    }

    [Fact]
    public void Cancelled_placement_cannot_be_finalized()
    {
        var placement = PendingPlacement();
        placement.Cancel();

        Assert.Throws<InvalidOperationException>(() => placement.MarkFinalized(Luna()));
        Assert.Equal(PlacementStatus.Cancelled, placement.Status);
    }

    [Fact]
    public void Finalized_placement_cannot_be_cancelled()
    {
        var placement = PendingPlacement();
        placement.MarkFinalized(Luna());

        Assert.Throws<InvalidOperationException>(() => placement.Cancel());
        Assert.Equal(PlacementStatus.Finalized, placement.Status);
    }

    [Fact]
    public void Second_placement_cannot_be_finalized_for_an_animal_that_is_already_adopted()
    {
        var luna = Luna();
        var first = PendingPlacement();
        var second = PendingPlacement();
        first.MarkFinalized(luna);

        Assert.Throws<InvalidOperationException>(() => second.MarkFinalized(luna));
        Assert.Equal(PlacementStatus.Pending, second.Status);
        Assert.Equal(PlacementStatus.Finalized, first.Status);
    }

        [Fact]
    public void Passed_home_visit_is_recorded_on_a_pending_placement()
    {
        var placement = PendingPlacement();
        var visitDate = new DateOnly(2026, 12, 16);

        placement.RecordVisit(visitDate, VisitResult.Passed, null);

        Assert.Equal(VisitResult.Passed, placement.VisitResult);
        Assert.Equal(visitDate, placement.VisitDate);
        Assert.Equal(PlacementStatus.Pending, placement.Status);
    }

    [Fact]
    public void Failed_home_visit_without_a_note_is_refused_and_nothing_is_recorded()
    {
        var placement = PendingPlacement();

        Assert.Throws<ArgumentException>(
            () => placement.RecordVisit(new DateOnly(2026, 12, 16), VisitResult.Failed, " "));
        Assert.Null(placement.VisitResult);
        Assert.Null(placement.VisitDate);
    }

    [Fact]
    public void Home_visit_cannot_be_recorded_for_a_placement_that_is_not_pending()
    {
        var placement = PendingPlacement();
        placement.Cancel();

        Assert.Throws<InvalidOperationException>(
            () => placement.RecordVisit(new DateOnly(2026, 12, 16), VisitResult.Passed, null));
        Assert.Null(placement.VisitResult);
    }
}
