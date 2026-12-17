namespace PetAdoption.Domain;

public class AdoptionApplication
{
    // An applicant may have only one open application per animal (SR-8).
    public static readonly ApplicationStatus[] OpenStatuses =
        [ApplicationStatus.Submitted, ApplicationStatus.UnderReview, ApplicationStatus.OnHold];

    public const int RejectionReasonMaxLength = 500;

    public Guid Id { get; private set; }
    public Guid AnimalId { get; private set; }
    public ApplicantDetails Applicant { get; private set; }
    public ApplicationStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public string? ClosureReason { get; private set; }

    // The applicant's email without spaces and in lower case. The database uses it to allow only one open application
    // per applicant per animal (SR-8), because the same person may type their email in a different case.
    public string ApplicantEmailKey { get; private set; } = "";

    private readonly List<StatusChange> _history = [];

    // Every status change, oldest first (SR-15).
    public IReadOnlyList<StatusChange> History => _history;

    public const string AnimalAdoptedReason = "Animal adopted";
    public const string PlacementCancelledReason = "Placement cancelled";
    public const int ClosureReasonMaxLength = 50;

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
        ApplicantEmailKey = applicant.Email.Trim().ToLowerInvariant();
        Status = ApplicationStatus.Submitted;
        _history.Add(new StatusChange(null, Status, Actors.Applicant, DateTimeOffset.UtcNow, null));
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

    // Allowed status changes (SR-12, confirmed by the client in INT-2 together with On Hold → Rejected).
    // Two rows are only used by the system around a placement and wait for the client to confirm them:
    // Submitted → On Hold when another application is approved (SR-16, assumption A-7) and
    // Approved → Closed when the placement is cancelled (INT-2 Q1, assumption A-6).
    // Rejected, Withdrawn and Closed have no row, so no change is allowed from them.
    private static readonly Dictionary<ApplicationStatus, ApplicationStatus[]> AllowedTransitions = new()
    {
        [ApplicationStatus.Submitted] =
        [
            ApplicationStatus.UnderReview, ApplicationStatus.Withdrawn, ApplicationStatus.OnHold,
        ],
        [ApplicationStatus.UnderReview] =
        [
            ApplicationStatus.Approved, ApplicationStatus.Rejected, ApplicationStatus.OnHold,
            ApplicationStatus.Withdrawn,
        ],
        [ApplicationStatus.OnHold] =
        [
            ApplicationStatus.UnderReview, ApplicationStatus.Rejected, ApplicationStatus.Withdrawn,
            ApplicationStatus.Closed,
        ],
        [ApplicationStatus.Approved] = [ApplicationStatus.Closed],
    };

    public void MoveTo(ApplicationStatus target) => ChangeStatus(target, Actors.System, null);

    // Every status change goes through here, so every change is written to the history (SR-15).
    private void ChangeStatus(ApplicationStatus target, string actor, string? reason)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(target))
            throw new InvalidOperationException($"An application cannot move from {Status} to {target}.");

        _history.Add(new StatusChange(Status, target, actor, DateTimeOffset.UtcNow, reason));
        Status = target;
    }

    // Staff or the manager start a review only for a Submitted application; the history records which one (SR-15).
    // On Hold goes back to Under Review only when a placement is cancelled (client interview 2, Q1), so the table row
    // alone is not enough here.
    public void StartReview(string actor)
    {
        if (actor is not (Actors.Staff or Actors.Manager))
            throw new ArgumentException("Only staff or the manager can start a review.", nameof(actor));

        if (Status != ApplicationStatus.Submitted)
            throw new InvalidOperationException($"A review can only be started for a Submitted application, not {Status}.");

        ChangeStatus(ApplicationStatus.UnderReview, actor, null);
    }

    // The applicant may withdraw only before a decision (SR-10); the table decides when that is.
    public void Withdraw() => ChangeStatus(ApplicationStatus.Withdrawn, Actors.Applicant, null);

    // Only the manager approves (SR-13, checked in the API); the table decides from which status.
    public void Approve() => ChangeStatus(ApplicationStatus.Approved, Actors.Manager, null);

    // Only the manager rejects (SR-13, checked in the API). A reason is required and shown to the applicant (SR-14).
    public void Reject(string reason)
    {
        Require(reason, nameof(reason), RejectionReasonMaxLength);

        ChangeStatus(ApplicationStatus.Rejected, Actors.Manager, reason.Trim());
        RejectionReason = reason.Trim();
    }

    // When another application for the same animal is approved, the open ones wait as a back-up (SR-16).
    public void PutOnHold() => ChangeStatus(ApplicationStatus.OnHold, Actors.System, null);

    // Closed by the system: the animal was adopted (SR-19) or this application's placement was cancelled (INT-2 Q1).
    public void Close(string reason)
    {
        ChangeStatus(ApplicationStatus.Closed, Actors.System, reason);
        ClosureReason = reason;
    }

    // When a placement is cancelled, the applications on hold are reviewed again (INT-2 Q1).
    public void ReturnToReview()
    {
        if (Status != ApplicationStatus.OnHold)
            throw new InvalidOperationException($"Only an application on hold returns to review, not {Status}.");

        ChangeStatus(ApplicationStatus.UnderReview, Actors.System, null);
    }

    private static void Require(string value, string fieldName, int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required.", fieldName);

        if (maxLength is not null && value.Trim().Length > maxLength)
            throw new ArgumentException($"{fieldName} cannot be longer than {maxLength} characters.", fieldName);
    }
}
