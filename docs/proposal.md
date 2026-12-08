# Project Proposal – Online Pet Adoption Site

## 1. Team and method

| Member | GitHub | Responsibility (in addition to coding, testing and reviewing) |
|--------|--------|------|
| Sıla Ataşli | @Silaatasli | CI, testing and delivery: pipeline, Docker, TDD evidence, releases |
| Yonca Yürükçü | @yyonca | Client and requirements: client sessions, meeting notes, requirements and change log |
| Beyza Uçar | @beyzaucarr | Flow and process: Kanban board, WIP limits, flow measures, improvement meetings |

Every member contributes requirements work, automated tests, implementation and reviews.

**Method: Kanban.** With three members, Kanban is the method the course allows for our team size (3–5).
It also suits a product whose core is a request lifecycle: adoption applications move through explicit states,
which maps naturally to a flow-based board. We will use XP engineering practices inside Kanban: TDD for business
rules, continuous integration and pairing on selected work items.

## 2. Client

**Simulated client:** Barkwood Animal Shelter, a small fictional municipal animal shelter.

- **Role:** shelter coordinator responsible for adoptions.
- **Goals:** keep animal records accurate, process applications fairly and in order, never place one animal with
  two adopters, and keep a traceable history of every decision.
- **Operating context:** a few staff members handle applications manually (paper forms and spreadsheets);
  decisions are made by authorized staff only.
- **Client role-player:** a student from another department plays the shelter coordinator. Feedback sessions are planned weekly and recorded in
  `docs/meetings/` with date, participants, findings and decisions.
- **Independent requirement review:** another course team (mutual review, arranged in week 1).

## 3. Problem and expected value

Adoption applications are tracked manually, so staff cannot easily see which animals are available, which
applications are pending, or who approved a decision. This leads to duplicate placements, lost applications and
no audit trail.

The system gives staff a single place to manage animal records and applications, enforces who may approve or
reject, prevents a second finalized placement for the same animal and records the history of every application.

## 4. Stakeholders

| Role | Uses the system? | Goals | Decision authority |
|------|------------------|-------|--------------------|
| Shelter staff | Yes (operates it) | Record animals, review applications quickly | Review applications, recommend decisions |
| Shelter manager | Yes | Fair, traceable decisions; no double placement | Approves or rejects applications, finalizes placements |
| Applicant (adopter) | Yes | Apply for an animal and know the application status | None |
| Veterinarian / volunteer | No (affected) | Animals only leave when health status allows | Can flag an animal as not ready for adoption (_to confirm with client_) |

Conflicts to explore with the client: applicants want fast decisions while the manager wants careful review;
staff want flexibility in status changes while the manager wants strict, auditable transitions.

## 5. System boundary and interfaces

- **Inside:** animal records, adoption applications, staff review, placement status, application history.
- **Interfaces:** HTTP API (and a simple web UI if time allows); persistence in a relational database.
- **Outside / simulated:** identity verification, payments, e-mail notifications.

## 6. Core capabilities (MVP)

1. **Animal records** – staff create and update animals; availability status.
2. **Adoption application** – an applicant submits an application for an available animal.
3. **Staff review** – only authorized staff approve or reject applications.
4. **Placement** – an approved application can be finalized; an animal cannot have two finalized placements.
5. **Application history** – every status change records who, when and why.

**Deferred features:** photo upload, e-mail notifications, applicant identity verification and payments.

## 7. Key rules (initial)

- An animal cannot have more than one finalized placement.
- Only authorized staff may approve or reject an application.
- Application and placement statuses follow explicitly defined transitions; any other transition is rejected.
- An applicant cannot hold two active applications for the same animal (_to confirm with client_).

Initial lifecycle candidates:

- Application: `Submitted → UnderReview → Approved | Rejected`, plus `Withdrawn` by the applicant before a decision.
- Animal: `Available → Reserved → Adopted`, plus `NotAvailable` (for example under medical care).

## 8. Candidate requirements

- **CR-1:** The system shall allow an applicant to submit an adoption application for an animal whose status is Available.
- **CR-2:** The system shall reject an approval or rejection request made by a user without the Staff Manager role and
  shall leave the application status unchanged.
- **CR-3:** The system shall reject finalizing a placement for an animal that already has a finalized placement and
  shall create no new placement record.

## 9. Preliminary scenario

**Competing applications for the same animal**

- **Initial state:** animal "Luna" is Available; applications A1 (applicant Ayşe) and A2 (applicant Mehmet) are both UnderReview.
- **Normal flow:** the manager approves A1 and finalizes the placement. Luna becomes Adopted.
- **Exception:** the manager then tries to finalize A2. The system rejects the request because Luna already has
  a finalized placement. A2 keeps its current status and no placement record is created.
- **Final state:** Luna is Adopted with exactly one placement (A1); the history shows both decisions.

## 10. Testable rule example

Given animal Luna has a finalized placement from application A1,
when a manager tries to finalize application A2 for Luna,
then the system rejects the request, A1's placement is unchanged and no new placement exists.

## 11. Change challenge (expected)

Introduce an additional staff review criterion or approval step before placement (for example, a required home
check). The instructor may provide a different change.

## 12. Stack and toolchain

| Capability | Tool |
|------------|------|
| Work management | Jira (Kanban board, space key `PA`) |
| Documentation | Versioned Markdown in this repository (`docs/`) |
| Version control | Git, GitHub (protected `main`, pull requests, reviews) |
| Build and tests | .NET 10 CLI, xUnit, coverlet |
| Continuous integration | GitHub Actions (`.github/workflows/ci.yml`) |
| Packaging and test deployment | Docker, Docker Compose (from week 3) |
| UML | PlantUML / Mermaid files in `docs/` |

## 13. Feedback and review plan

- Weekly session with the client role-player; notes in `docs/meetings/`.
- When feedback is not available, the open question and the assumption made are logged instead.
- At least one independent requirement review by another course team; issues found and decisions are recorded.

## 14. Initial risks

See [risk-register.md](risk-register.md).
