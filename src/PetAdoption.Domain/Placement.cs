namespace PetAdoption.Domain;

public class Placement
{
    public Guid Id { get; private set; }
    public Guid ApplicationId { get; private set; }
    public Guid AnimalId { get; private set; }
    public PlacementStatus Status { get; private set; }

    private Placement()
    {
    }

    public static Placement Create(AdoptionApplication application)
    {
        return new Placement();
    }
}