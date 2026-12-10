namespace PetAdoption.Domain;

public class AdoptionApplication
{
    public Guid Id { get; private set; }
    public Guid AnimalId { get; private set; }
    public ApplicantDetails Applicant { get; private set; }
    public ApplicationStatus Status { get; private set; }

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

        return new AdoptionApplication(animalId, applicant);
    }
}
