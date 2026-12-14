# Online Pet Adoption Site

Software Engineering semester project (2026 Fall). A system for an animal shelter to manage animal records,
adoption applications, staff review, placement status and application history.

## Tech stack
- C# / ASP.NET Core (.NET 10)
- Entity Framework Core, PostgreSQL (tests use in-memory SQLite)
- xUnit, coverlet
- GitHub Actions (CI)

## Run with Docker
Requirements: Docker. This starts the API and PostgreSQL together; the API waits until the database is ready.

```bash
docker compose up -d --build             # API on http://localhost:8080, database on port 15432
curl http://localhost:8080/health        # Healthy
docker compose down                      # stop (data is kept in the db-data volume)
```

Every merge to `main` publishes a container image to GitHub Packages,
`ghcr.io/silaatasli/online-pet-adoption-site`, tagged `sha-<commit>` and `latest`. To run a published image:

```bash
API_IMAGE=ghcr.io/silaatasli/online-pet-adoption-site:latest docker compose up -d --no-build
```

## Develop locally
Requirements: .NET 10 SDK, Docker (for the database).

```bash
dotnet restore
dotnet build
dotnet test                              # no database needed
docker compose up -d db                  # start PostgreSQL
dotnet run --project src/PetAdoption.Api
```

The local connection string is in `src/PetAdoption.Api/appsettings.Development.json`.
Database choice: see [docs/decisions/0001-database.md](docs/decisions/0001-database.md).

Health check: `GET /health` returns `Healthy` (it also checks the database connection).
The database schema is created and updated automatically when the API starts.

## API
Authentication is simulated: send the role in the `X-Role` header (`Applicant`, `Volunteer`, `Staff`, `Manager`).
A request without the header, or with an unknown role, is treated as an applicant.

| Method | Path | Who | Notes |
|---|---|---|---|
| `POST` | `/animals` | Staff, Manager | Required: name, species, age, gender, healthStatus. Optional: photoUrl, breed, size, vaccinationInfo, description |
| `GET` | `/animals` | Everyone | Applicants see only `Available` animals; other roles see all |
| `GET` | `/animals/{id}` | Everyone | `404` if the animal does not exist |
| `POST` | `/applications` | Applicants | Required: animalId, name, phone, email, address, homeType, otherPets, experience, reason. `400` if the animal is not `Available` or a field is missing, `404` if the animal does not exist, `409` if the same email already has an open application for that animal |
| `POST` | `/applications/{id}/review` | Staff, Manager | Moves a Submitted application to UnderReview. `409` if the current status does not allow it, `404` if the application does not exist |
| `POST` | `/applications/{id}/withdraw` | Applicants | Body: `{ "email": "..." }`, must match the application's email (`403` otherwise). Allowed before a decision; `409` after Approved or Rejected |

Database migrations: `dotnet tool restore`, then
`dotnet ef migrations add <Name> --project src/PetAdoption.Api --output-dir Data/Migrations`.

## Repository layout
- `src/PetAdoption.Domain` – core business rules
- `src/PetAdoption.Api` – HTTP API
- `tests/PetAdoption.Domain.Tests` – unit tests for business rules (TDD)
- `tests/PetAdoption.Api.Tests` – integration tests

## Workflow
- Kanban board on Jira; every change is linked to a work item.
- Branch names: `feature/<KEY>-short-name`, `fix/<KEY>-short-name`.
- All changes go through a pull request with at least one review from another team member and a green CI run.

## Team
- Sıla Atasli (@Silaatasli)
- @yyonca
- @beyzaucarr
