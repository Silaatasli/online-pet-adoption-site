# Initial requirements

- Card: PA-5
- Version: 0.3
- Date: 2026-12-15
- Author: Yonca
- Sources:
  - INT-1: first client interview, [docs/meetings/2026-12-09-client-interview-1.md](../meetings/2026-12-09-client-interview-1.md)
  - INT-2: second client interview, [docs/meetings/2026-12-12-client-interview-2.md](../meetings/2026-12-12-client-interview-2.md)
  - PROP: project proposal, [docs/proposal.md](../proposal.md)

The full requirements catalogue is now kept in [srs.md](srs.md) (PA-14).

The client is simulated (Asude plays the shelter manager). Items marked "to confirm" will be checked at the
next client meeting on 2026-12-12 (PA-16).

Priority uses MoSCoW: **Must** = needed for the first demo or a core rule, **Should** = needed in the first
version, **Could** = only if time allows.

## 1. Roles

| Role | Description |
|---|---|
| Manager | Approves or rejects applications, finalizes or cancels placements |
| Staff | Adds and updates animals, reviews applications, gives recommendations |
| Volunteer | Can only view animals |
| Applicant | Applies for an animal from the public site |

The vet and the applicant's family are affected but do not use the system. Staff enter the vet's health info.

## 2. User requirements

| ID | Requirement | Priority | Source |
|---|---|---|---|
| UR-1 | Staff want to keep all animal records in one place so they can see each animal's status quickly. | Must | INT-1 General, Animals |
| UR-2 | Applicants want to see the available animals and apply for one online, also from their phone. | Must | INT-1 Applications, Other |
| UR-3 | Applicants want to edit or withdraw their application and see the result. | Should | INT-1 Applications, Decisions |
| UR-4 | Staff want to review applications and give a recommendation to the manager. | Should | INT-1 People, Decisions |
| UR-5 | The manager wants to approve or reject applications with a reason, and only the manager can do this. | Must | INT-1 Decisions |
| UR-6 | The manager wants to finalize one placement per animal and handle the other applications for that animal. | Must | INT-1 Placement |
| UR-7 | The manager wants to see who made each decision, when and why. | Should | INT-1 Decisions |

## 3. System requirements

### Animals

| ID | Requirement | Priority | Source | Traces to |
|---|---|---|---|---|
| SR-1 | The system shall let staff and the manager add an animal with name, species, age, gender and health status (required), and photo, breed, size, vaccination info and description (optional). | Must | INT-1 Animals; CH-1 | UR-1 |
| SR-2 | The system shall reject saving an animal if a required field is missing. | Must | INT-1 Animals | UR-1 |
| SR-3 | The system shall let staff and the manager change an animal's status between Available and Not Available. | Should | INT-1 Animals | UR-1 |
| SR-4 | The system shall set an animal to Pending when an application for it is approved, and to Adopted when its placement is finalized. Users shall not set Pending or Adopted by hand. | Must | INT-1 Animals | UR-1, UR-6 |
| SR-5 | The system shall list Available animals to applicants and all animals to staff, the manager and volunteers. | Must | INT-1 Animals, Other | UR-1, UR-2 |

### Applications

| ID | Requirement | Priority | Source | Traces to |
|---|---|---|---|---|
| SR-6 | The system shall let an applicant submit an application for an Available animal with name, phone, email, address, home type, other pets, experience with animals and reason for choosing the animal. The new application gets status Submitted. | Must | INT-1 Applications; PROP CR-1 | UR-2 |
| SR-7 | The system shall reject an application for an animal that is not Available. | Must | INT-1 Animals; PROP CR-1 | UR-2 |
| SR-8 | The system shall reject a second application from the same applicant for the same animal while the first one is still open. Applying for different animals is allowed. | Must | INT-1 Applications | UR-2 |
| SR-9 | The system shall let an applicant edit their application only while its status is Submitted. | Should | INT-1 Applications | UR-3 |
| SR-10 | The system shall let an applicant withdraw their application before it is approved or rejected. | Should | INT-1 Applications | UR-3 |
| SR-11 | The system shall let staff move an application to Under Review and add a recommendation. | Should | INT-1 People, Decisions | UR-4 |
| SR-12 | The system shall allow only these application status changes: Submitted → Under Review, Submitted → Withdrawn, Submitted → On Hold (A-7), Under Review → Approved / Rejected / On Hold / Withdrawn, Approved → Closed (A-6), On Hold → Under Review / Withdrawn / Closed / Rejected (INT-2 Q3). Any other change shall be rejected and the status left unchanged. | Must | INT-1 Applications, Placement | UR-5, UR-6 |

