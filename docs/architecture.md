# Architecture

- Cards: PA-15, PA-36 (update)
- Date: 2026-12-27
- Version: 0.2

## 1. Overview

```mermaid
flowchart LR
    Browser["Applicant's browser"]
    Client["HTTP client<br/>(staff and manager, tests, curl)"]
    subgraph Container["API container"]
        Pages["Applicant pages<br/>(static files in wwwroot)"]
        Api["PetAdoption.Api<br/>endpoints, roles, persistence"]
        Domain["PetAdoption.Domain<br/>entities and business rules"]
    end
    DB[("PostgreSQL<br/>(SQLite in tests)")]

    Browser -- "HTML, CSS" --> Pages
    Browser -- "JSON over HTTP" --> Api
    Client -- "JSON over HTTP<br/>X-Role header" --> Api
    Api -- "method calls" --> Domain
    Api -- "EF Core" --> DB
```

The API depends on the Domain; the Domain depends on nothing. The applicant pages (animal list, application form,
application status) are served by the API and use the same endpoints; there are no staff pages. Docker Compose
(`docker-compose.yml`) runs the API and PostgreSQL as two containers. Database choice: [decision 0001](decisions/0001-database.md).

## 2. Responsibilities

| Part | Responsible for | Not responsible for |
|---|---|---|
| `PetAdoption.Domain` | Entities (`Animal`, `AdoptionApplication`, `Placement`), required fields and lengths, allowed status changes (SR-12), rules that need only domain objects (SR-7, SR-10, SR-14, SR-18, SR-20 to SR-22), the applicant's status labels (SR-23) | HTTP, roles, database, rules that need a query |
| `PetAdoption.Api` | HTTP endpoints, request and response formats, role checks (`Roles.cs`), loading the records a rule needs (SR-5 filter, SR-8, SR-16, SR-19, SR-25), saving with EF Core, migrations, health check (`GET /health`), serving the applicant pages | Deciding whether a status change is allowed |
| Database | Keeping data after a restart, foreign keys, one Finalized placement per animal and one open application per applicant per animal (unique indexes), refusing a save when another request changed the same row first (concurrency tokens) | Business messages to the user |

Why the rules are in a separate layer: [decision 0003](decisions/0003-domain-layer.md). Why the Luna rule is in
the domain and in the database: [decision 0002](decisions/0002-second-placement-guard.md).

## 3. Interfaces

### 3.1 HTTP API (implemented on `main`)

| Method and path | Roles | Result | Requirements |
|---|---|---|---|
| `GET /health` | any | `Healthy` when the database is reachable | DoD (smoke test) |
| `POST /animals` | Staff, Manager | 201, 400 missing field, 403 | SR-1, SR-2 |
| `GET /animals` | any | Applicants: Available only; others: all | SR-5 |
| `GET /animals/{id}` | any | 200, 404 | SR-5 |
| `POST /applications` | Applicant | 201, 400 invalid or animal not Available, 403, 404, 409 open application exists | SR-6, SR-7, SR-8 |
| `GET /applications/{id}` | Staff, Manager | 200 the application with the applicant's contact details and answers (home type, other pets, experience, reason), 403, 404 | NFR-2 |
| `GET /applications/{id}/status?email=` | any, with the application's email | 200 a simple label, and the reason when Rejected; no contact details. 403 another email, 404 | SR-23, SR-14, NFR-2 |
| `POST /applications/{id}/review` | Staff, Manager | 200 UnderReview, 403, 404, 409 not Submitted | SR-11, SR-12 |
| `POST /applications/{id}/approve` | Manager | 200 Approved; animal Pending, Pending placement created, other open applications On Hold. 403, 404, 409 status or animal does not allow it, or another request was first | SR-4, SR-13, SR-16 |
| `POST /applications/{id}/reject` | Manager | 200 Rejected. Body `{ "reason" }`: 400 missing or over 500 characters. 403, 404, 409 | SR-13, SR-14 |
| `POST /applications/{id}/withdraw` | Applicant (same email) | 200 Withdrawn, 403, 404, 409 after a decision | SR-10, SR-12 |
| `GET /applications/{id}/history` | Staff, Manager | 200 every status change, oldest first (from, to, actor, time, reason). 403, 404. No endpoint changes or deletes it (405) | SR-15, NFR-3 |
| `GET /applications/{id}/placement` | Staff, Manager | 200 the placement of this application, 403, 404 | SR-16 |
| `POST /placements/{id}/visit` | Staff, Manager | 200 visit recorded; a Failed visit cancels the placement, with the same effects as cancel. 400 date or result missing, Failed without a note, or note over 500 characters. 403, 404, 409 not Pending, visit already recorded, or another request was first | SR-20, SR-22, SR-25 |
| `POST /placements/{id}/finalize` | Manager | 200 Finalized; animal Adopted, applications On Hold Closed ("Animal adopted"). 403, 404, 409 not Pending, no Passed home visit, animal already Adopted, or another request was first | SR-4, SR-17, SR-18, SR-19, SR-21 |
| `POST /placements/{id}/cancel` | Manager | 200 Cancelled; animal Available, approved application Closed ("Placement cancelled"), applications On Hold back to Under Review. 403, 404, 409 | SR-17, SR-25 |

