using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Data;

namespace PetAdoption.Api.Tests;

public class DatabaseSetupTests : IClassFixture<PetAdoptionApiFactory>
{
    private readonly PetAdoptionApiFactory _factory;

    public DatabaseSetupTests(PetAdoptionApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Tests_use_an_in_memory_sqlite_database()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>();

        Assert.True(db.Database.IsSqlite());
        Assert.True(db.Database.CanConnect());
    }
}
