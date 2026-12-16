namespace PetAdoption.Domain;

// One line of an application's history: who changed the status, when, and why (SR-15).
// From is empty for the first line, when the application is submitted.
public record StatusChange(
    ApplicationStatus? From, ApplicationStatus To, string Actor, DateTimeOffset At, string? Reason);
