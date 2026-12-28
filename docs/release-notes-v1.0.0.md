# Release notes: v1.0.0

- Card: PA-30
- Release: [v1.0.0 on GitHub](https://github.com/Silaatasli/online-pet-adoption-site/releases/tag/v1.0.0), with the
  commit, its CI run and the container image
- Requirements: [SRS](requirements/srs.md) (status of every requirement), all evidence in the
  [evidence index](evidence-index.md)

The first version of the Online Pet Adoption Site. Applicants use web pages to see the animals, apply and follow
their application. Staff and the manager use the API: they review applications, decide, record the home visit and
finalize the placement. The client accepted this version in the final session (PA-27), with two changes that are
included (PA-37, PA-38).

## Run it

```
API_IMAGE=ghcr.io/silaatasli/online-pet-adoption-site:<image tag of the release> docker compose up -d --no-build
```

The image tag and the CI run are on the GitHub release page. The README has the full setup and the test data steps.

## Implemented requirements

**Animals**
- Add an animal with required and optional data; required fields are checked (SR-1, SR-2).
- Applicants see only Available animals; staff, the manager and volunteers see all (SR-5).
- The animal becomes Pending when an application is approved and Adopted when its placement is finalized; users
  cannot set these statuses by hand (SR-4).

**Applications**
- Apply for an Available animal from a phone or a computer (SR-6, SR-7, UR-2).
- One open application per applicant per animal, also when two requests arrive at the same time (SR-8).
- Withdraw before a decision (SR-10).
- Only the allowed status changes are possible (SR-12).
- The applicant follows the status with simple labels; a rejection shows its reason clearly (SR-23, SR-14, PA-38).
- Staff and the manager see the full application, with the contact details and the applicant's answers; other
  roles are refused (NFR-2, PA-37).

**Decisions**
- Staff start the review (SR-11, first part).
- Only the manager approves or rejects; a rejection needs a reason (SR-13, SR-14).
- Every decision and status change is recorded: who, when and why (SR-15, UR-7).
- Approving reserves the animal, creates a Pending placement and puts the other open applications On Hold (SR-16).

**Placement**
- A home visit is recorded once per placement, with a date, a result and a note (SR-20).
- A placement is finalized only after a Passed home visit (SR-17, SR-21).
- A Failed visit, or a cancellation by the manager, cancels the placement: the animal is Available again and the
  other applications go back to review (SR-22, SR-25).
- One animal can never have two finalized placements (Luna rule, SR-18); finalizing closes the other applications
  (SR-19).

**Non-functional**
- Pages load in 3 seconds or less with test data; slowest measured load 47 ms (NFR-1).
- Applicant data is returned only to staff and the manager (NFR-2).
- Applications and their history cannot be deleted (NFR-3).
- Applicant pages fit a 360 px phone screen (NFR-4).

## Known limitations

In the final session ([client interview 3](meetings/2026-12-23-client-interview-3.md)) the client accepted the first
version without these:

- **No staff or manager pages.** Staff and the manager use the API. Staff pages, with a list of all applications,
  are the first item for the next version. NFR-5 (1280 px desktop) is not measured for this reason.
- **Not built:** changing an animal's availability or adding a photo later (SR-3), editing a sent application (SR-9),
  and the staff recommendation (SR-11 second part, SR-24).

Other limitations:

- **Simulated login.** The role is sent in the `X-Role` header and an applicant is identified by email (A-9). There
  are no user accounts.
- **Out of scope** ([SRS section 8](requirements/srs.md#8-assumptions-and-out-of-scope), agreed in
  [client interview 1](meetings/2026-12-09-client-interview-1.md)): returning an adopted animal, payments, email
  notifications, and a maximum retention time for applicant data.
- **Open defect D-9:** the CI image job can fail when Docker Hub limits requests. Waiting and running the job again
  fixes it (lesson L-6 in the [defect log](defect-log.md)).