Errors use the Problem Details format. A status change the lifecycle does not allow returns `409 Conflict`, and
so does a save that loses to another request at the same moment. The README has the request bodies.

Roles: the caller's role comes from the `X-Role` header (simulated authentication). A missing or unknown role is
treated as Applicant, the role with the least access.

### 3.2 Domain interface (used by the API)

| Member | Rule |
|---|---|
| `Animal.Create(...)` | Required fields, maximum lengths, age not negative (SR-1, SR-2) |
| `Animal.MarkPending()`, `Release()`, `MarkAdopted()` | Set by the system only (SR-4); Pending only from Available, Release only from Pending |
| `AdoptionApplication.Submit(animalId, animalStatus, applicant)` | Animal must be Available, all applicant fields required (SR-6, SR-7) |
| `AdoptionApplication.MoveTo(target)` | Only the changes in the status table (SR-12, see the state diagram) |
| `StartReview(actor)`, `Withdraw()`, `Approve()` | Review only from Submitted and only by Staff or Manager; withdraw only before a decision (SR-10) |
| `AdoptionApplication.History` | Every status change adds a line: from, to, actor (role or "System"), time, reason (SR-15) |
| `Reject(reason)` | Reason required, at most 500 characters (SR-14) |
| `PutOnHold()`, `Close(reason)`, `ReturnToReview()` | Changes made by the system around a placement (SR-16, SR-19, SR-25) |
| `AdoptionApplication.OpenStatuses` | Statuses that count as open for SR-8 |
| `Placement.Create(application)` | Only for an Approved application; starts Pending (SR-16) |
| `Placement.RecordVisit(date, result, note)` | Only from Pending and only once; a Failed visit needs a note and cancels the placement; note at most 500 characters (SR-20, SR-22) |
| `Placement.MarkFinalized(animal)`, `Cancel()` | Only from Pending; finalize refused without a Passed home visit or when the animal is already Adopted (SR-17, SR-18, SR-21) |
| `ApplicantStatus.LabelFor(application, placementStatus)` | The label the applicant sees (SR-23) |

The domain reports a broken rule with an exception: `ArgumentException` for invalid input,
`InvalidOperationException` for a change the current state does not allow. The status-change endpoints map them
to 400 and 409; `POST /applications` maps both to 400.

### 3.3 Not implemented

- SR-3 change animal availability.
- SR-9 edit application.
- The staff recommendation: part of SR-11, and SR-24.
- NFR-5 staff pages.

## 4. Models

| Diagram | File | Requirements |
|---|---|---|
| Use case | [uml/use-case.md](uml/use-case.md) | UR-1 to UR-7 |
| Class (core domain) | [uml/class-diagram.md](uml/class-diagram.md) | SR-1, SR-4, SR-6, SR-8, SR-12 to SR-23, SR-25 |
| State (application) | [uml/application-state.md](uml/application-state.md) | SR-10 to SR-14, SR-16, SR-19, SR-22, SR-25 |
| Sequence: submit an application | [uml/sequence-submit-application.md](uml/sequence-submit-application.md) | SR-6, SR-7, SR-8 |
| Sequence: finalize a placement, second placement rejected | [uml/sequence-finalize-placement.md](uml/sequence-finalize-placement.md) | SR-17, SR-18, SR-19, SR-21, R7 |

Diagrams are written in Mermaid, so GitHub shows them in the Markdown files and they can change in the same pull
request as the code. Use cases that are agreed but not built are dashed in the use case diagram.

## History

| Date | Change |
|---|---|
| 2026-12-15 | First version (PA-15), after PA-9 and PA-10 were merged |
| 2026-12-16 | PA-12: application history endpoint and domain members |
| 2026-12-24 | PA-36: brought in line with the code after PA-19, PA-20, PA-22 and PA-32 (home visit, applicant status and pages, contact details, one open application in the database) |
| 2026-12-27 | PA-36: staff and the manager also see the applicant's answers (PA-37) |
