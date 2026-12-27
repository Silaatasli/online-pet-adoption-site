using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;
using PetAdoption.Domain;

namespace PetAdoption.Api.Applications;

public static class ApplicationEndpoints
{
    private const string DuplicateOpenApplication = "You already have an open application for this animal.";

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

            // Same applicant = same email, compared without case, until there is real authentication (A-9).
            var hasOpenApplication = await db.Applications.AnyAsync(a =>
                a.AnimalId == animal.Id &&
                a.ApplicantEmailKey == application.ApplicantEmailKey &&
                AdoptionApplication.OpenStatuses.Contains(a.Status));
            if (hasOpenApplication)
                return Results.Problem(DuplicateOpenApplication,
                    statusCode: StatusCodes.Status409Conflict);

            db.Applications.Add(application);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Two requests passed the check above at the same moment; the database index kept only one (PA-19).
                return Results.Problem(DuplicateOpenApplication,
                    statusCode: StatusCodes.Status409Conflict);
            }

            return Results.Json(ApplicationResponse.From(application), statusCode: StatusCodes.Status201Created);
        });

        // NFR-2: only staff and the manager see the applicant's contact details and answers.
        app.MapGet("/applications/{id:guid}", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsStaffOrManager(Roles.Of(http)))
                return Results.Problem("Only staff and the manager can see an application's details.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            return Results.Ok(ApplicationDetailsResponse.From(application));
        });

        app.MapPost("/applications/{id:guid}/review", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            var role = Roles.Of(http);
            if (!Roles.IsStaffOrManager(role))
                return Results.Problem("Only staff and the manager can review applications.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            return await ChangeStatus(db, application, () => application.StartReview(role));
        });

        // SR-15: staff and the manager see every status change, oldest first. There is no endpoint to change or delete
        // the history (NFR-3).
        app.MapGet("/applications/{id:guid}/history", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsStaffOrManager(Roles.Of(http)))
                return Results.Problem("Only staff and the manager can see the history of an application.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            return Results.Ok(application.History.OrderBy(c => c.At).Select(StatusChangeResponse.Of));
        });

        app.MapPost("/applications/{id:guid}/approve", async (Guid id, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsManager(Roles.Of(http)))
                return Results.Problem("Only the manager can approve applications.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            // SR-16: approval reserves the animal, creates a Pending placement and puts the other open applications
            // for the same animal on hold as a back-up.
            var animal = await db.Animals.SingleAsync(a => a.Id == application.AnimalId);
            var others = await db.Applications
                .Where(a => a.AnimalId == application.AnimalId && a.Id != application.Id &&
                            (a.Status == ApplicationStatus.Submitted || a.Status == ApplicationStatus.UnderReview))
                .ToListAsync();

            return await ChangeStatus(db, application, () =>
            {
                application.Approve();
                animal.MarkPending();
                db.Placements.Add(Placement.Create(application));
                foreach (var other in others)
                    other.PutOnHold();
            });
        });

        app.MapPost("/applications/{id:guid}/reject",
            async (Guid id, RejectApplicationRequest request, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsManager(Roles.Of(http)))
                return Results.Problem("Only the manager can reject applications.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            return await ChangeStatus(db, application, () => application.Reject(request.Reason));
        });

        // SR-23, NFR-2: the applicant follows their own application with a simple label. Until there is real login
        // the applicant is identified by email (A-9), so another email gets 403 and no data.
        app.MapGet("/applications/{id:guid}/status", async (Guid id, string? email, PetAdoptionDbContext db) =>
        {
            var application = await db.Applications.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            if (email is null || !SameEmail(application.Applicant.Email, email))
                return Results.Problem("You can only see your own application.",
                    statusCode: StatusCodes.Status403Forbidden);

            var placement = await db.Placements.AsNoTracking().FirstOrDefaultAsync(p => p.ApplicationId == id);
            return Results.Ok(ApplicantStatusResponse.From(application, placement?.Status));
        });

        app.MapPost("/applications/{id:guid}/withdraw",
            async (Guid id, WithdrawApplicationRequest request, HttpRequest http, PetAdoptionDbContext db) =>
        {
            if (!Roles.IsApplicant(Roles.Of(http)))
                return Results.Problem("Only the applicant can withdraw an application.",
                    statusCode: StatusCodes.Status403Forbidden);

            var application = await db.Applications.FirstOrDefaultAsync(a => a.Id == id);
            if (application is null)
                return Results.Problem("Application not found.", statusCode: StatusCodes.Status404NotFound);

            if (!SameEmail(application.Applicant.Email, request.Email))
                return Results.Problem("You can only withdraw your own application.",
                    statusCode: StatusCodes.Status403Forbidden);

            return await ChangeStatus(db, application, application.Withdraw);
        });
    }

    // A status change the lifecycle does not allow is a conflict with the current state (SR-12).
    // Missing input for the change, like an empty rejection reason, is a bad request.
    private static async Task<IResult> ChangeStatus(PetAdoptionDbContext db, AdoptionApplication application, Action change)
    {
        try
        {
            change();
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
        catch (ArgumentException ex)
        {
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request changed the application or its animal first, for example a second approval.
            return Results.Problem("This application or its animal was changed by another request. Load it again.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return Results.Ok(ApplicationResponse.From(application));
    }

    private static bool SameEmail(string a, string? b) =>
        string.Equals(a.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
}
