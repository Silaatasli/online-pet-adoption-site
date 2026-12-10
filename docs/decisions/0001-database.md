# Decision 0001: Database

- Card: PA-8
- Date: 2026-12-10
- Status: Accepted

## Context
The system must keep animals, applications, placements and their history after a restart. The template asks for a
server and a database that run together with Docker Compose. Tests must run on every pull request in CI without a
manually installed database.

## Options
- **A: PostgreSQL for the running system, SQLite for tests** (both through Entity Framework Core)
- **B: SQLite only**

## Decision
Option A.

## Rationale
- PostgreSQL runs as its own server container next to the API, which matches the Docker Compose requirement.
  SQLite is a file inside the API process, so there would be no separate database service.
- PostgreSQL handles concurrent writes with row-level locking, while SQLite allows only one writer at a time. This
  matters for "one finalized placement per animal" when two requests arrive together (R7, architecture decision 2
  in PA-15). Both databases support unique indexes, so the constraint itself is not the difference.
- Tests use an in-memory SQLite database. It needs no server, so tests stay fast and CI needs no extra setup.
- Entity Framework Core lets the same code talk to both databases.

## Consequences
- Developers need Docker to run the API with a real database (`docker compose up -d db`).
- SQLite and PostgreSQL differ in a few details (for example concurrency). The concurrency test for R7 in PA-9 may
  need PostgreSQL; this will be decided in PA-9.
