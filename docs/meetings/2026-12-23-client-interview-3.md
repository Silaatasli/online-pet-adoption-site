# Client interview 3: final demo and acceptance

- Date: 2026-12-23, 14:00 to 14:50
- Participants: Yonca, Asude
- Client: Asude (simulated client, plays the shelter manager)
- Notes by: Yonca
- Technique: demo and interview (face to face)
- Card: PA-27
- Version shown: commit `d44f0ed`, run with Docker (same application code as `main` on that day)

## What was shown

The applicant steps were shown on the web pages. The staff and manager steps were shown with commands in the terminal,
because there are no staff pages. Login is simulated.

| # | Step | Client's comment |
|---|---|---|
| 1 | Staff add an animal (Mia) and it appears in the list | Fine. She asked if a photo can be added later. Not in the first version, see Follow-up. |
| 2 | Asude applies for Mia on the site | The form was easy to fill in (on a computer). The "Why this animal?" box could be a bit bigger. |
| 3 | Staff see the contact details and start the review; a volunteer is refused | Good, this was important for her: "Volunteers shouldn't see phone numbers, that's right." |
| 4 | The manager rejects an application with a reason; staff cannot reject, and a rejection without a reason is refused | Happy with it. She liked that it does not go through without a reason. |
| 5 | The manager approves Asude's application; Mia leaves the list and the second applicant (Mehmet) waits | OK. She asked if Mehmet is told that he is waiting. He sees "In review", and she was fine with that. |
| 6 | The placement cannot be finalized without a home visit; after a Passed visit it is finalized and Mia is Adopted | "This is exactly what we wanted." |
| 7 | History of an application: who, when and why | Useful. It would have saved them a lot of trouble last year. |
| 8 | A Failed visit cancels the placement and the animal (Ada) is Available again | Fine. She asked if the cancelled application comes back. It does not, the applicant applies again. She agreed. |

## Acceptance decisions

| Story | Decision | Comment |
|---|---|---|
| First demo: list animals | Accepted | |
| First demo: an applicant sends an application | Accepted | A bigger text box for the reason would be nice, not urgent. |
| First demo: the manager approves or rejects with a reason | Accepted | |
| Home visit and finalizing the placement (CH-2) | Accepted | |
| The applicant follows the status | Accepted with changes | The rejection reason should be easier to see on the status page. |

## Known gaps told to the client

We asked for each one if the first version is acceptable without it.

| Gap | Client's answer |
|---|---|
| No web pages for staff and the manager | OK for the first version, but she wants them next. Staff will not use terminal commands. |
| Staff cannot see a list of all applications | OK for now. It is the first thing they would need in real use. |
| Staff cannot see the applicant's home type, other pets, experience and reason (the form asks for them and they are saved) | Not really OK. Staff need this before they decide. She accepts the first version only if this comes right after it. |
| Staff cannot update an animal or set it to Not Available (SR-3) | OK for now. They can tell us and we fix it in the data. |
| Applicants cannot edit an application they sent (SR-9) | OK. They can withdraw and apply again. |
| Staff cannot write a recommendation (SR-11, SR-24) | OK. They talk to her in person anyway. |

## Questions and answers

### 1. Desktop screen (A-8)
- Is a 1280 px wide screen, a normal laptop, the right target for staff pages?
  - Yes. The office computers are normal laptops. One has a bigger monitor, but most don't.

### 2. Label for a withdrawn application
- The applicant sees "Withdrawn". Is this fine?
  - Yes. They withdrew it themselves, so they know what it means.

### 3. Withdrawal after approval (R-05)
- Can an applicant change their mind after approval, before the home visit? Today the manager cancels the placement.
  - They can, but they should call or message the shelter. The manager cancelling it is fine. She does not want a
    button for this.

### 4. Animal gets sick (R-06)
- What should happen if an animal gets sick while it is Pending or has open applications?
  - If it is something short, they wait and keep everything as it is.
  - If it is serious, the manager cancels the placement and the animal becomes Not Available.
  - This does not happen often.

### 5. What applicants see in the list (A-5)
- Applicants only see Available animals. Is this right?
  - Yes.

### 6. Staff recommendation (A-4)
- Should staff write a recommendation only while the application is Under Review?
  - Yes. Once the manager decides, it should not change.

## Decisions

- The three first-demo stories, and the home visit with finalizing, are accepted. The status page is accepted with one
  change.
- Condition for the first version: staff must be able to see the full application (home type, other pets, experience,
  reason) right after it.
- A-4, A-5 and A-8 are confirmed, and the "Withdrawn" label stays.
- R-05: no withdraw button after approval. The applicant contacts the shelter and the manager cancels the placement.
- R-06: for a serious illness the manager cancels the placement and the animal becomes Not Available.
- Next after the first version: staff pages with the full application details.
- We read the decisions back and Asude confirmed them.

## Follow-up

| Feedback | Card or out of scope |
|---|---|
| Staff and the manager see the full application | PA-37, before the v1.0 release |
| The rejection reason is easier to see on the status page, and a bigger "Why this animal?" box | PA-38 |
| Staff pages, with a list of all applications | Out of scope for the first version, first item for the next one |
| Update an animal, set it to Not Available, add a photo later (SR-3, R-06) | Out of scope for the first version. Until then we change it in the data. |
| Edit a sent application (SR-9) | Out of scope for the first version |
| Staff recommendation (SR-11, SR-24) | Out of scope for the first version |