Note on SR-12: the client listed the forbidden changes (Submitted → Approved, Rejected → Approved, any change
from Withdrawn or Closed). The allowed list above is our reading of the interview and needs to be confirmed.

### Decisions

| ID | Requirement | Priority | Source | Traces to |
|---|---|---|---|---|
| SR-13 | The system shall allow only the manager to approve or reject an application. A request from any other role shall be rejected and the application status left unchanged. | Must | INT-1 Decisions; PROP CR-2 | UR-5 |
| SR-14 | The system shall require a reason when an application is rejected and show that reason to the applicant. | Must | INT-1 Decisions | UR-3, UR-5 |
| SR-15 | The system shall record, for every decision and status change, who made it, when and the reason. | Should | INT-1 Decisions | UR-7 |

### Placement

| ID | Requirement | Priority | Source | Traces to |
|---|---|---|---|---|
| SR-16 | When an application is approved, the system shall create a placement with status Pending and move the other open applications for the same animal to On Hold. | Must | INT-1 Placement | UR-6 |
| SR-17 | The system shall let the manager mark a Pending placement as Finalized or Cancelled. Finalizing requires a Passed home visit (SR-21, CH-2). | Must | INT-1 Placement | UR-6 |
| SR-18 | The system shall reject finalizing a placement for an animal that already has a Finalized placement, and shall not create a new placement record. | Must | INT-1 Placement; PROP CR-3 | UR-6 |
| SR-19 | When a placement is finalized, the system shall close the other applications for that animal with reason "Animal adopted". | Should | INT-1 Placement | UR-6 |
| SR-20 | The system shall let staff and the manager record a home visit for a Pending placement with a date, a result (Passed or Failed) and a note. The note is required when the result is Failed. | Must | INT-2 Q2; CH-2 | UR-6 |
| SR-21 | The system shall reject finalizing a placement that has no Passed home visit and leave the placement Pending. | Must | INT-2 Q2; CH-2 | UR-6 |
| SR-22 | When a Failed home visit is recorded, the system shall cancel the placement and apply the cancellation rules. | Must | INT-2 Q1, Q2; CH-2 | UR-6 |

## 4. Non-functional requirements

| ID | Requirement | Priority | Source | Status |
|---|---|---|---|---|
| NFR-1 | Animal list and application pages shall load in 3 seconds or less with test data of 60 animals and 30 applications. | Should | INT-1 Other | 3 s is an assumption, to confirm |
| NFR-2 | Applicant data (name, phone, email, address) shall be returned only to staff and manager users. Requests from volunteers, applicants (other than the owner of the application) and anonymous users shall be refused. | Must | INT-1 Other | Agreed |
| NFR-3 | Applications and their decision history shall be kept for at least 2 years and shall not be deleted by users. | Should | INT-1 Other | Agreed |
| NFR-4 | Applicant pages (animal list, application form, application status) shall be usable on a 360 px wide phone screen without horizontal scrolling. | Should | INT-1 Other | 360 px is an assumption, to confirm |

## 5. Acceptance criteria for the first demo stories

The client asked for these three in the first demo (INT-1 Other).

### Story A: List animals (SR-5)

- Given 3 animals, 2 Available and 1 Adopted, when an applicant opens the animal list, then only the 2 Available animals are shown.
- Given the same animals, when a staff member opens the animal list, then all 3 animals are shown with their status.

### Story B: Submit an application (SR-6, SR-7, SR-8)

- Given animal Luna is Available, when an applicant submits a complete application for Luna, then the application is saved with status Submitted.
- Given animal Max is Not Available, when an applicant tries to apply for Max, then the request is rejected and no application is saved.
- Given an applicant already has a Submitted application for Luna, when they apply for Luna again, then the request is rejected and they still have one application for Luna.

### Story C: Manager approves or rejects with a reason (SR-13, SR-14, SR-16)

- Given an application is Under Review, when the manager approves it, then the application is Approved, the animal is Pending and a Pending placement is created.
- Given an application is Under Review, when the manager rejects it with a reason, then the application is Rejected and the applicant can see the reason.
- Given an application is Under Review, when the manager rejects it without a reason, then the request is rejected and the status stays Under Review.
- Given an application is Under Review, when a staff member or a volunteer tries to approve or reject it, then the request is rejected and the status stays Under Review.

## 6. Related work items

Several backlog cards were written from the proposal before the interview and say "requirement ID to be linked
after PA-5". This table links them. Differences from the interview are listed so the card owners can decide
whether to update their cards; this PR does not change any card.

