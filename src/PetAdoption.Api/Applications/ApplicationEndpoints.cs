using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Applications;

public static class ApplicationEndpoints
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/applications", async (SubmitApplicationRequest request, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsApplicant(Roles.Of(http)))
                return Results.Problem("Only applicants can submit applications.",
                    statusCode: StatusCodes.Status403Forbidden);

            var animal = await db.Animals.AsNoTracking().FirstOrDefaultAsync(a => a.Id == request.AnimalId);
            if (animal is null)
                return Results.Problem("Animal not found.", statusCode: StatusCodes.Status404NotFound);

            AdoptionApplication application;
            try
            {
                application = AdoptionApplication.Submit(animal.Id, animal.Status, request.ToApplicant());
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }

            // Same applicant = same email, compared without case, until there is real authentication.
            var email = application.Applicant.Email.Trim().ToLower();
            var hasOpenApplication = await db.Applications.AnyAsync(a =>
                a.AnimalId == animal.Id &&
                a.Applicant.Email.Trim().ToLower() == email &&
                AdoptionApplication.OpenStatuses.Contains(a.Status));
            if (hasOpenApplication)
                return Results.Problem("You already have an open application for this animal.",
                    statusCode: StatusCodes.Status409Conflict);

            db.Applications.Add(application);
            await db.SaveChangesAsync();

            return Results.Json(ApplicationResponse.From(application), statusCode: StatusCodes.Status201Created);
        });
    }
}
