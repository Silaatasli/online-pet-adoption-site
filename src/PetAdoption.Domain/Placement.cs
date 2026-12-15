namespace PetAdoption.Domain;

public class Placement
{
    public Guid Id { get; private set; }
    public Guid ApplicationId { get; private set; }
    public Guid AnimalId { get; private set; }
    public PlacementStatus Status { get; private set; }
    public DateOnly? VisitDate { get; private set; }
    public VisitResult? VisitResult { get; private set; }
    public string? VisitNote { get; private set; }

    // Used by EF Core when loading from the database.
    private Placement()
    {
    }

    private Placement(Guid applicationId, Guid animalId)
    {
        Id = Guid.NewGuid();
        ApplicationId = applicationId;
        AnimalId = animalId;
        Status = PlacementStatus.Pending;
    }

    // Approving an application creates a Pending placement for its animal (SR-16).
    public static Placement Create(AdoptionApplication application)
    {
        if (application.Status != ApplicationStatus.Approved)
            throw new InvalidOperationException("A placement can only be created for an Approved application.");

        return new Placement(application.Id, application.AnimalId);
    }

    // The manager finalizes a Pending placement and the animal becomes Adopted (SR-4, SR-17).
    public void MarkFinalized(Animal animal)
    {
        RequirePending("finalized");

        // Luna rule: one finalized placement per animal (SR-18, CR-3).
        if (animal.Status == AnimalStatus.Adopted)
            throw new InvalidOperationException("This animal already has a finalized placement.");

        Status = PlacementStatus.Finalized;
        animal.MarkAdopted();
    }

    // The manager cancels a Pending placement (SR-17).
    public void Cancel()
    {
        RequirePending("cancelled");

        Status = PlacementStatus.Cancelled;
    }

    public void RecordVisit(DateOnly date, VisitResult result, string? note)
    {
    
    }

    private void RequirePending(string action)
    {
        if (Status != PlacementStatus.Pending)
            throw new InvalidOperationException($"Only a Pending placement can be {action}, not {Status}.");
    }
}
