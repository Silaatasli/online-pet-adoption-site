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

        return new Animal(name, species, age, gender, healthStatus, photoUrl);
    }
}
