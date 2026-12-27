# Software Requirements Specification

- Cards: PA-14, PA-17 (review), PA-21 (acceptance scenarios), PA-34 (update after PA-12, PA-20, PA-22, PA-33), PA-32, PA-23, PA-27, PA-37
- Version: 1.7
- Date: 2026-12-27
- Author: Yonca
- Based on: [initial-requirements.md](initial-requirements.md) (PA-5, v0.3), INT-1 (PA-4), INT-2 (PA-16), INT-3 (PA-27)
- Sources:
  - INT-1: first client interview, [docs/meetings/2026-12-09-client-interview-1.md](../meetings/2026-12-09-client-interview-1.md)
  - INT-2: second client interview, [docs/meetings/2026-12-12-client-interview-2.md](../meetings/2026-12-12-client-interview-2.md)
  - INT-3: final client session, [docs/meetings/2026-12-23-client-interview-3.md](../meetings/2026-12-23-client-interview-3.md)
  - PROP: project proposal, [docs/proposal.md](../proposal.md)
  - REV-1: independent review by another team, [docs/reviews/2026-12-srs-review.md](../reviews/2026-12-srs-review.md)

This document is the requirements catalogue for the first version. It keeps the IDs from the initial requirements,
so cards, code comments and tests that already use them stay valid. From now on, changes to requirements are made
here and recorded in the change log (section 9).

## 1. How to read the catalogue

Each requirement has these fields:

| Field | Meaning |
|---|---|
| ID | UR = user requirement, SR = system requirement, NFR = non-functional requirement |
| Statement | What is required |
| Class | User or system, functional or non-functional |
| Source | Where it came from (interview question, proposal, change) |
| Rationale | Why it is needed |
| Priority | MoSCoW: **Must** = core rule or first demo, **Should** = first version, **Could** = only if time allows |
| Depends on | Other requirements it needs |
| Status | Build progress: Agreed = confirmed by the client, not built yet; Partly done = some of it is built; Done = built and tested. Changes are shown in Version and in the change log (section 9). |
| Version | SRS version in which the requirement was added or last changed |
| Verification | T = automated test, I = inspection (review of code or data), D = demonstration to the client, M = measurement |

To keep the tables readable, the fields are split into two tables per group: the catalogue (statement, class,
source, priority, status, version) and the rationale table (rationale, dependencies, verification).

## 2. Roles

| Role | Description |
|---|---|
| Manager | Approves or rejects applications, finalizes or cancels placements |
| Staff | Adds and updates animals, reviews applications, gives recommendations, records home visits |
| Volunteer | Can only view animals |
| Applicant | Applies for an animal from the public site |

The vet and the applicant's family are affected but do not use the system. Staff enter the vet's health info.

Login is simulated in this version: the caller's role comes from the `X-Role` request header (`Api/Roles.cs`), and a
request without a known role is treated as an applicant. An applicant is identified by their email address (A-9).
Real user accounts and login are out of scope (section 8).

## 3. User requirements

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| UR-1 | Staff want to keep all animal records in one place so they can see each animal's status quickly. | User, functional | INT-1 General, Animals | Must | Partly done | 0.1 |
| UR-2 | Applicants want to see the available animals and apply for one online, also from their phone. | User, functional | INT-1 Applications, Other | Must | Done | 0.1 |
| UR-3 | Applicants want to edit or withdraw their application and see its status at every step. | User, functional | INT-1 Applications, Decisions; INT-2 Q5 | Should | Partly done | 1.0 |
| UR-4 | Staff want to review applications, including the applicant's answers, and give a recommendation to the manager. | User, functional | INT-1 People, Decisions; INT-3 | Should | Partly done | 1.7 |
| UR-5 | The manager wants to approve or reject applications with a reason, and only the manager can do this. | User, functional | INT-1 Decisions; PROP CR-2 | Must | Done | 0.1 |
| UR-6 | The manager wants to finalize one placement per animal, after a home visit, and handle the other applications for that animal. | User, functional | INT-1 Placement; INT-2 Q2 | Must | Done | 0.3 |
| UR-7 | The manager wants to see who made each decision, when and why. | User, functional | INT-1 Decisions | Should | Done | 0.1 |

| ID | Rationale | Depends on | Verification |
|---|---|---|---|
| UR-1 | Today the shelter keeps records on paper and in spreadsheets, so staff cannot see which animals are available (PROP 3). | none | D |
| UR-2 | Most applicants use their phones (INT-2 Q4). Online applications replace paper forms. | UR-1 | D |
| UR-3 | Applicants often call the shelter to ask about their application. Showing the status at every step reduces these calls (INT-2 Q5). | UR-2 | D |
| UR-4 | Staff know the applicants best, but the decision stays with the manager (INT-1 People). | UR-2 | D |
| UR-5 | Decisions must be made only by authorized staff (PROP 2). A reason makes a rejection fair and clear. | UR-4 | D |
| UR-6 | An animal must never be placed with two adopters (PROP CR-3). The home visit checks the new home first (CH-2). | UR-5 | D |
| UR-7 | The shelter has no audit trail today and cannot say who approved a decision (PROP 3). | UR-5, UR-6 | D |

## 4. System requirements

