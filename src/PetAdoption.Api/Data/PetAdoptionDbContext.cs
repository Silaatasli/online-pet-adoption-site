using Microsoft.EntityFrameworkCore;
using PetAdoption.Domain;

namespace PetAdoption.Api.Data;

public class PetAdoptionDbContext : DbContext
{
    public PetAdoptionDbContext(DbContextOptions<PetAdoptionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Animal> Animals => Set<Animal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(animal =>
        {
            animal.HasKey(a => a.Id);
            animal.Property(a => a.Name).HasMaxLength(Animal.NameMaxLength).IsRequired();
            animal.Property(a => a.Species).HasMaxLength(Animal.SpeciesMaxLength).IsRequired();
            animal.Property(a => a.Gender).HasMaxLength(Animal.GenderMaxLength).IsRequired();
            animal.Property(a => a.HealthStatus).HasMaxLength(Animal.HealthStatusMaxLength).IsRequired();
            animal.Property(a => a.PhotoUrl).HasMaxLength(Animal.PhotoUrlMaxLength);
            animal.Property(a => a.Breed).HasMaxLength(Animal.BreedMaxLength);
            animal.Property(a => a.Size).HasMaxLength(Animal.SizeMaxLength);
            animal.Property(a => a.VaccinationInfo).HasMaxLength(Animal.VaccinationInfoMaxLength);
            animal.Property(a => a.Description).HasMaxLength(Animal.DescriptionMaxLength);
            animal.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}
