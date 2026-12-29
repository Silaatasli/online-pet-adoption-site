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

### First time setup (no programming tools needed)
You only need Docker Desktop and Git. The commands are the same on Windows, macOS and Linux.

1. Install and start [Docker Desktop](https://www.docker.com/products/docker-desktop/). Wait until it says it is
   running.
2. Get the code and go into its folder:
   ```bash
   git clone https://github.com/Silaatasli/online-pet-adoption-site.git
   cd online-pet-adoption-site
   ```
3. Start the system. The first start downloads and builds everything, which can take a few minutes:
   ```bash
   docker compose up -d --build
   ```
4. Open http://localhost:8080/health in a browser. It should show `Healthy`. If it does not, wait a minute and
   reload.
5. Open http://localhost:8080 to see the site. The animal list is empty until you load test data.

### Load test data
```bash
docker compose --profile seed run --rm seed
```
This adds 6 animals and 1 application through the API (script: [scripts/seed.sh](scripts/seed.sh)). The first time,
Docker also downloads a small image, so you will see some "Pulling" lines. At the end it prints an application number
(a long code, copy and paste it) and the email `test@example.com`; enter both on http://localhost:8080/status.html to
see the application's status. Run it once after a reset; running it again adds the animals a second time.

For the NFR measurements there is a larger set, 60 animals and 30 applications. Load it into an empty database; how to
measure is in [docs/nfr-measurements.md](docs/nfr-measurements.md):
```bash
docker compose --profile seed run --rm --entrypoint sh seed /scripts/seed-nfr.sh
```

### Reset to empty
```bash
docker compose down -v                   # stops everything and deletes all data
docker compose up -d                     # starts again with an empty database
```

Every merge to `main` publishes a container image to GitHub Packages,
`ghcr.io/silaatasli/online-pet-adoption-site`, tagged `sha-<commit>` and `latest`, for `linux/amd64` (Windows and Linux
PCs) and `linux/arm64` (Apple silicon Macs). To run a published image:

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
| `GET` | `/applications/{id}` | Staff, Manager | The application with the applicant's contact details and answers (home type, other pets, experience, reason). `403` for other roles, `404` if it does not exist |
| `POST` | `/applications/{id}/review` | Staff, Manager | Moves a Submitted application to UnderReview. `409` if the current status does not allow it, `404` if the application does not exist |
| `GET` | `/applications/{id}/status?email=...` | Everyone | The applicant's own application with a simple label (`Received`, `In review`, `Approved: home visit next`, `Adoption completed`, `Rejected` with the reason, `Closed: ...`, `Withdrawn`). No contact data. `403` if the email does not match the application, `404` if it does not exist |
| `POST` | `/applications/{id}/withdraw` | Applicants | Body: `{ "email": "..." }`, must match the application's email (`403` otherwise). Allowed before a decision; `409` after Approved or Rejected |
| `POST` | `/applications/{id}/approve` | Manager | Under Review only. Creates a Pending placement, sets the animal to `Pending` and puts the other open applications for that animal On Hold. `409` if the status does not allow it or the animal is not `Available` |
| `POST` | `/applications/{id}/reject` | Manager | Body: `{ "reason": "..." }`, required, at most 500 characters (`400` otherwise). From Under Review or On Hold; `409` otherwise |
| `GET` | `/applications/{id}/history` | Staff, Manager | Every status change of the application, oldest first: `from`, `to`, `actor` (`Applicant`, `Staff`, `Manager` or `System`), `at` and `reason`. The history cannot be changed or deleted |
| `GET` | `/applications/{id}/placement` | Staff, Manager | The placement created when the application was approved; `404` if there is none |
| `POST` | `/placements/{id}/visit` | Staff, Manager | Pending only. Records the home visit: `date`, `result` (`Passed` or `Failed`) and `note` (at most 500 characters). A `Failed` visit cancels the placement, with the same effects as cancel. `400` if the date or result is missing, or the result is `Failed` without a note; `409` if the placement is not Pending or already has a visit result (one result per placement, it cannot be changed) |
| `POST` | `/placements/{id}/finalize` | Manager | Pending only, after a `Passed` home visit (CH-2). The animal becomes `Adopted` and applications On Hold are Closed ("Animal adopted"). `409` if there is no Passed visit, the animal already has a finalized placement or another request changed the placement first |
| `POST` | `/placements/{id}/cancel` | Manager | Pending only. The animal is `Available` again, the approved application is Closed ("Placement cancelled") and applications On Hold go back to Under Review |

Database migrations: `dotnet tool restore`, then
`dotnet ef migrations add <Name> --project src/PetAdoption.Api --output-dir Data/Migrations`.

## Repository layout
- `src/PetAdoption.Domain` – core business rules
- `src/PetAdoption.Api` – HTTP API
- `tests/PetAdoption.Domain.Tests` – unit tests for business rules (TDD)
- `tests/PetAdoption.Api.Tests` – integration tests

## Project evidence
All evidence (requirements, models, TDD log, CI, deployments, defects, process measurements, client meetings) is
listed in [docs/evidence-index.md](docs/evidence-index.md). Release notes: [v1.0.0](docs/release-notes-v1.0.0.md).

## Third-party components and licenses
The project uses these external components. No other libraries are used; the web pages use no external scripts.

| Component | Used for | License |
|---|---|---|
| .NET 10, ASP.NET Core, Entity Framework Core (`Microsoft.*` packages, `dotnet-ef`) | Runtime, API, data access, migrations | MIT |
| Npgsql.EntityFrameworkCore.PostgreSQL | PostgreSQL provider for EF Core | PostgreSQL License |
| SQLite (through `Microsoft.EntityFrameworkCore.Sqlite`) | Database for the tests | Public domain |
| xUnit, xunit.runner.visualstudio | Test framework | Apache 2.0 |
| Microsoft.NET.Test.Sdk, coverlet.collector | Test runner, code coverage | MIT |
| Docker images `mcr.microsoft.com/dotnet/sdk` and `aspnet` | Build and run the API image | MIT |
| Docker image `postgres:17` | Database | PostgreSQL License |
| Docker image `curlimages/curl` | Loading test data (seed service in Docker Compose) | curl License (MIT-style) |
| GitHub Actions `actions/*` | CI checkout, .NET setup, artifacts | MIT |
| GitHub Actions `docker/*` | Image build and push | Apache 2.0 |

Package versions are in the `.csproj` files, `dotnet-tools.json`, `Dockerfile`, `docker-compose.yml` and
`.github/workflows/ci.yml`.

## Workflow
- Kanban board on Jira; every change is linked to a work item.
- Branch names: `feature/<KEY>-short-name`, `fix/<KEY>-short-name`.
- All changes go through a pull request with at least one review from another team member and a green CI run.

## Team
- Sıla Atasli (@Silaatasli)
- @yyonca
- @beyzaucarr
