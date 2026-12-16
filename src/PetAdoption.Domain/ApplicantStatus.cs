namespace PetAdoption.Domain;

// SR-23: the applicant sees a simple label instead of the internal status (client interview 2, Q5).
// On Hold is shown as "In review", and a Closed application shows its closure reason (SRS review R-01).
public static class ApplicantStatus
{
    public static string LabelFor(AdoptionApplication application, PlacementStatus? placementStatus) =>
        application.Status switch
        {
            ApplicationStatus.Submitted => "Received",
            ApplicationStatus.UnderReview or ApplicationStatus.OnHold => "In review",
            ApplicationStatus.Approved when placementStatus == PlacementStatus.Finalized => "Adoption completed",
            ApplicationStatus.Approved => "Approved: home visit next",
            ApplicationStatus.Rejected => "Rejected",
            ApplicationStatus.Closed => $"Closed: {application.ClosureReason?.ToLowerInvariant()}",
            ApplicationStatus.Withdrawn => "Withdrawn",
            _ => application.Status.ToString(),
        };
}
