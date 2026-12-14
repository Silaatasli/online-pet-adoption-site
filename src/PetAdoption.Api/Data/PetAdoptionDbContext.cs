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
    public DbSet<AdoptionApplication> Applications => Set<AdoptionApplication>();
    public DbSet<Placement> Placements => Set<Placement>();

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

        modelBuilder.Entity<AdoptionApplication>(application =>
        {
            application.ToTable("Applications");
            application.HasKey(a => a.Id);
            application.HasOne<Animal>().WithMany().HasForeignKey(a => a.AnimalId).OnDelete(DeleteBehavior.Restrict);
            application.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            application.Property(a => a.RejectionReason).HasMaxLength(AdoptionApplication.RejectionReasonMaxLength);
            application.OwnsOne(a => a.Applicant, applicant =>
            {
                applicant.Property(p => p.Name).HasColumnName("ApplicantName").IsRequired();
                applicant.Property(p => p.Phone).HasColumnName("ApplicantPhone").IsRequired();
                applicant.Property(p => p.Email).HasColumnName("ApplicantEmail").IsRequired();
                applicant.Property(p => p.Address).HasColumnName("ApplicantAddress").IsRequired();
                applicant.Property(p => p.HomeType).HasColumnName("HomeType").IsRequired();
                applicant.Property(p => p.OtherPets).HasColumnName("OtherPets").IsRequired();
                applicant.Property(p => p.Experience).HasColumnName("Experience").IsRequired();
                applicant.Property(p => p.Reason).HasColumnName("Reason").IsRequired();
            });
            application.Navigation(a => a.Applicant).IsRequired();
            application.HasIndex(a => a.AnimalId);
        });
    }
}