### 4.1 Animals

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| SR-1 | The system shall let staff and the manager add an animal with name, species, age, gender and health status (required), and photo, breed, size, vaccination info and description (optional). | System, functional | INT-1 Animals; CH-1 | Must | Done | 0.2 |
| SR-2 | The system shall reject saving an animal if a required field is missing. | System, functional | INT-1 Animals | Must | Done | 0.1 |
| SR-3 | The system shall let staff and the manager change an animal's status between Available and Not Available. | System, functional | INT-1 Animals | Should | Agreed | 0.1 |
| SR-4 | The system shall set an animal to Pending when an application for it is approved, and to Adopted when its placement is finalized. Users shall not set Pending or Adopted by hand. | System, functional | INT-1 Animals | Must | Done | 0.1 |
| SR-5 | The system shall list Available animals to applicants and all animals to staff, the manager and volunteers. | System, functional | INT-1 Animals, Other | Must | Done | 0.1 |

| ID | Rationale | Depends on | Verification |
|---|---|---|---|
| SR-1 | These are the fields the shelter fills in today. Photo is optional to keep the first version simple (CH-1). | none | T |
| SR-2 | An animal without basic data cannot be shown or matched to an applicant. | SR-1 | T |
| SR-3 | Some animals are temporarily not ready for adoption, for example during treatment. | SR-1 | T |
| SR-4 | If users set these statuses by hand, the animal status and the placement could disagree. | SR-16, SR-17 | T |
| SR-5 | Applicants should only see animals they can apply for (A-5). Staff need the full list. | SR-1, A-5 | T |

### 4.2 Applications

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| SR-6 | The system shall let an applicant submit an application for an Available animal with name, phone, email, address, home type, other pets, experience with animals and reason for choosing the animal. The new application gets status Submitted. | System, functional | INT-1 Applications; PROP CR-1 | Must | Done | 0.1 |
| SR-7 | The system shall reject an application for an animal that is not Available. | System, functional | INT-1 Animals; PROP CR-1 | Must | Done | 0.1 |
| SR-8 | The system shall reject a second application from the same applicant for the same animal while the first one is still open. Applying for different animals is allowed. | System, functional | INT-1 Applications | Must | Done | 0.1 |
| SR-9 | The system shall let an applicant edit their application only while its status is Submitted. | System, functional | INT-1 Applications | Should | Agreed | 0.1 |
| SR-10 | The system shall let an applicant withdraw their application before it is approved or rejected. | System, functional | INT-1 Applications | Should | Done | 0.1 |
| SR-11 | The system shall let staff move an application to Under Review and add a recommendation. | System, functional | INT-1 People, Decisions | Should | Partly done | 0.1 |
| SR-12 | The system shall allow only the application status changes in the transition table in section 6.2. Any other change shall be rejected and the status left unchanged. | System, functional | INT-1 Applications, Placement; INT-2 Q3; A-6; A-7 | Must | Done | 1.0 |
| SR-23 | The system shall show the applicant the status of their application at every step, using these labels: Submitted = "Received", Under Review and On Hold = "In review", Approved = "Approved: home visit next", Rejected = "Rejected" with the reason, Closed = "Closed: " followed by the closure reason ("Closed: animal adopted" or "Closed: placement cancelled"), Finalized placement = "Adoption completed". | System, functional | INT-2 Q5; REV-1 R-01 | Should | Done | 1.1 |

| ID | Rationale | Depends on | Verification |
|---|---|---|---|
| SR-6 | These are the questions on the shelter's paper form (INT-1 Applications). | SR-5 | T |
| SR-7 | An animal that is Pending, Adopted or Not Available cannot be given to a new applicant. | SR-4 | T |
| SR-8 | Duplicate applications make the review queue longer and are unfair to other applicants. | SR-6 | T |
| SR-9 | After a review has started, a changed application would no longer match what staff reviewed. | SR-6 | T |
| SR-10 | Applicants change their mind. Withdrawing after a decision would break the placement flow. | SR-6, SR-12 | T |
| SR-11 | Staff know the applicant; the manager uses their recommendation to decide (INT-1 People). | SR-6 | T |
| SR-12 | A fixed lifecycle stops mistakes such as approving a rejected application (INT-1 Applications). | SR-6 | T |
| SR-23 | Applicants want to know where they are. Simple labels hide internal statuses such as On Hold (INT-2 Q5). | SR-12 | T, D |

A withdrawn application is shown as "Withdrawn". INT-2 did not give a label for it; the client confirmed it in INT-3 Q2.

### 4.3 Decisions

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| SR-13 | The system shall allow only the manager to approve or reject an application. A request from any other role shall be rejected and the application status left unchanged. | System, functional | INT-1 Decisions; PROP CR-2 | Must | Done | 0.1 |
| SR-14 | The system shall require a reason when an application is rejected and show that reason to the applicant. | System, functional | INT-1 Decisions; INT-2 Q3 | Must | Done | 0.1 |
| SR-15 | The system shall record, for every decision and status change, who made it, when and the reason if there is one. A reason is recorded for every rejection (SR-14) and every closure ("Animal adopted", "Placement cancelled"). Changes made automatically by the system are recorded with the actor "System". | System, functional | INT-1 Decisions; REV-1 R-10 | Should | Done | 1.1 |
| SR-24 | The system shall show the staff recommendation only to staff and the manager. It shall not be returned to applicants or volunteers. | System, functional | INT-2 Q6 | Should | Agreed | 1.0 |

