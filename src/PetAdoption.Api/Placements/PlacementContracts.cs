using PetAdoption.Domain;

namespace PetAdoption.Api.Placements;

public record PlacementResponse(
    Guid Id, Guid ApplicationId, Guid AnimalId, PlacementStatus Status,
    DateOnly? VisitDate, VisitResult? VisitResult, string? VisitNote)
{
    public static PlacementResponse From(Placement p) =>
        new(p.Id, p.ApplicationId, p.AnimalId, p.Status, p.VisitDate, p.VisitResult, p.VisitNote);
}

public record RecordVisitRequest(DateOnly? Date, VisitResult? Result, string? Note);
