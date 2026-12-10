namespace PetAdoption.Domain.Tests;

public class AdoptionApplicationTests
{
    private static readonly ApplicantDetails Applicant = new(
        "Test Applicant", "555-0100", "applicant@example.com", "1 Test Street",
        "Apartment", "None", "Had a cat before", "Calm and friendly");

    [Theory]
    [InlineData(AnimalStatus.NotAvailable)]
    [InlineData(AnimalStatus.Pending)]
    [InlineData(AnimalStatus.Adopted)]
    public void Application_cannot_be_submitted_for_an_animal_that_is_not_available(AnimalStatus animalStatus)
    {
        Assert.Throws<InvalidOperationException>(() =>
            AdoptionApplication.Submit(Guid.NewGuid(), animalStatus, Applicant));
    }

    public static TheoryData<ApplicantDetails> ApplicantsWithAMissingField => new()
    {
        Applicant with { Name = "" },
        Applicant with { Phone = "" },
        Applicant with { Email = "" },
        Applicant with { Address = "" },
        Applicant with { HomeType = "" },
        Applicant with { OtherPets = "" },
        Applicant with { Experience = "" },
        Applicant with { Reason = " " },
    };

    [Theory]
    [MemberData(nameof(ApplicantsWithAMissingField))]
    public void Application_cannot_be_submitted_with_a_missing_required_field(ApplicantDetails applicant)
    {
        Assert.Throws<ArgumentException>(() =>
            AdoptionApplication.Submit(Guid.NewGuid(), AnimalStatus.Available, applicant));
    }

    [Fact]
    public void New_application_for_an_available_animal_starts_as_submitted()
    {
        var animalId = Guid.NewGuid();

        var application = AdoptionApplication.Submit(animalId, AnimalStatus.Available, Applicant);

        Assert.Equal(ApplicationStatus.Submitted, application.Status);
        Assert.Equal(animalId, application.AnimalId);
    }
}
