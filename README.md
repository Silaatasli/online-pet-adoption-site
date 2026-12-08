# Online Pet Adoption Site

Software Engineering semester project (2026 Fall). A system for an animal shelter to manage animal records,
adoption applications, staff review, placement status and application history.

## Tech stack
- C# / ASP.NET Core (.NET 10)
- xUnit, coverlet
- GitHub Actions (CI)

## Getting started
Requirements: .NET 10 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/PetAdoption.Api
```

Health check: `GET /health` returns `Healthy`.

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