| ID | Rationale | Depends on | Verification |
|---|---|---|---|
| SR-13 | Only authorized staff may decide (PROP CR-2). | none | T |
| SR-14 | A rejection without a reason feels unfair and leads to calls to the shelter. | SR-13 | T |
| SR-15 | The shelter needs to answer "who decided this and why" later (UR-7). The actor is a role, not a person (A-10). | SR-12, SR-13 | T, I |
| SR-24 | The recommendation is an internal note. The applicant only sees the final decision (INT-2 Q6). | SR-11 | T |

### 4.4 Placement

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| SR-16 | The system shall refuse to approve an application when its animal is not Available, for example because it already has a Pending placement, and leave the application unchanged. When an application is approved, the system shall create a placement with status Pending and move the other open applications for the same animal to On Hold. | System, functional | INT-1 Placement; A-7; REV-1 R-07 | Must | Done | 1.1 |
| SR-17 | The system shall let the manager mark a Pending placement as Finalized or Cancelled. Finalizing requires a Passed home visit (SR-21, CH-2). Only the placement status changes in the placement transition table in section 6.2 are allowed. | System, functional | INT-1 Placement; CH-2; REV-1 R-02 | Must | Done | 1.1 |
| SR-18 | The system shall reject finalizing a placement for an animal that already has a Finalized placement, and shall not create a new placement record. This also applies when two finalize requests for the same animal arrive at the same time. | System, functional | INT-1 Placement; PROP CR-3; REV-1 R-12 | Must | Done | 1.1 |
| SR-19 | When a placement is finalized, the system shall close the On Hold applications for that animal with reason "Animal adopted". The approved application stays Approved. | System, functional | INT-1 Placement; INT-2 Q3; REV-1 R-09 | Should | Done | 1.1 |
| SR-20 | The system shall let staff and the manager record a home visit for a Pending placement with a date, a result (Passed or Failed) and a note. The note is required when the result is Failed. Only one visit result can be recorded per placement, and it cannot be changed. | System, functional | INT-2 Q2; CH-2; REV-1 R-08 | Must | Done | 1.1 |
| SR-21 | The system shall reject finalizing a placement that has no Passed home visit and leave the placement Pending. | System, functional | INT-2 Q2; CH-2 | Must | Done | 0.3 |
| SR-22 | When a Failed home visit is recorded, the system shall cancel the placement and apply the cancellation rules (SR-25). | System, functional | INT-2 Q1, Q2; CH-2 | Must | Done | 0.3 |
| SR-25 | When a placement is cancelled, the system shall close its approved application with reason "Placement cancelled", set the animal back to Available and move the On Hold applications for that animal back to Under Review. | System, functional | INT-2 Q1; A-6 | Must | Done | 1.0 |

| ID | Rationale | Depends on | Verification |
|---|---|---|---|
| SR-16 | The other applicants are kept as a back-up in case the placement does not go ahead. | SR-13 | T |
| SR-17 | The manager has the final word on every placement (INT-1 Placement). | SR-16, SR-21 | T |
| SR-18 | One animal must never be placed with two adopters (PROP CR-3). | SR-17 | T |
| SR-19 | Once the animal is adopted, the other applicants need a clear final answer. | SR-17 | T |
| SR-20 | The shelter wants to check the new home before the animal leaves (INT-2 Q2). | SR-16 | T |
| SR-21 | Without this check, a placement could be finalized before the visit. | SR-20 | T |
| SR-22 | A failed visit means the home is not suitable, so the placement cannot go on. | SR-20, SR-25 | T |
| SR-25 | The animal should not stay blocked, and the back-up applicants get another chance (INT-2 Q1). | SR-16, SR-17 | T |

## 5. Non-functional requirements

| ID | Statement | Class | Source | Priority | Status | Version |
|---|---|---|---|---|---|---|
| NFR-1 | Animal list and application pages shall load in 3 seconds or less, measured as the browser "Load" time, with test data of 60 animals and 30 applications. | System, non-functional (performance) | INT-1 Other; INT-2 Q4; REV-1 R-11 | Should | Done | 1.1 |
| NFR-2 | Applicant data (name, phone, email, address and the answers: home type, other pets, experience, reason) shall be returned only to staff and manager users. Requests from volunteers, applicants (other than the applicant who sent the application, identified by email, A-9) and anonymous users shall be refused. | System, non-functional (security) | INT-1 Other; REV-1 R-03; INT-3 | Must | Done | 1.7 |
| NFR-3 | Applications and their decision history shall be kept for at least 2 years and shall not be deleted by users. | System, non-functional (data retention) | INT-1 Other | Should | Done | 0.1 |
| NFR-4 | Applicant pages (animal list, application form, application status) shall be usable on a 360 px wide phone screen without horizontal scrolling. | System, non-functional (usability) | INT-1 Other; INT-2 Q4 | Should | Done | 0.3 |
| NFR-5 | Staff and manager pages shall be usable on a 1280 px wide desktop screen without horizontal scrolling. | System, non-functional (usability) | INT-2 Q4; A-8 | Could | Agreed | 1.0 |

