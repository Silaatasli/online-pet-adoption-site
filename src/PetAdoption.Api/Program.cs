using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Animals;
using PetAdoption.Api.Applications;
using PetAdoption.Api.Data;
using PetAdoption.Api.Placements;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<PetAdoptionDbContext>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Tests register their own SQLite database (see tests/PetAdoption.Api.Tests).
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<PetAdoptionDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("PetAdoption")));
}

var app = builder.Build();

// Bring the PostgreSQL schema up to date on startup (tests create their schema themselves).
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<PetAdoptionDbContext>().Database.Migrate();
}

// PA-22: the simple applicant pages in wwwroot; "/" opens the animal list (index.html).
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHealthChecks("/health");
app.MapAnimalEndpoints();
app.MapApplicationEndpoints();
app.MapPlacementEndpoints();

app.Run();

public partial class Program;
