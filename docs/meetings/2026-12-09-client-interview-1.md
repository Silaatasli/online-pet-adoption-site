# Client interview 1

- Date: 2026-12-09
- Participants: Yonca, Asude
- Client: Asude (simulated client, plays the shelter manager)
- Notes by: Yonca
- Technique: interview (face to face)
- Card: PA-4

## Questions and answers

### General
- How do you handle adoptions now? What is the main problem?
  - Paper forms, phone calls and an Excel file. Applications get lost and it's hard to see which animal has which applications.
- How many animals / applications per week, roughly?
  - About 40-60 animals and 20-30 applications per week.
- What would make the system useful for you?
  - Animals, applications and decisions in one place, so staff can see every status quickly.

### People
- Who works on adoptions? Who does what?
  - Manager: approves or rejects applications, finalizes placements.
  - Staff: add and update animals, review applications, give recommendations.
  - Volunteers: help with animal care, can only view animals.
  - Vet: gives health info, staff enter it into the system.
- Who is affected but doesn't use the system?
  - The vet, volunteers who don't log in, and applicants' families.
- If staff and manager disagree, who decides?
  - The manager.
- How often can you give feedback?
  - Once a week, short online meeting.

### Animals
- What info do you keep for each animal? What is required?
  - Name, species, breed, age, gender, size, health status, vaccination info, photo, short description.
  - Required: name, species, age, gender, health status, one photo.
- Animal statuses? Who changes them?
  - Available: can get applications.
  - Pending: an application was approved, placement is waiting.
  - Adopted: placement is finalized.
  - Not Available: sick or under treatment.
  - Staff and manager change Available / Not Available. Pending and Adopted change automatically with the placement.
- Can an adopted animal come back?
  - Rarely. Not needed in the first version.

### Applications
- What does the applicant fill in?
  - Name, phone, email, address, home type (house/apartment), other pets, experience with animals, why they want this animal.
- Can someone apply for more than one animal, or twice for the same one?
  - Different animals: yes. Same animal twice while the first application is still open: no.
- Can they withdraw or edit an application?
  - Withdraw: before the final decision. Edit: only while status is Submitted.
- Application statuses? Which changes are not allowed?
  - Statuses: Submitted, Under Review, On Hold, Approved, Rejected, Withdrawn, Closed.
  - Not allowed:
    - Submitted -> Approved directly (every application must be reviewed first)
    - Rejected -> Approved
    - Any change from Withdrawn or Closed

### Decisions
- Who can approve or reject? Only managers?
  - Only the manager. Staff can review and recommend. If staff or a volunteer tries to approve/reject, the system must block it.
- Is a reason needed when rejecting? (PA-10)
  - Yes, always. The applicant can see it on the site.
- Should we keep who decided and when?
  - Yes. Every decision saves who, when and the reason.

### Placement
- Many applications for the same animal: how do you choose?
  - Best fit for the animal (home, experience, other pets). If two are equal, the earlier application wins.
- What happens to the other applications after one is approved?
  - They go On Hold. If the placement is cancelled they can be reviewed again. When the placement is finalized they are closed automatically with reason "Animal adopted".
- When is a placement final? Can it be cancelled?
  - Placement statuses: Pending -> Finalized, or Pending -> Cancelled.
  - Final when the animal is handed over and the manager marks it Finalized. Before that the manager can cancel it.
  - An animal can have only one Finalized placement; the system must block a second one.
- Any check before placement? Will the process change soon?
  - No extra check right now. They are thinking about adding a home visit before placement later.

### Other
- Expected speed, working hours, devices?
  - Pages should load in a few seconds. Staff work 9:00-18:00 on computers. Applicants apply 24/7, mostly from phones.
- How long to keep application history? Who can see applicant data?
  - At least 2 years. Only staff and the manager see applicant data.
- OK to leave out payments, ID verification, automatic applicant scoring?
  - Yes, all decisions are made by people.
- Most important thing for the first demo?
  - Listing animals, an applicant sending an application, and the manager approving or rejecting it with a reason.

### Summary check
- We summarized: staff add animals, applicants apply, staff review, the manager approves or rejects with a reason, the placement is finalized. One animal can have only one finalized placement.
- Asude confirmed this is correct.

## Stakeholders

| Role | Uses the system? | Goal | Can decide |
|---|---|---|---|
| Manager | Yes | Fair, traceable decisions | Approve/reject, finalize or cancel placement, final say |
| Staff | Yes | Keep animal info up to date, review applications | Recommend, change Available / Not Available |
| Applicant | Yes | Adopt an animal, see the result | Withdraw or edit own application |
| Volunteer | View only | See animal info for care | - |
| Vet | No (staff enter info) | Correct health info | - |
| Applicant's family | No | Affected by the adoption | - |

## Decisions

- Only the manager can approve or reject. A rejection reason is always required (answers PA-10).
- Returning an adopted animal is not in the first version.
- Payments, ID verification and automatic scoring are out of scope.
- First demo: list animals, send an application, manager approves/rejects with reason.
- Feedback: weekly short online meeting.

## Assumptions

- "Pages load in a few seconds": we assume 3 seconds or less for the NFR. To confirm.

## Open questions

- After a placement is cancelled, does the animal go back to Available, and do On Hold applications go back to Under Review?
- Home visit before placement: when, and who does it? (possible change later)

## Candidate requirements (for PA-5)

- The system shall let staff add and update animals with the required fields (name, species, age, gender, health status, photo).
- The system shall let an applicant apply for an Available animal.
- The system shall not allow a second open application from the same applicant for the same animal.
- The system shall let an applicant edit an application only while it is Submitted, and withdraw it before the final decision.
- Only the manager shall approve or reject an application; other roles are blocked.
- A rejection shall require a reason, visible to the applicant.
- Each decision shall record who, when and the reason.
- An application shall not go from Submitted to Approved directly, or from Rejected to Approved, and Withdrawn/Closed applications shall not change.
- When an application is approved, other open applications for the same animal shall go On Hold.
- An animal shall have at most one Finalized placement.
- When a placement is finalized, other applications for the animal shall be Closed with reason "Animal adopted".
- Applicant data shall be visible only to staff and the manager.
- Application history shall be kept at least 2 years.
- The applicant pages shall work on mobile phones.

## Next meeting

- Date: 2026-12-12, 14:00, online (PA-16)
