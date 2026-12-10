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
}
