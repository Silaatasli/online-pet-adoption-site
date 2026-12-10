using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddDbContextCheck<PetAdoptionDbContext>();

// Tests register their own SQLite database (see tests/PetAdoption.Api.Tests).
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<PetAdoptionDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("PetAdoption")));
}

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();

public partial class Program;