| ID | Rationale | Depends on | Verification | How it is measured |
|---|---|---|---|---|
| NFR-1 | Slow pages make applicants give up (INT-1 Other). 3 s confirmed in INT-2. | SR-5, SR-23 | M | Run the application locally on a team laptop with the test data loaded. Open each page 10 times in Chrome with the cache disabled and read the "Load" time in DevTools (Network tab). All 10 times must be 3 s or less (PA-23). |
| NFR-2 | Applicant data is personal data and must be protected. | SR-13 | T | One test per role for each endpoint that returns application data; every request from a refused role must get 403 and no applicant data. |
| NFR-3 | The shelter must be able to answer questions about past adoptions. A maximum retention time is out of scope for now (section 8). | SR-15 | I | Check that the API has no delete endpoint for applications or history, and that rows have a creation date. |
| NFR-4 | Most applicants use their phones (INT-2 Q4). | SR-5, SR-6, SR-23 | M | Open each applicant page in a 360 px browser window; page width must not be larger than 360 px (PA-23). |
| NFR-5 | Staff mostly work on computers (INT-2 Q4). The client said "desktop" and confirmed 1280 px in INT-3 Q1 (A-8). | none | M | Open each staff page in a 1280 px browser window; page width must not be larger than 1280 px. Not measured yet: there are no staff pages in the first version. |

NFR-1, NFR-2, NFR-4 and NFR-5 are the measurable non-functional requirements. NFR-3 is checked by inspection.

## 6. Specifications

### 6.1 Form-based specifications

#### Submit an application

| Field | Value |
|---|---|
| Function | Submit an adoption application |
| Requirements | SR-6, SR-7, SR-8 |
| Description | An applicant applies for one animal. |
| Inputs | Animal ID, name, phone, email, address, home type, other pets, experience with animals, reason for choosing the animal |
| Source | Applicant, from the application form |
| Outputs | The saved application with ID and status Submitted (HTTP 201), or an error |
| Destination | Applicant; the application is stored in the database |
| Action | Check the role, find the animal, check that it is Available, check that all fields are filled in, check that this applicant (same email) has no open application for the animal, then save the application with status Submitted. |
| Requires | The animal exists. All input fields are filled in. |
| Precondition | The animal is Available. The applicant has no open application (Submitted, Under Review or On Hold) for this animal. |
| Postcondition | A new application with status Submitted exists for the animal. |
| Errors | Not an applicant: 403. Unknown animal: 404. Missing field or animal not Available: 400. Open application already exists: 409. In every error case nothing is saved. |
| Side effects | None. The animal status does not change. |

#### Finalize a placement

| Field | Value |
|---|---|
| Function | Finalize a placement |
| Requirements | SR-4, SR-17, SR-18, SR-19, SR-21 |
| Description | The manager confirms the adoption of an animal. |
| Inputs | Placement ID |
| Source | Manager |
| Outputs | The placement with status Finalized (HTTP 200), or an error |
| Destination | Manager; placement, animal and applications are updated in the database |
| Action | Check the role, find the placement, check that it is Pending, check that it has a Passed home visit, check that the animal has no other Finalized placement, then finalize the placement, set the animal to Adopted and close the On Hold applications for the animal with reason "Animal adopted". All changes are saved together. |
| Requires | The placement exists. |
| Precondition | The placement is Pending and has a Passed home visit. The animal is Pending. |
| Postcondition | The placement is Finalized, the animal is Adopted and no other application for the animal is open. |
| Errors | Not the manager: 403. Unknown placement: 404. Placement not Pending, no Passed home visit, or animal already Adopted: 409. In every error case nothing changes. |
| Side effects | The other applicants see "Closed: animal adopted" (SR-23). |

The home visit check (SR-21) was added by PA-20.

### 6.2 Decision tables

#### Finalize a placement

Y = yes, N = no, - = does not matter, X = the action happens.

| Conditions and actions | R1 | R2 | R3 | R4 | R5 |
|---|---|---|---|---|---|
| Caller is the manager | N | Y | Y | Y | Y |
| Placement is Pending | - | N | Y | Y | Y |
| Placement has a Passed home visit | - | - | N | Y | Y |
| Animal already has a Finalized placement | - | - | - | Y | N |
| Refuse with 403, nothing changes | X | | | | |
| Refuse with 409, nothing changes | | X | X | X | |
| Placement becomes Finalized | | | | | X |
| Animal becomes Adopted | | | | | X |
| On Hold applications are Closed ("Animal adopted") | | | | | X |

R4 is the "Luna rule" (SR-18): one animal can have only one Finalized placement. It is named after Luna, the
animal in our first test for this rule. It is also checked by a unique index in the database, so two requests at the same time
cannot both succeed.

#### Application status changes (SR-12)

Rows are the current status, columns are the new status. Y = allowed, empty = refused (409, status unchanged).

| From \ To | Under Review | On Hold | Approved | Rejected | Withdrawn | Closed |
|---|---|---|---|---|---|---|
| Submitted | Y | Y (A-7) | | | Y | |
| Under Review | | Y | Y | Y | Y | |
| On Hold | Y (only when a placement is cancelled, SR-25) | | | Y (INT-2 Q3) | Y | Y |
| Approved | | | | | | Y (A-6) |
| Rejected | | | | | | |
| Withdrawn | | | | | | |
| Closed | | | | | | |

Who can make the change: staff and the manager start a review, only the manager approves or rejects (SR-13), only
the applicant withdraws, and the system makes the On Hold and Closed changes.

#### Placement status changes (SR-17)

A placement is created with status Pending when an application is approved (SR-16). Rows are the current status,
columns are the new status. Y = allowed, empty = refused (409, status unchanged).

| From \ To | Finalized | Cancelled |
|---|---|---|
| Pending | Y (manager, only with a Passed home visit, SR-21) | Y (manager, or the system after a Failed home visit, SR-22) |
| Finalized | | |
| Cancelled | | |

