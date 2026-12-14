namespace PetAdoption.Domain;

public class Animal
{
    public const int NameMaxLength = 100;
    public const int SpeciesMaxLength = 50;
    public const int GenderMaxLength = 20;
    public const int HealthStatusMaxLength = 200;
    public const int PhotoUrlMaxLength = 500;
    public const int BreedMaxLength = 100;
    public const int SizeMaxLength = 20;
    public const int VaccinationInfoMaxLength = 500;
    public const int DescriptionMaxLength = 2000;

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Species { get; private set; }
    public int Age { get; private set; }
    public string Gender { get; private set; }
    public string HealthStatus { get; private set; }
    public string? PhotoUrl { get; private set; }
    public string? Breed { get; private set; }
    public string? Size { get; private set; }
    public string? VaccinationInfo { get; private set; }
    public string? Description { get; private set; }
    public AnimalStatus Status { get; private set; }

    private Animal(string name, string species, int age, string gender, string healthStatus, string? photoUrl)
    {
        Id = Guid.NewGuid();
        Name = name;
        Species = species;
        Age = age;
        Gender = gender;
        HealthStatus = healthStatus;
        PhotoUrl = photoUrl;
        Status = AnimalStatus.Available;
    }

    public static Animal Create(
        string name, string species, int age, string gender, string healthStatus, string? photoUrl = null,
        string? breed = null, string? size = null, string? vaccinationInfo = null, string? description = null)
    {
        Require(name, nameof(name), NameMaxLength);
        Require(species, nameof(species), SpeciesMaxLength);
        Require(gender, nameof(gender), GenderMaxLength);
        Require(healthStatus, nameof(healthStatus), HealthStatusMaxLength);

        if (age < 0)
            throw new ArgumentException("Age cannot be negative.", nameof(age));

        MaxLength(photoUrl, nameof(photoUrl), PhotoUrlMaxLength);
        MaxLength(breed, nameof(breed), BreedMaxLength);
        MaxLength(size, nameof(size), SizeMaxLength);
        MaxLength(vaccinationInfo, nameof(vaccinationInfo), VaccinationInfoMaxLength);
        MaxLength(description, nameof(description), DescriptionMaxLength);

        return new Animal(name, species, age, gender, healthStatus, photoUrl)
        {
            Breed = breed,
            Size = size,
            VaccinationInfo = vaccinationInfo,
            Description = description
        };
    }

    private static void Require(string value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} is required.", fieldName);

        MaxLength(value, fieldName, maxLength);
    }

    private static void MaxLength(string? value, string fieldName, int maxLength)
    {
        if (value is not null && value.Length > maxLength)
            throw new ArgumentException($"{fieldName} cannot be longer than {maxLength} characters.", fieldName);
    }

    // Set only by the system when an application for the animal is approved (SR-4, SR-16).
    public void MarkPending()
    {
        if (Status != AnimalStatus.Available)
            throw new InvalidOperationException($"Only an Available animal can be reserved, not {Status}.");

        Status = AnimalStatus.Pending;
    }

    // Set only by the system when the animal's placement is cancelled (INT-2 Q1).
    public void Release()
    {
        if (Status != AnimalStatus.Pending)
            throw new InvalidOperationException($"Only a Pending animal can be released, not {Status}.");

        Status = AnimalStatus.Available;
    }

    // Set only by the system when a placement is finalized (SR-4).
    public void MarkAdopted() => Status = AnimalStatus.Adopted;
}
