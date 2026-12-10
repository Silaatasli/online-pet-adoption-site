namespace PetAdoption.Domain.Tests;

public class AnimalTests
{
    [Fact]
    public void Animal_cannot_be_created_without_a_name()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create("", "Cat", 2, "Female", "Healthy"));
    }
        [Fact]
    public void New_animal_starts_as_available()
    {
        var animal = Animal.Create("Luna", "Cat", 2, "Female", "Healthy");

        Assert.Equal(AnimalStatus.Available, animal.Status);
    }
}