## 7. Traceability

Some code comments name the requirement IDs (for example SR-8, SR-12, SR-16 to SR-18). This table is the full link
from each requirement to the main code and tests. Paths: `Domain` = `src/PetAdoption.Domain`,
`Api` = `src/PetAdoption.Api`, `DomainTests` = `tests/PetAdoption.Domain.Tests`, `ApiTests` = `tests/PetAdoption.Api.Tests`.

| Requirement | Card | Code | Tests |
|---|---|---|---|
| SR-1, SR-2 | PA-6 | `Domain/Animal.cs` (`Create`), `Api/Animals/AnimalEndpoints.cs` (POST /animals) | `DomainTests/AnimalTests.cs`, `ApiTests/AnimalEndpointsTests.cs` (`Staff_adds_an_animal_and_it_appears_in_the_list`, `Animal_without_a_name_is_rejected_and_not_saved`) |
| SR-3 | PA-6 | not built | none |
| SR-4 | PA-9 | `Domain/Animal.cs` (`MarkPending`, `MarkAdopted`) | `DomainTests/PlacementWorkflowTests.cs` (`Available_animal_becomes_pending_when_reserved`), `DomainTests/PlacementTests.cs` (`Pending_placement_can_be_finalized_and_the_animal_becomes_adopted`) |
| SR-5 | PA-6 | `Api/Animals/AnimalEndpoints.cs` (GET /animals) | `ApiTests/AnimalEndpointsTests.cs` (`Applicants_see_only_available_animals_and_staff_see_all`) |
| SR-6, SR-7 | PA-7 | `Domain/AdoptionApplication.cs` (`Submit`), `Api/Applications/ApplicationEndpoints.cs` (POST /applications) | `DomainTests/AdoptionApplicationTests.cs`, `ApiTests/ApplicationEndpointsTests.cs` |
| SR-8 | PA-7, PA-19 | `Api/Applications/ApplicationEndpoints.cs` (open application check), `Domain/AdoptionApplication.cs` (`OpenStatuses`, `ApplicantEmailKey`), unique index `IX_Applications_AnimalId_ApplicantEmailKey_Open` in `Api/Data/PetAdoptionDbContext.cs` | `ApiTests/ApplicationEndpointsTests.cs` (`Second_open_application_from_the_same_applicant_for_the_same_animal_is_rejected`), `ApiTests/OpenApplicationDatabaseRuleTests.cs`, `ApiTests/ApplicationConcurrencyTests.cs` (`Same_applicant_applies_for_the_same_animal_several_times_at_once_only_one_is_saved`) |
| SR-9 | PA-11 | not built | none |
| SR-10 | PA-11 | `Domain/AdoptionApplication.cs` (`Withdraw`), POST /applications/{id}/withdraw | `ApiTests/ApplicationStatusEndpointsTests.cs` (`Applicant_withdraws_their_application_before_a_decision`, `Withdrawal_after_a_decision_is_refused_and_status_is_unchanged`) |
| SR-11 | PA-11 | `Domain/AdoptionApplication.cs` (`StartReview`), POST /applications/{id}/review; recommendation not built and has no card yet | `ApiTests/ApplicationStatusEndpointsTests.cs` (`Staff_and_manager_move_a_submitted_application_to_under_review`) |
| SR-12 | PA-11, PA-33 | `Domain/AdoptionApplication.cs` (`AllowedTransitions`, `MoveTo`), concurrency check on the application status | `DomainTests/ApplicationStatusTransitionTests.cs`, `ApiTests/ApplicationConcurrencyTests.cs` (`Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved`) |
| SR-13 | PA-10 | `Api/Roles.cs`, POST /applications/{id}/approve and /reject | `ApiTests/ApplicationStatusEndpointsTests.cs` (`Only_the_manager_can_approve_an_application`, `Only_the_manager_can_reject_an_application`) |
| SR-14 | PA-10, PA-22 | `Domain/AdoptionApplication.cs` (`Reject`), `ApplicationResponse.RejectionReason`, GET /applications/{id}/status (`ApplicantStatusResponse.RejectionReason`) | `ApiTests/ApplicationStatusEndpointsTests.cs` (`Rejection_without_a_reason_is_refused_and_status_is_unchanged`), `ApiTests/ApplicantStatusEndpointTests.cs` (`Rejected_application_shows_the_reason_to_the_applicant`) |
| SR-15 | PA-12 | `Domain/StatusChange.cs`, `Domain/Actors.cs`, `AdoptionApplication.History`, GET /applications/{id}/history | `DomainTests/ApplicationHistoryTests.cs`, `ApiTests/ApplicationHistoryEndpointTests.cs` (`Staff_and_the_manager_see_the_whole_history_in_order`, `Applicants_and_volunteers_cannot_see_the_history`) |
| SR-16 | PA-9 | POST /applications/{id}/approve, `Domain/Placement.cs` (`Create`), `AdoptionApplication.PutOnHold` | `ApiTests/PlacementEndpointsTests.cs` (`Approval_creates_a_pending_placement_reserves_the_animal_and_puts_the_others_on_hold`), `ApiTests/PlacementConcurrencyTests.cs` (`Two_approvals_for_the_same_animal_at_the_same_time_only_one_succeeds`) |
| SR-17 | PA-9, PA-20 | `Domain/Placement.cs` (`MarkFinalized`, `Cancel`), `Api/Placements/PlacementEndpoints.cs` | `DomainTests/PlacementTests.cs`, `ApiTests/PlacementEndpointsTests.cs` (`Only_the_manager_can_finalize_or_cancel_a_placement`, `Cancelled_placement_cannot_be_finalized`), `ApiTests/PlacementConcurrencyTests.cs` (`Two_requests_for_the_same_placement_at_the_same_time_only_one_succeeds`) |
| SR-18 | PA-9 | `Domain/Placement.cs` (Luna rule), unique index in `Api/Data/PetAdoptionDbContext.cs` | `ApiTests/PlacementEndpointsTests.cs` (`Luna_a_second_placement_cannot_be_finalized_for_the_same_animal`), `ApiTests/PlacementConcurrencyTests.cs` |
| SR-19 | PA-9 | POST /placements/{id}/finalize, `AdoptionApplication.Close` | `ApiTests/PlacementEndpointsTests.cs` (`Manager_finalizes_a_placement_the_animal_is_adopted_and_the_others_are_closed`) |
| SR-20 | PA-20 | `Domain/Placement.cs` (`RecordVisit`), POST /placements/{id}/visit | `DomainTests/PlacementTests.cs`, `ApiTests/PlacementEndpointsTests.cs` (`Staff_and_the_manager_record_a_passed_home_visit`, `Failed_home_visit_without_a_note_is_refused_and_not_saved`, `Volunteers_and_applicants_cannot_record_a_home_visit`, `Second_home_visit_is_refused_and_the_first_result_stays`), `ApiTests/PlacementConcurrencyTests.cs` (`Two_home_visits_for_the_same_placement_at_the_same_time_only_one_is_saved`) |
| SR-21 | PA-20 | `Domain/Placement.cs` (`MarkFinalized`) | `DomainTests/PlacementTests.cs` (`Placement_without_a_passed_home_visit_cannot_be_finalized`), `ApiTests/PlacementEndpointsTests.cs` (`Placement_without_a_passed_home_visit_cannot_be_finalized`) |
| SR-22 | PA-20 | `Domain/Placement.cs` (`RecordVisit`), POST /placements/{id}/visit (`ApplyCancellation`) | `DomainTests/PlacementTests.cs` (`Failed_home_visit_with_a_note_cancels_the_placement`), `ApiTests/PlacementEndpointsTests.cs` (`Failed_home_visit_cancels_the_placement_and_the_animal_and_applications_go_back`) |
| SR-23 | PA-22 | `Domain/ApplicantStatus.cs` (`LabelFor`), GET /applications/{id}/status, `Api/wwwroot/status.html` | `DomainTests/ApplicantStatusTests.cs`, `ApiTests/ApplicantStatusEndpointTests.cs` (`Applicant_sees_the_label_of_their_own_application_without_contact_data`, `Applicant_sees_adoption_completed_when_the_placement_is_finalized`) |
| SR-24 | no card yet | not built (no recommendation yet) | none |
| SR-25 | PA-9 | POST /placements/{id}/cancel, `Animal.Release`, `AdoptionApplication.ReturnToReview` | `ApiTests/PlacementEndpointsTests.cs` (`Manager_cancels_a_placement_and_the_animal_and_applications_go_back`), `DomainTests/PlacementWorkflowTests.cs` (`Approved_application_is_closed_when_its_placement_is_cancelled`) |
| NFR-1 | PA-23 | `scripts/seed-nfr.sh` (test data) | measured: slowest Load 47 ms, [NFR measurements](../nfr-measurements.md) |
| NFR-5 | no card yet | not built (no staff pages) | none |
| NFR-4 | PA-22, PA-23 | `Api/wwwroot` (`index.html`, `apply.html`, `status.html`, `style.css`) | `ApiTests/ApplicantPagesTests.cs` (`Applicant_page_is_served_and_fits_a_phone_screen`) checks that the pages use the phone's width; measured: 360 px on all three pages, [NFR measurements](../nfr-measurements.md) |
| NFR-2 | PA-10, PA-32, PA-37 | GET /applications/{id} (staff and manager only, `ApplicationDetailsResponse`), `ApplicationResponse` (no applicant data), `Api/Roles.cs` | `ApiTests/ApplicationDetailsEndpointTests.cs` (`Staff_and_the_manager_see_the_applicants_contact_details`, `Staff_and_the_manager_see_the_applicants_answers`, `Other_roles_are_refused_and_get_no_contact_details` for Volunteer, Applicant and no role, `Unknown_application_gives_404`, `Other_application_endpoints_do_not_return_contact_details`), `ApiTests/ApplicationEndpointsTests.cs` (`Only_applicants_can_submit_applications`), `ApiTests/ApplicationStatusEndpointsTests.cs` (`Applicant_cannot_withdraw_someone_elses_application`) |
| NFR-3 | PA-12, PA-33 | no delete endpoint in the API; history stored in its own table | inspection, `ApiTests/ApplicationHistoryEndpointTests.cs` (`History_cannot_be_changed_or_deleted_through_the_api`) |

