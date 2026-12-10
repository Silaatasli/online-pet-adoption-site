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

    [Fact]
    public void Animal_cannot_be_created_without_a_species()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create("Luna", "", 2, "Female", "Healthy"));
    }

    [Fact]
    public void Animal_cannot_be_created_without_a_gender()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create("Luna", "Cat", 2, "", "Healthy"));
    }

    [Fact]
    public void Animal_cannot_be_created_without_a_health_status()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create("Luna", "Cat", 2, "Female", ""));
    }

    [Fact]
    public void Animal_cannot_be_created_with_a_negative_age()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create("Luna", "Cat", -1, "Female", "Healthy"));
    }

    [Fact]
    public void Animal_name_longer_than_100_characters_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            Animal.Create(new string('a', 101), "Cat", 2, "Female", "Healthy"));
    }
}
