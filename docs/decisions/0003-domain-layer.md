# Decision 0003: Business rules in a separate Domain layer

- Card: PA-15
- Date: 2026-12-15
- Status: Proposed (accepted when the PA-15 pull request is approved)

This records a choice the project has followed since the skeleton (`src/PetAdoption.Domain`); it was not written
down before.

## Context
The core rules of the project (allowed status changes, one finalized placement per animal, required fields) must
be developed test-first, with at least five documented Red–Green–Refactor cycles. Tests that need a web server or
a database are slower and fail for reasons that have nothing to do with the rule. The rules also change during
the project (for example CH-2, the home visit).

## Options
- **A: Separate Domain project.** Rules live in `PetAdoption.Domain`, which has no reference to ASP.NET Core or
  EF Core. The API loads the objects, calls the domain and saves the result.
- **B: Rules in the API endpoints.** Each endpoint checks its rules and writes to the database directly.

## Decision
Option A.

## Rationale
- A rule that needs only its own objects can be tested with a plain xUnit test in `tests/PetAdoption.Domain.Tests`:
  no server, no database. Cycles 1–7, 9, 10 and 13–15 in `docs/tdd-log.md` start with such a test.
- One rule has one place. For example, the status table in `AdoptionApplication` is used by review, approve,
  reject, withdraw and the placement changes, so a new endpoint cannot skip it.
- A rule change touches the domain class and its tests first, then the endpoint. This makes the evidence for a
  changed rule easy to follow.

## Trade-offs
- More code: request and response classes in the API (`ApplicationContracts.cs`, `PlacementContracts.cs`) map
  to and from domain objects, and domain classes need a private constructor for EF Core.
- Rules that need other records or a role stay in the API, because the domain has no database access and does
  not know the caller. Examples: one open application per applicant per animal (SR-8) and manager-only actions
  (SR-13, SR-17). These are tested with integration tests in `tests/PetAdoption.Api.Tests`; cycles 8, 11 and 12
  started there.
- Some rules are split. Approval (SR-16) changes the application, the animal, a new placement and the other
  applications: each change is checked in the domain, but the API decides which records to load.
- The API translates domain exceptions into HTTP status codes, so every endpoint needs this mapping.

## Consequences
- A new business rule starts with a failing test in `PetAdoption.Domain.Tests` when it needs only domain objects,
  and in `PetAdoption.Api.Tests` when it needs a query or a role.
- The Domain project must not reference the API, EF Core or ASP.NET Core packages.
