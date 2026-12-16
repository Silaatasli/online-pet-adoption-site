namespace PetAdoption.Domain;

public class Placement
{
    public const int VisitNoteMaxLength = 500;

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

        // CH-2: the manager finalizes only after a Passed home visit (SR-21).
        if (VisitResult != Domain.VisitResult.Passed)
            throw new InvalidOperationException("A placement can only be finalized after a Passed home visit.");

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

    // A staff member or the manager records the home visit before the placement is finalized (SR-20, CH-2).
    public void RecordVisit(DateOnly date, VisitResult result, string? note)
    {
        RequirePending("visited");

        // Only one visit result per placement, and it cannot be changed (SR-20, review finding R-08).
        if (VisitResult is not null)
            throw new InvalidOperationException("A home visit is already recorded for this placement.");

        var trimmedNote = note?.Trim();
        if (result == Domain.VisitResult.Failed && string.IsNullOrEmpty(trimmedNote))
            throw new ArgumentException("A note is required when the home visit failed.", nameof(note));

        // Same limit as the rejection reason, and the database column has the same length.
        if (trimmedNote?.Length > VisitNoteMaxLength)
            throw new ArgumentException($"The visit note cannot be longer than {VisitNoteMaxLength} characters.",
                nameof(note));

        VisitDate = date;
        VisitResult = result;
        VisitNote = trimmedNote;

        // CH-2: a failed visit means the home is not suitable, so the placement is cancelled (SR-22).
        if (result == Domain.VisitResult.Failed)
            Status = PlacementStatus.Cancelled;
    }

    private void RequirePending(string action)
    {
        if (Status != PlacementStatus.Pending)
            throw new InvalidOperationException($"Only a Pending placement can be {action}, not {Status}.");
    }
}
