namespace PetAdoption.Domain;

public static class ApplicantStatus
{
    public static string LabelFor(AdoptionApplication application, PlacementStatus? placementStatus)
    {
        switch (application.Status)
        {
            case ApplicationStatus.Submitted:
                return "Received";
            case ApplicationStatus.UnderReview:
                return "In review";
            case ApplicationStatus.OnHold:
                return "In review";
            case ApplicationStatus.Approved:
                if (placementStatus == PlacementStatus.Finalized)
                    return "Adoption completed";
                return "Approved: home visit next";
            case ApplicationStatus.Rejected:
                return "Rejected";
            case ApplicationStatus.Closed:
                return "Closed: " + application.ClosureReason!.ToLowerInvariant();
            case ApplicationStatus.Withdrawn:
                return "Withdrawn";
            default:
                return application.Status.ToString();
        }
    }
}
