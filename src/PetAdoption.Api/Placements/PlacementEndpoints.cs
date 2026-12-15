using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Placements;

public static class PlacementEndpoints
{
    public static void MapPlacementEndpoints(this IEndpointRouteBuilder app)
    {
        // The placement that the approval of this application created (SR-16).
        app.MapGet("/applications/{id:guid}/placement", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsStaffOrManager(Roles.Of(http)))
                return Results.Problem("Only staff and the manager can view placements.",
                    statusCode: StatusCodes.Status403Forbidden);

            var placement = await db.Placements.AsNoTracking().FirstOrDefaultAsync(p => p.ApplicationId == id);
            return placement is null
                ? Results.Problem("Placement not found.", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(PlacementResponse.From(placement));
        });

        // SR-20, CH-2: staff or the manager record the home visit; a note is required when it failed.
        app.MapPost("/placements/{id:guid}/visit",
            async (Guid id, RecordVisitRequest request, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsStaffOrManager(Roles.Of(http)))
                return Results.Problem("Only staff and the manager can record a home visit.",
                    statusCode: StatusCodes.Status403Forbidden);

            if (request.Date is null || request.Result is null)
                return Results.Problem("The visit date and result are required.",
                    statusCode: StatusCodes.Status400BadRequest);

            var placement = await db.Placements.FirstOrDefaultAsync(p => p.Id == id);
            if (placement is null)
                return Results.Problem("Placement not found.", statusCode: StatusCodes.Status404NotFound);

            var animal = await db.Animals.SingleAsync(a => a.Id == placement.AnimalId);
            var approved = await db.Applications.SingleAsync(a => a.Id == placement.ApplicationId);
            var onHold = await db.Applications
                .Where(a => a.AnimalId == placement.AnimalId && a.Status == ApplicationStatus.OnHold)
                .ToListAsync();

            return await Save(db, placement, () =>
            {
                placement.RecordVisit(request.Date.Value, request.Result.Value, request.Note);

                // A failed visit cancels the placement, so the cancellation rules apply (SR-22).
                if (placement.Status == PlacementStatus.Cancelled)
                    ApplyCancellation(animal, approved, onHold);
            });
        });

        // SR-17, SR-18, SR-19: the animal is Adopted and the applications on hold are closed.
        app.MapPost("/placements/{id:guid}/finalize", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsManager(Roles.Of(http)))
                return Results.Problem("Only the manager can finalize a placement.",
                    statusCode: StatusCodes.Status403Forbidden);

            var placement = await db.Placements.FirstOrDefaultAsync(p => p.Id == id);
            if (placement is null)
                return Results.Problem("Placement not found.", statusCode: StatusCodes.Status404NotFound);

            var animal = await db.Animals.SingleAsync(a => a.Id == placement.AnimalId);
            var onHold = await db.Applications
                .Where(a => a.AnimalId == placement.AnimalId && a.Status == ApplicationStatus.OnHold)
                .ToListAsync();

            return await Save(db, placement, () =>
            {
                placement.MarkFinalized(animal);
                foreach (var application in onHold)
                    application.Close(AdoptionApplication.AnimalAdoptedReason);
            });
        });

        // SR-17 and client interview 2, Q1: the animal is Available again, the approved application is closed
        // and the applications on hold are reviewed again.
        app.MapPost("/placements/{id:guid}/cancel", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsManager(Roles.Of(http)))
                return Results.Problem("Only the manager can cancel a placement.",
                    statusCode: StatusCodes.Status403Forbidden);

            var placement = await db.Placements.FirstOrDefaultAsync(p => p.Id == id);
            if (placement is null)
                return Results.Problem("Placement not found.", statusCode: StatusCodes.Status404NotFound);

            var animal = await db.Animals.SingleAsync(a => a.Id == placement.AnimalId);
            var approved = await db.Applications.SingleAsync(a => a.Id == placement.ApplicationId);
            var onHold = await db.Applications
                .Where(a => a.AnimalId == placement.AnimalId && a.Status == ApplicationStatus.OnHold)
                .ToListAsync();

            return await Save(db, placement, () =>
            {
                placement.Cancel();
                ApplyCancellation(animal, approved, onHold);
            });
        });
    }

    // SR-25 and client interview 2, Q1: after a cancelled placement the approved application is closed, the animal is
    // Available again and the applications on hold are reviewed again.
    private static void ApplyCancellation(Animal animal, AdoptionApplication approved, List<AdoptionApplication> onHold)
    {
        approved.Close(AdoptionApplication.PlacementCancelledReason);

        // If another placement was already finalized, the animal stays Adopted and nobody is waiting.
        if (animal.Status != AnimalStatus.Pending)
            return;

        animal.Release();
        foreach (var application in onHold)
            application.ReturnToReview();
    }

    // A change the rules do not allow is a conflict with the current state. Two more conflicts are only seen when
    // saving: another request changed this placement first (concurrency token on the status), or another placement
    // for the animal was finalized first (unique index, SR-18).
    private static async Task<IResult> Save(PetAdoptionDbContext db, Placement placement, Action change)
    {
        try
        {
            change();
        }
        catch (ArgumentException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Results.Problem("This placement was changed by another request. Load it again.",
                statusCode: StatusCodes.Status409Conflict);
        }
        catch (DbUpdateException) when (placement.Status == PlacementStatus.Finalized)
        {
            return Results.Problem("This animal already has a finalized placement.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return Results.Ok(PlacementResponse.From(placement));
    }
}
