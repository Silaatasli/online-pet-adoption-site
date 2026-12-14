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
}