The acceptance scenarios for the main workflow and their tests are in section 10.

## 8. Assumptions and out of scope

A-1 to A-7 were first written in [initial-requirements.md](initial-requirements.md#8-assumptions) and are copied
here so this document can be read on its own.

| ID | Assumption | Status | Used by |
|---|---|---|---|
| A-1 | "Pages load in a few seconds" means 3 seconds or less. | Confirmed (INT-2 Q4) | NFR-1 |
| A-2 | "Works on mobile phones" means usable on a 360 px wide screen. | Confirmed (INT-2 Q4) | NFR-4 |
| A-3 | The allowed application status changes are the ones in the transition table in section 6.2. | Confirmed (INT-2 Q3) | SR-12 |
| A-4 | Staff add a recommendation only while an application is Under Review, not while it is On Hold. | Confirmed (INT-3 Q6) | SR-11 |
| A-5 | Applicants only see Available animals. | Confirmed (INT-3 Q5) | SR-5 |
| A-6 | When a Pending placement is cancelled, its approved application becomes Closed with reason "Placement cancelled". The applicant needs a new application to try again. | Confirmed (follow-up talk, 2026-12-14) | SR-25 |
| A-7 | When an application is approved, Submitted applications for the same animal also move to On Hold. | Confirmed (follow-up talk, 2026-12-14) | SR-16 |
| A-8 | "Staff pages should work well on desktop" (INT-2 Q4) means usable on a 1280 px wide screen. | Confirmed (INT-3 Q1) | NFR-5 |
| A-9 | Login is simulated with the `X-Role` header, and an applicant is identified by their email address (REV-1 R-03). | Team decision | SR-8, NFR-2 |
| A-10 | The application history stores who made a change as a role (Applicant, Staff or Manager), or "System" for automatic changes, not as a person's name. This is because login is simulated with the `X-Role` header (A-9). | Team decision | SR-15, UR-7 |

All client assumptions are confirmed.

Answers from the final client session to the questions of REV-1:

- R-05 (INT-3 Q3): an applicant who changes their mind after approval, before the home visit, contacts the shelter and
  the manager cancels the placement (SR-17, SR-25). The client does not want a withdraw button for this.
- R-06 (INT-3 Q4): if an animal gets sick for a short time, everything stays as it is. If it is serious, the manager
  cancels the placement and the animal becomes Not Available (SR-3, not built yet).

Out of scope for the first version: returning an adopted animal, payments, identity verification, user accounts
and real login (A-9), automatic applicant scoring, email notifications, and a maximum retention time or
anonymization of applicant data after the retention period (REV-1 R-20).

Not built in the first version, accepted by the client in INT-3: staff pages with a list of all applications (NFR-5),
updating an animal or setting it to Not Available (SR-3), editing a sent application (SR-9) and the staff
recommendation (SR-11, SR-24). Staff pages come first in the next version.

## 9. Change log

### Requirement changes

| ID | Date | Change | Source | Affected |
|---|---|---|---|---|
| CH-1 | 2026-12-10 | Animal photo changed from required to optional. | Yonca's follow-up talk with Asude (simulated client), face to face, 2026-12-10 | SR-1, PA-6 |
| CH-2 | 2026-12-12 | Home visit before a placement is finalized. Old rule: the manager can finalize any Pending placement (SR-17). New rule: the manager can finalize only after a Passed visit; a Failed visit cancels the placement. | Client interview 2 (Asude, simulated client), 2026-12-12, Q2 | UR-6, SR-17, SR-20 to SR-22, PA-9, PA-20 |
| CH-3 | 2026-12-15 | Changes accepted from the independent review: closure reason in the Closed label (R-01), placement transition table (R-02), simulated login and applicant identity (R-03), approval refused when the animal is not Available (R-07), one visit result per placement (R-08), final status of the approved application (R-09), reasons and the "System" actor in the history (R-10), NFR-1 measurement point (R-11), concurrency in the SR-18 statement (R-12). | Independent review by Cemil, Okay and Göktuğ (another team), PA-17, [review record](../reviews/2026-12-srs-review.md) | SR-15 to SR-20, SR-23, NFR-1, NFR-2, PA-9, PA-20, PA-22, PA-23 |

### Document history

| Date | Version | Change |
|---|---|---|
| 2026-12-10 | 0.1 | First draft from INT-1 and the proposal (initial-requirements.md) |
| 2026-12-10 | 0.2 | Photo optional in SR-1 (CH-1) |
| 2026-12-15 | 0.3 | INT-2 results, A-6, A-7, CH-2 (SR-20 to SR-22) |
| 2026-12-15 | 1.0 | First SRS: class, rationale, status, version and verification for each requirement; SR-23, SR-24, SR-25 and NFR-5 added from INT-2; form-based specifications, decision tables and traceability |
| 2026-12-15 | 1.1 | Independent review (PA-17): CH-3; traceability and status fixes (R-04, R-13, R-17); "Luna rule" explained (R-15); assumptions copied into section 8 (R-16); retention limit out of scope (R-20); open questions R-05 and R-06 |
| 2026-12-17 | 1.2 | Acceptance scenarios AS-1 to AS-3 for the main workflow (PA-21), section 10 |
| 2026-12-17 | 1.3 | Status and traceability updated after PA-12, PA-20, PA-22 and PA-33: SR-14, SR-15, SR-17, SR-20 to SR-23, UR-2, UR-6, UR-7 and NFR-3 Done, NFR-4 Partly done; A-10 (history actor is a role) |
| 2026-12-18 | 1.4 | NFR-2 Done after PA-32: staff and the manager see the applicant's contact details through GET /applications/{id}, other roles get 403 |
| 2026-12-22 | 1.5 | NFR-1 and NFR-4 Done after the measurements in PA-23; NFR-5 not measured because there are no staff pages |
| 2026-12-24 | 1.6 | Final client session (PA-27, INT-3): A-4, A-5 and A-8 confirmed, "Withdrawn" label confirmed, R-05 and R-06 answered, parts not built in the first version listed in section 8 |
| 2026-12-27 | 1.7 | Staff and the manager also see the applicant's answers (home type, other pets, experience, reason) through GET /applications/{id} (PA-37, asked by the client in INT-3): UR-4 and NFR-2 |

## 10. Acceptance scenarios

These scenarios check the main workflow from start to end through the API, the way the shelter uses it. Each one is
an automated test in `ApiTests/AcceptanceScenarioTests.cs` and runs in CI with the other tests. The test name starts
with the scenario ID. The concurrent cases were already tested before PA-21, so the scenarios point to those tests.

### AS-1: Luna, two applicants for the same animal

Requirements: SR-16, SR-17, SR-18, SR-19, SR-20, SR-21, SR-23, CH-2

- **Given** staff added Luna (Available), and Ayşe and Mehmet both applied for her and are Under Review
- **When** the manager approves Ayşe
- **Then** a Pending placement is created, Luna is Pending, Mehmet is On Hold and sees "In review"
- **Exception:** the manager then tries to approve Mehmet. This is refused (409) and Mehmet stays On Hold (SR-16).
- **Exception:** the manager tries to finalize before the home visit. This is refused (409) and the placement stays
  Pending (SR-21).
- **When** staff record a Passed home visit and the manager finalizes the placement
- **Then** Luna is Adopted, Ayşe sees "Adoption completed", Mehmet is Closed and sees "Closed: animal adopted"
- **Exception:** a second finalize for Luna is refused (409) (SR-18).
- **Concurrent case:** two approvals for Luna at the same time, or two finalize requests at the same time, leave only
  one placement.
- **Final state:** Luna Adopted, Ayşe's application Approved with a Finalized placement, Mehmet's application Closed
  ("Animal adopted").

### AS-2: Rejection with a reason

Requirements: SR-10, SR-13, SR-14, SR-15, SR-23

- **Given** staff added Max (Available) and Zeynep's application for him is Under Review
- **When** staff try to reject it, or the manager rejects it without a reason
- **Then** both are refused (403 and 400) and the application stays Under Review (SR-13, SR-14)
- **When** the manager rejects it with the reason "Max needs a home with a garden"
- **Then** Zeynep sees "Rejected" with that reason, and the history shows the manager and the reason (SR-15)
- **Exception:** Zeynep tries to withdraw after the rejection. This is refused (409) (SR-10).
- **Concurrent case:** a reject and a withdraw for the same application at the same time; only one is saved.
- **Final state:** Zeynep's application Rejected with the reason, Max still Available.

### AS-3: Cancelled placement after a failed home visit

Requirements: SR-16, SR-17, SR-20, SR-22, SR-25, A-6, A-7, INT-2 Q1

- **Given** staff added Pamuk (Available); Can, Elif and Deniz applied; Can and Elif are Under Review and Deniz is
  still Submitted
- **When** the manager approves Can
- **Then** Pamuk is Pending, and Elif and Deniz are On Hold (A-7)
- **Exception:** staff record a Failed visit without a note. This is refused (400) and the placement stays Pending
  (SR-20).
- **When** staff record a Failed visit with the note "No safe place for a rabbit"
- **Then** the placement is Cancelled, Pamuk is Available again, Can's application is Closed and Can sees
  "Closed: placement cancelled" (SR-22, SR-25, A-6), and Elif and Deniz are Under Review again (INT-2 Q1)
- **Exception:** the manager tries to finalize the cancelled placement. This is refused (409) (SR-17).
- **When** the manager approves Elif
- **Then** a new Pending placement is created, Pamuk is Pending and Deniz is On Hold again
- **Concurrent case:** a finalize and a cancel for the same placement at the same time, or two home visits at the
  same time; only one is saved.
- **Final state:** Pamuk Pending for Elif, Can's application Closed ("Placement cancelled"), Deniz On Hold.

### Traceability of the scenarios

Paths as in section 7.

| Scenario | Requirements | Test | Concurrent case tests |
|---|---|---|---|
| AS-1 | SR-16 to SR-21, SR-23, CH-2 | `ApiTests/AcceptanceScenarioTests.cs` (`AS1_Luna_two_applicants_one_adopts_after_a_passed_visit_and_the_other_is_closed`) | `ApiTests/PlacementConcurrencyTests.cs` (`Two_approvals_for_the_same_animal_at_the_same_time_only_one_succeeds`, `Two_finalize_requests_at_the_same_time_leave_one_finalized_placement`) |
| AS-2 | SR-10, SR-13, SR-14, SR-15, SR-23 | `ApiTests/AcceptanceScenarioTests.cs` (`AS2_Rejection_needs_a_reason_and_the_applicant_sees_it`) | `ApiTests/ApplicationConcurrencyTests.cs` (`Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved`) |
| AS-3 | SR-16, SR-17, SR-20, SR-22, SR-25, A-6, A-7 | `ApiTests/AcceptanceScenarioTests.cs` (`AS3_Failed_visit_cancels_the_placement_and_the_others_are_reviewed_again`) | `ApiTests/PlacementConcurrencyTests.cs` (`Two_requests_for_the_same_placement_at_the_same_time_only_one_succeeds`, `Two_home_visits_for_the_same_placement_at_the_same_time_only_one_is_saved`) |