| Card | Requirements | Differences from the interview |
|---|---|---|
| PA-6 Animal records | SR-1, SR-2, SR-3, SR-5 | Required fields are name, species, age, gender and health status (card: name and species). Photo is optional (CH-1). Card says any user lists all animals; see A-5. |
| PA-7 Submit application | SR-6, SR-7, SR-8 | Animal status is Pending, not Reserved. One open application per applicant per animal is confirmed. |
| PA-9 One finalized placement | SR-16, SR-17, SR-18 | Approval first creates a Pending placement; the manager then finalizes or cancels it. |
| PA-10 Manager-only decisions | SR-13, SR-14 | Rejection reason is required and shown to the applicant (confirmed). |
| PA-11 Status transitions | SR-9, SR-10, SR-11, SR-12 | Interview adds On Hold and Closed. Editing is allowed only while Submitted. |
| PA-12 Application history | SR-15, NFR-3 | History is kept at least 2 years. |
| PA-20 Home visit | SR-20, SR-21, SR-22 | Changes the implemented PA-9 rule (CH-2). |
| PA-14 SRS | all | PA-14 will extend this list with class, rationale, verification method and the change log. |

In code, status names can be written without spaces (UnderReview, OnHold, NotAvailable), as the cards already do.

## 7. Out of scope (first version)

- Returning an adopted animal (INT-1 Animals)
- Payments, identity verification and automatic applicant scoring (INT-1 Other)
- Email notifications (PROP)

## 8. Assumptions

- A-1: "Pages load in a few seconds" means 3 seconds or less (NFR-1). Confirmed in INT-2.
- A-2: "Works on mobile phones" means usable on a 360 px wide screen (NFR-4). Confirmed in INT-2.
- A-3: The allowed application status changes in SR-12.
- A-4: Staff can also add a recommendation while an application is On Hold. Not discussed, we only allow it in Under Review for now.
- A-5: Applicants only see Available animals (SR-5). The client did not say this directly; PA-6 currently says any user can list all animals.
- A-6: When a Pending placement is cancelled, its approved application becomes Closed with reason "Placement cancelled". The applicant needs a new application to try again (INT-2 Q1). Confirmed by the client in Yonca's follow-up talk with Asude, online, 2026-12-14.
- A-7: When an application is approved, Submitted applications for the same animal also move to On Hold, not only Under Review ones (SR-16). Confirmed by the client in Yonca's follow-up talk with Asude, online, 2026-12-14.

## 9. Open questions for PA-16 (2026-12-12)

These questions were answered in INT-2. See the interview notes for details.

1. After a placement is cancelled, does the animal go back to Available, and do the On Hold applications go back to Under Review? (from INT-1) Answer: yes to both. The cancelled application is not used again (A-6).
2. Home visit before placement: when, and who does it? (from INT-1, possible change later) Answer: added now as CH-2 (SR-20 to SR-22).
3. Are the allowed status changes in SR-12 correct? Can an On Hold application be rejected directly? Answer: yes. The manager can reject an On Hold application with a reason.
4. Is 3 seconds acceptable for page load, and is a 360 px phone screen a good target? Answer: yes to both (A-1, A-2).
5. Can an applicant see the status of their application at every step, or only the final result? Answer: at every step, with simple labels.
6. Who can see the staff recommendation: only the manager, or also the applicant? Answer: only staff and the manager.

## Requirement changes

| ID | Date | Change | Source | Affected |
|---|---|---|---|---|
| CH-1 | 2026-12-10 | Animal photo changed from required to optional. Reason: keep the first version simple and in line with the PA-6 card; the client agreed. | Yonca's follow-up talk with Asude (simulated client), face to face, 2026-12-10 | SR-1, PA-6 |
| CH-2 | 2026-12-12 | Home visit before a placement is finalized. Old rule: the manager can finalize any Pending placement (SR-17). New rule: a staff member or the manager records a home visit with a date, a result (Passed or Failed) and a note (required when Failed). The manager can finalize only after a Passed visit. A Failed visit cancels the placement, and the cancellation rules apply (INT-2 Q1). | Client interview 2 (Asude, simulated client), 2026-12-12, Q2 | SR-17, SR-18, new SR-20 to SR-22, PA-9, PA-20 |

## History

| Date | Change |
|---|---|
| 2026-12-10 | First draft from INT-1 and the proposal |
| 2026-12-10 | v0.2: photo optional in SR-1 (CH-1) |
| 2026-12-15 | v0.3: INT-2 results, A-6, A-7, CH-2 (SR-20 to SR-22) |
