using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Animals;

public static class AnimalEndpoints
{
    public static void MapAnimalEndpoints(this IEndpointRouteBuilder app)
    {
        var animals = app.MapGroup("/animals");

        animals.MapPost("/", async (CreateAnimalRequest request, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsStaffOrManager(Roles.Of(http)))
                return Results.Problem("Only staff and the manager can add animals.",
                    statusCode: StatusCodes.Status403Forbidden);

            if (request.Age is null)
                return Results.Problem("age is required.", statusCode: StatusCodes.Status400BadRequest);

            Animal animal;
            try
            {
                animal = Animal.Create(
                    request.Name, request.Species, request.Age.Value, request.Gender, request.HealthStatus,
                    request.PhotoUrl, request.Breed, request.Size, request.VaccinationInfo, request.Description);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }

            db.Animals.Add(animal);
            await db.SaveChangesAsync();

            return Results.Created($"/animals/{animal.Id}", AnimalResponse.From(animal));
        });

        // Applicants only see animals they can apply for; staff, the manager and volunteers see all.
        animals.MapGet("/", async (HttpRequest http, PetAdoptionDbContext db) =>
        {
            var query = db.Animals.AsNoTracking();

            if (Roles.IsApplicant(Roles.Of(http)))
                query = query.Where(a => a.Status == AnimalStatus.Available);

            var list = await query.OrderBy(a => a.Name).ToListAsync();
            return Results.Ok(list.Select(AnimalResponse.From));
        });

        animals.MapGet("/{id:guid}", async (Guid id, PetAdoptionDbContext db) =>
        {
            var animal = await db.Animals.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            return animal is null ? Results.NotFound() : Results.Ok(AnimalResponse.From(animal));
        });
    }
}
