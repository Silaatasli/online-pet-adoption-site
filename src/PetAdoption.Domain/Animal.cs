namespace PetAdoption.Domain;

public class Animal
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Species { get; private set; }
    public int Age { get; private set; }
    public string Gender { get; private set; }
    public string HealthStatus { get; private set; }
    public string? PhotoUrl { get; private set; }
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
        string name, string species, int age, string gender, string healthStatus, string? photoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        
        if (string.IsNullOrWhiteSpace(species))
            throw new ArgumentException("Species is required.", nameof(species));

        if (string.IsNullOrWhiteSpace(gender))
            throw new ArgumentException("Gender is required.", nameof(gender));

        if (string.IsNullOrWhiteSpace(healthStatus))
            throw new ArgumentException("Health status is required.", nameof(healthStatus));

        if (age < 0)
            throw new ArgumentException("Age cannot be negative.", nameof(age));

        return new Animal(name, species, age, gender, healthStatus, photoUrl);
    }
}
