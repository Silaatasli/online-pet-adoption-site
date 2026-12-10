using PetAdoption.Domain;

namespace PetAdoption.Api.Animals;

public record CreateAnimalRequest(
    string Name,
    string Species,
    int? Age,
    string Gender,
    string HealthStatus,
    string? PhotoUrl = null,
    string? Breed = null,
    string? Size = null,
    string? VaccinationInfo = null,
    string? Description = null);

public record AnimalResponse(
    Guid Id,
    string Name,
    string Species,
    int Age,
    string Gender,
    string HealthStatus,
    string? PhotoUrl,
    string? Breed,
    string? Size,
    string? VaccinationInfo,
    string? Description,
    AnimalStatus Status)
{
    public static AnimalResponse From(Animal a) => new(
        a.Id, a.Name, a.Species, a.Age, a.Gender, a.HealthStatus, a.PhotoUrl,
        a.Breed, a.Size, a.VaccinationInfo, a.Description, a.Status);
}
