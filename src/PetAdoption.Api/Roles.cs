namespace PetAdoption.Api;

// Simulated authentication: the caller's role comes from the X-Role header.
// A request without the header is treated as an applicant (public visitor).
public static class Roles
{
    public const string Header = "X-Role";

    public const string Applicant = "Applicant";
    public const string Volunteer = "Volunteer";
    public const string Staff = "Staff";
    public const string Manager = "Manager";

    public static string Of(HttpRequest request)
    {
        var role = request.Headers[Header].ToString();
        return string.IsNullOrWhiteSpace(role) ? Applicant : role;
    }

    public static bool IsStaffOrManager(string role) =>
        role.Equals(Staff, StringComparison.OrdinalIgnoreCase) ||
        role.Equals(Manager, StringComparison.OrdinalIgnoreCase);

    public static bool IsApplicant(string role) =>
        role.Equals(Applicant, StringComparison.OrdinalIgnoreCase);
}
