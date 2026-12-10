namespace PetAdoption.Domain;

public class AdoptionApplication
{
    public Guid Id { get; private set; }
    public Guid AnimalId { get; private set; }
    public ApplicantDetails Applicant { get; private set; }
    public ApplicationStatus Status { get; private set; }

    // Used by EF Core when loading from the database.
    private AdoptionApplication()
    {
        Applicant = null!;
    }

    private AdoptionApplication(Guid animalId, ApplicantDetails applicant)
    {
        Id = Guid.NewGuid();
        AnimalId = animalId;
        Applicant = applicant;
        Status = ApplicationStatus.Submitted;
    }

    public static AdoptionApplication Submit(Guid animalId, AnimalStatus animalStatus, ApplicantDetails applicant)
    {
        if (animalStatus != AnimalStatus.Available)
            throw new InvalidOperationException("Only an Available animal can be applied for.");

        Require(applicant.Name, nameof(applicant.Name));
        Require(applicant.Phone, nameof(applicant.Phone));
        Require(applicant.Email, nameof(applicant.Email));
        Require(applicant.Address, nameof(applicant.Address));
        Require(applicant.HomeType, nameof(applicant.HomeType));
        Require(applicant.OtherPets, nameof(applicant.OtherPets));
        Require(applicant.Experience, nameof(applicant.Experience));
        Require(applicant.Reason, nameof(applicant.Reason));

        return new AdoptionApplication(animalId, applicant);
    }

    private static void Require(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required.", fieldName);
    }
}
