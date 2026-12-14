using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PetAdoption.Api.Data;

namespace PetAdoption.Api.Tests;

// Runs the API with a SQLite file database. Unlike the in-memory factory, every request gets its own
// connection, so two requests can really run at the same time (used for the concurrency test).
public class FileDatabaseApiFactory : WebApplicationFactory<Program>
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"pet-adoption-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
            services.AddDbContext<PetAdoptionDbContext>(options =>
                options.UseSqlite($"Data Source={_path};Pooling=False;Default Timeout=30")));
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>().Database.EnsureCreated();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (File.Exists(_path))
            File.Delete(_path);
    }
}
