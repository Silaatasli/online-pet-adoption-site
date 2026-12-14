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

    public const string AnimalAdoptedReason = "Animal adopted";
    public const string PlacementCancelledReason = "Placement cancelled";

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

    // Allowed status changes (SR-12, confirmed by the client in INT-2 together with On Hold → Rejected).
    // Approved, Rejected, Withdrawn and Closed have no row, so no change is allowed from them.
    private static readonly Dictionary<ApplicationStatus, ApplicationStatus[]> AllowedTransitions = new()
    {
        [ApplicationStatus.Submitted] = [ApplicationStatus.UnderReview, ApplicationStatus.Withdrawn],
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
    };

    public void MoveTo(ApplicationStatus target)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(target))
            throw new InvalidOperationException($"An application cannot move from {Status} to {target}.");

        Status = target;
    }

    // Staff start a review only for a Submitted application. On Hold goes back to Under Review only when
    // a placement is cancelled (client interview 2, Q1), so the table row alone is not enough here.
    public void StartReview()
    {
        if (Status != ApplicationStatus.Submitted)
            throw new InvalidOperationException($"A review can only be started for a Submitted application, not {Status}.");

        MoveTo(ApplicationStatus.UnderReview);
    }

    // The applicant may withdraw only before a decision (SR-10); the table decides when that is.
    public void Withdraw() => MoveTo(ApplicationStatus.Withdrawn);

    // Only the manager approves (SR-13, checked in the API); the table decides from which status.
    public void Approve() => MoveTo(ApplicationStatus.Approved);

    // Only the manager rejects (SR-13, checked in the API). A reason is required and shown to the applicant (SR-14).
    public void Reject(string reason)
    {
        Require(reason, nameof(reason), RejectionReasonMaxLength);

        MoveTo(ApplicationStatus.Rejected);
        RejectionReason = reason.Trim();
    }

    public void PutOnHold()
    {
    }

    public void Close(string reason)
    {
    }

    public void ReturnToReview()
    {
    }

    private static void Require(string value, string fieldName, int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required.", fieldName);

        if (maxLength is not null && value.Trim().Length > maxLength)
            throw new ArgumentException($"{fieldName} cannot be longer than {maxLength} characters.", fieldName);
    }
}
