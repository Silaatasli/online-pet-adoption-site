namespace PetAdoption.Domain;

// Who made a status change (SR-15). Login is simulated, so the actor is a role, or the system for automatic changes.
public static class Actors
{
    public const string Applicant = "Applicant";
    public const string Staff = "Staff";
    public const string Manager = "Manager";
    public const string System = "System";
}
