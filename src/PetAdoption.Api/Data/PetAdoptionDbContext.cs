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
            animal.Property(a => a.Name).HasMaxLength(100).IsRequired();
            animal.Property(a => a.Species).HasMaxLength(50).IsRequired();
            animal.Property(a => a.Gender).HasMaxLength(20).IsRequired();
            animal.Property(a => a.HealthStatus).HasMaxLength(200).IsRequired();
            animal.Property(a => a.PhotoUrl).HasMaxLength(500);
            animal.Property(a => a.Breed).HasMaxLength(100);
            animal.Property(a => a.Size).HasMaxLength(20);
            animal.Property(a => a.VaccinationInfo).HasMaxLength(500);
            animal.Property(a => a.Description).HasMaxLength(2000);
            animal.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}
