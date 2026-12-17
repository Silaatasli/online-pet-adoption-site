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
            // Concurrency token: approve, finalize and cancel change the animal's status, so of two such requests for
            // the same animal at the same moment only the first one saves (found in review of PR #14).
            animal.Property(a => a.Status).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
        });

        modelBuilder.Entity<AdoptionApplication>(application =>
        {
            application.ToTable("Applications");
            application.HasKey(a => a.Id);
            application.HasOne<Animal>().WithMany().HasForeignKey(a => a.AnimalId).OnDelete(DeleteBehavior.Restrict);
            // Concurrency token: when two requests change the same application at the same moment (for example a reject
            // and a withdraw), only the first one saves, so the history has one line for it (found in review of PR #20).
            application.Property(a => a.Status).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            application.Property(a => a.RejectionReason).HasMaxLength(AdoptionApplication.RejectionReasonMaxLength);
            application.Property(a => a.ClosureReason).HasMaxLength(AdoptionApplication.ClosureReasonMaxLength);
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

            // SR-8 in the database: one open application per applicant (email, any case) per animal. The API checks
            // this first; the index also stops two requests that pass the check at the same moment (PA-19).
            application.Property(a => a.ApplicantEmailKey).IsRequired();
            var openStatuses = string.Join(", ", AdoptionApplication.OpenStatuses.Select(s => $"'{s}'"));
            application.HasIndex(a => new { a.AnimalId, a.ApplicantEmailKey })
                .IsUnique()
                .HasFilter($"\"Status\" IN ({openStatuses})")
                .HasDatabaseName("IX_Applications_AnimalId_ApplicantEmailKey_Open");

            // SR-15, NFR-3: one row per status change. The rows are only added, never changed or deleted.
            application.OwnsMany(a => a.History, change =>
            {
                change.ToTable("ApplicationStatusChanges");
                change.WithOwner().HasForeignKey("ApplicationId");
                change.Property<int>("Id");
                change.HasKey("Id");
                change.Property(c => c.From).HasConversion<string>().HasMaxLength(20);
                change.Property(c => c.To).HasConversion<string>().HasMaxLength(20);
                change.Property(c => c.Actor).HasMaxLength(20).IsRequired();
                change.Property(c => c.Reason).HasMaxLength(AdoptionApplication.RejectionReasonMaxLength);
            });
            application.Navigation(a => a.History).HasField("_history");
        });

        modelBuilder.Entity<Placement>(placement =>
        {
            placement.ToTable("Placements");
            placement.HasKey(p => p.Id);
            // The status is also a concurrency token: when two requests change the same placement at the same moment,
            // the second update finds the status already changed and fails, so only one request succeeds.
            placement.Property(p => p.Status).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            // The visit result is a concurrency token too: a Passed visit does not change the status, so without it two
            // visits at the same moment could both save and the second would replace the first (found in review of PR #18).
            placement.Property(p => p.VisitResult).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            placement.Property(p => p.VisitNote).HasMaxLength(Placement.VisitNoteMaxLength);
            placement.HasOne<Animal>().WithMany().HasForeignKey(p => p.AnimalId).OnDelete(DeleteBehavior.Restrict);
            placement.HasOne<AdoptionApplication>().WithOne().HasForeignKey<Placement>(p => p.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            // SR-18: at most one Finalized placement per animal, also when two requests save at the same moment
            // (architecture decision 2: the rule is kept in the domain code and in the database).
            placement.HasIndex(p => p.AnimalId)
                .IsUnique()
                .HasFilter("\"Status\" = 'Finalized'")
                .HasDatabaseName("IX_Placements_AnimalId_Finalized");
        });
    }
}
