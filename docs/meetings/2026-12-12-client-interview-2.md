# Client interview 2

- Date: 2026-12-12
- Participants: Yonca, Asude
- Client: Asude (simulated client, plays the shelter manager)
- Notes by: Yonca
- Technique: interview (online)
- Card: PA-16

The questions come from section 9 of `docs/requirements/initial-requirements.md`.

## Questions and answers

### 1. Cancelled placement
- If a placement is cancelled, does the animal go back to Available? Do the On Hold applications go back to Under Review?
  - Yes to both. The animal goes back to Available and the On Hold applications go back to Under Review.
  - The cancelled application cannot be used again. If that applicant still wants the animal, they need to send a new application.

### 2. Home visit
- Is there a home visit before placement? If so, when, and who does it?
  - Yes, and they want to add it now.
  - The visit happens after the manager approves the application and before the placement is finalized.
  - A staff member does the visit and records the date, the result (Passed or Failed) and a short note. The note is required when the result is Failed.
  - The placement can be finalized only after a Passed visit. If the visit fails, the placement is cancelled.

### 3. Status changes (SR-12)
- Are the allowed status changes in SR-12 correct? Can an On Hold application be rejected directly?
  - Yes, the list in SR-12 is correct.
  - Yes, the manager can reject an On Hold application directly, for example when the applicant no longer fits. A reason is still required.
  - When a placement is finalized, the On Hold applications are Closed automatically, not Rejected.

### 4. Speed and screen size
- Is a 3-second page load acceptable? Is a 360 px phone screen a good target?
  - Yes, 3 seconds is fine.
  - Yes, 360 px is a good target, because most applicants use their phones.
  - Staff mostly use computers, so the staff pages should work well on desktop.

### 5. What the applicant sees
- Should applicants see their application status at every step, or only the final result?
  - At every step. It reduces phone calls to the shelter.
  - They should see simple labels:

| Status | Label shown to the applicant |
|---|---|
| Submitted | Received |
| Under Review, On Hold | In review |
| Approved | Approved – home visit next |
| Rejected | Rejected + the reason |
| Closed | Closed – animal adopted |
| Finalized | Adoption completed |

### 6. Staff recommendation
- Who can see the staff recommendation: only the manager, or the applicant too?
  - Only staff and the manager. The applicant cannot see it.
  - The applicant only sees the final decision and, if rejected, the reason.

## Decisions

- Cancelled placement: the animal goes back to Available and On Hold applications go back to Under Review. The cancelled application is not reused (Q1).
- A home visit is added before a placement can be finalized (Q2). This is a requirement change, recorded as CH-2.
- SR-12 is confirmed, plus On Hold → Rejected by the manager with a reason (Q3).
- NFR-1 (3 s) and NFR-4 (360 px) are confirmed. Staff pages target desktop (Q4).
- Applicants see their status at every step with the labels above (Q5).
- The staff recommendation is visible only to staff and the manager (Q6).

## Impact on requirements and cards

- CH-2 (home visit): changes the placement flow. A Pending placement needs a Passed visit before the manager can finalize it (SR-17, SR-18). A Failed visit cancels the placement, and then the Q1 rules apply. New system requirements are needed for recording a visit (date, Passed/Failed, note required on Failed). Affects PA-9.
- SR-12 / assumption A-3: confirmed. Add On Hold → Rejected (manager only, reason required, so also SR-13 and SR-14). Unblocks PA-11 (PR #11), which left On Hold and Closed out until this meeting.
- SR-4 and SR-17: when a placement is cancelled, the animal goes back to Available and On Hold applications go back to Under Review.
- SR-19: confirmed. Other applications are Closed, not Rejected.
- NFR-1 and NFR-4: the "to confirm" status can be changed to Agreed.
- Applicant status labels: new requirement for the application status page (UR-3).
- Staff recommendation visibility: new requirement or add to SR-11 / NFR-2.

## Open questions

- After a cancelled placement, which status does the approved application get? The client only said it cannot be used again.
- Which label does the applicant see for a Withdrawn application? It was not in the list.

## Next steps

- Update `docs/requirements/initial-requirements.md` (CH-2, SR-12, NFR-1, NFR-4, close the section 9 questions).
- Tell Beyza that Q1 and Q3 are answered for PR #11.
