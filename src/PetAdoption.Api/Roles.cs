namespace PetAdoption.Api;

// Simulated authentication: the caller's role comes from the X-Role header.
// A request without the header, or with an unknown role, is treated as an applicant (least access).
public static class Roles
{
    public const string Header = "X-Role";

    public const string Applicant = "Applicant";
    public const string Volunteer = "Volunteer";
    public const string Staff = "Staff";
    public const string Manager = "Manager";

    private static readonly string[] Known = [Applicant, Volunteer, Staff, Manager];

    public static string Of(HttpRequest request)
    {
        var header = request.Headers[Header].ToString().Trim();
        return Known.FirstOrDefault(r => r.Equals(header, StringComparison.OrdinalIgnoreCase)) ?? Applicant;
    }

    public static bool IsStaffOrManager(string role) => role is Staff or Manager;

    public static bool IsManager(string role) => role == Manager;

    public static bool IsApplicant(string role) => role == Applicant;
}
