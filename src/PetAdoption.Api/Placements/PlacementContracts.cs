using PetAdoption.Domain;

namespace PetAdoption.Api.Placements;

public record PlacementResponse(Guid Id, Guid ApplicationId, Guid AnimalId, PlacementStatus Status)
{
    public static PlacementResponse From(Placement p) => new(p.Id, p.ApplicationId, p.AnimalId, p.Status);
}
