using PetAdoption.Domain;

namespace PetAdoption.Api.Applications;

public record SubmitApplicationRequest(
    Guid AnimalId,
    string Name,
    string Phone,
    string Email,
    string Address,
    string HomeType,
    string OtherPets,
    string Experience,
    string Reason)
{
    public ApplicantDetails ToApplicant() =>
        new(Name, Phone, Email, Address, HomeType, OtherPets, Experience, Reason);
}

// Until there is authentication, the applicant proves ownership with the email used in the application.
public record WithdrawApplicationRequest(string Email);

public record RejectApplicationRequest(string Reason);

// Applicant contact data is not returned here (NFR-2).
public record ApplicationResponse(
    Guid Id, Guid AnimalId, ApplicationStatus Status, string? RejectionReason, string? ClosureReason)
{
    public static ApplicationResponse From(AdoptionApplication a) =>
        new(a.Id, a.AnimalId, a.Status, a.RejectionReason, a.ClosureReason);
}

// For staff and the manager only, includes the applicant's contact data and answers (NFR-2).
public record ApplicationDetailsResponse(
    Guid Id, Guid AnimalId, ApplicationStatus Status, string Name, string Phone, string Email, string Address,
    string HomeType, string OtherPets, string Experience, string Reason)
{
    public static ApplicationDetailsResponse From(AdoptionApplication a) =>
        new(a.Id, a.AnimalId, a.Status, a.Applicant.Name, a.Applicant.Phone, a.Applicant.Email, a.Applicant.Address,
            a.Applicant.HomeType, a.Applicant.OtherPets, a.Applicant.Experience, a.Applicant.Reason);
}

public record ApplicantStatusResponse(Guid Id, Guid AnimalId, string Label, string? RejectionReason)
{
    public static ApplicantStatusResponse From(AdoptionApplication a, PlacementStatus? placementStatus) =>
        new(a.Id, a.AnimalId, ApplicantStatus.LabelFor(a, placementStatus), a.RejectionReason);
}

// One line of the application history for staff and the manager (SR-15).
public record StatusChangeResponse(
    ApplicationStatus? From, ApplicationStatus To, string Actor, DateTimeOffset At, string? Reason)
{
    public static StatusChangeResponse Of(StatusChange c) => new(c.From, c.To, c.Actor, c.At, c.Reason);
}
