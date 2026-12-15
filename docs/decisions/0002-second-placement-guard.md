# Decision 0002: Second placement prevented in the domain and by the database

- Card: PA-15 (implemented in PA-9, pull request #14)
- Date: 2026-12-15
- Status: Accepted (implemented on `main`)

## Context
SR-18: the system shall reject finalizing a placement for an animal that already has a Finalized placement and
shall not create a new placement record. This is the most important rule for the client ("no double placement",
proposal section 4, CR-3, the Luna scenario). Risk R7: two requests that arrive at the same time could both pass a
check in code, because each one reads the data before the other one saves.

## Options
- **A: Domain check only.** The domain refuses to finalize when the animal is already Adopted.
- **B: Database constraint only.** A unique index allows at most one Finalized placement per animal; the API turns
  the database error into a response.
- **C: Both.** The domain check handles the normal case with a clear message; the database catches requests that
  save at the same moment.

## Decision
Option C.

## Rationale
- The domain check can be developed test-first like the other rules (TDD cycle 15) and gives the user a clear
  reason (`409 Conflict`, "This animal already has a finalized placement.").
- A check in code alone cannot stop two concurrent requests (R7). The database checks a unique index inside the
  save, so the second save fails, whatever the timing.
- A constraint alone would work, but a rule that is visible only as a database error is hard to test without a
  database and gives a poor error message.
- PostgreSQL and SQLite both support a unique index with a filter, so the same index works in production and in
  tests. Decision 0001 chose PostgreSQL partly for this reason.

## How it is implemented
- Domain: `Placement.MarkFinalized(animal)` throws `InvalidOperationException` when the placement is not Pending
  or the animal is already Adopted (`src/PetAdoption.Domain/Placement.cs`).
- Database: unique index `IX_Placements_AnimalId_Finalized` on `Placements (AnimalId)` with filter
  `"Status" = 'Finalized'` (migration `AddPlacements`, `PetAdoptionDbContext`).
- Concurrency tokens: `Placement.Status` and `Animal.Status`. When two requests change the same placement or the
  same animal at the same moment, the second save changes no row and fails. This also stops two approvals for the
  same animal at the same moment (found in review of pull request #14).
- API: a failed save becomes `409 Conflict`, not `500` (`Save` in `PlacementEndpoints.cs`, `ChangeStatus` in
  `ApplicationEndpoints.cs`). The whole save is rolled back.

## Trade-offs
- The rule is in two places. If it changes, the domain and the index must change together, and both kinds of test
  must be updated.
- The API has to know which database errors mean a business conflict.
- SQLite in memory runs one request at a time, so it cannot show a real race. PA-9 added
  `FileDatabaseApiFactory` (a SQLite file database, one connection per request) for the concurrency tests, and the
  flow was also checked by hand on PostgreSQL. PostgreSQL is not part of CI.

## Consequences
- Tests: domain tests in `PlacementTests.cs`; integration tests in `PlacementEndpointsTests.cs` (Luna rule through
  the API, the index without the domain check) and `PlacementConcurrencyTests.cs` (two finalize requests, finalize
  and cancel together, two approvals together).
- Risk R7 is covered by these tests. Closing it in the risk register is the owner's decision.
- The sequence diagram [sequence-finalize-placement.md](../uml/sequence-finalize-placement.md) shows both guards.
