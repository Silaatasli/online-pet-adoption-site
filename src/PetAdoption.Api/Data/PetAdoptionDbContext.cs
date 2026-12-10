using Microsoft.EntityFrameworkCore;

namespace PetAdoption.Api.Data;

public class PetAdoptionDbContext : DbContext
{
    public PetAdoptionDbContext(DbContextOptions<PetAdoptionDbContext> options)
        : base(options)
    {
    }
}
