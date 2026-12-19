# Defect log

This file records the defects we found in the product, the pipeline and the process, how we found them, why they
happened, how we fixed them and the evidence that they stay fixed. Card: PA-28.

Repository: https://github.com/Silaatasli/online-pet-adoption-site

## How to read this log

- **ID:** `D-<n>`, in the order the defects were numbered. D-6 and D-7 are also used in `docs/tdd-log.md`. A new
  defect gets the next free number.
- **Severity:**
  - **Critical:** breaks a core rule in normal use and there is no workaround.
  - **Major:** breaks a business rule, lets the wrong data in or blocks team work or evidence, but only in some
    conditions (requests at the same moment, an invalid request, one platform).
  - **Minor:** no wrong data and no rule broken; untidy behaviour, a missing limit or a short delay.
- **Type:** Validation, Authorization, State transition, Concurrency, Build and deployment, CI infrastructure,
  Process.
- **Found by:** Peer review, Manual test, CI, Setup attempt, Team (noticed during work).

## Summary

| ID | Date found | Card / PR | Title | Type | Found by | Severity | Status |
|----|-----------|-----------|-------|------|----------|----------|--------|
| D-1 | 2026-12-14 | PA-9, #14 | Two finalize requests for the same placement both succeeded | Concurrency | Manual test (PostgreSQL) | Major | Fixed |
| D-2 | 2026-12-10 | PA-6, #7 | Missing age saved as 0; unknown role saw all animals; long name gave a 500 error | Validation, Authorization | Peer review | Major | Fixed |
| D-3 | 2026-12-12 | PA-11, #11 | Staff could start a review of an On Hold application | State transition | Peer review | Major | Fixed |
| D-4 | 2026-12-14 | PA-10, #13 | The rejection reason had no length limit | Validation | Peer review | Minor | Fixed |
| D-5 | 2026-12-14 | PA-9, #14 | Two approvals for the same animal at the same moment both succeeded | Concurrency | Peer review | Major | Fixed |
| D-6 | 2026-12-16 | PA-20, #18 | Two home visit results for the same placement were both saved | Concurrency | Peer review | Major | Fixed |
| D-7 | 2026-12-16 | PA-12 #20, fixed in PA-33 #22 | A reject and a withdraw at the same moment were both saved | Concurrency | Peer review | Major | Fixed |
| D-8 | 2026-12-17 | PA-35, #26 | The API image was published only for amd64 | Build and deployment | Setup attempt | Major | Fixed; last check in PA-26 |
| D-9 | 2026-12-14 | CI (#14, #20, main) | The docker-image job failed because Docker Hub refused or limited requests | CI infrastructure | CI | Minor | Open (outside service); action agreed |
| D-10 | 2026-12-16 | PA-12, #20 | CI did not run on a pull request with conflicts, so a Red commit has no CI run | Process | Team | Major | Fixed by a policy change |
| D-11 | 2026-12-16 | PA-22 and PA-12 | TDD cycle numbers 22 to 24 were used twice | Process | Team | Minor | Fixed by a policy change |
| D-12 | 2026-12-19 | PA-25, #31 | A rollback across a migration looked healthy but broke the one open application rule | Build and deployment | Manual test (rollback rehearsal) | Major | Fixed |

## Defects

### D-1: Two finalize requests for the same placement both succeeded

- **Date found:** 2026-12-14 · **Card / PR:** PA-9, PR #14 · **Found by:** manual test on PostgreSQL (docker compose,
  parallel requests), recorded in the PR #14 description
- **Symptom:** two `finalize` requests for the same Pending placement at the same moment both returned `200`. Only one
  may succeed.
- **Root cause:** each request read the placement as Pending and saved its change. Nothing in the database checked
  that the status had not changed in between, so the last save won.
- **Fix:** `Placement.Status` became a concurrency token. The second request finds the status already changed and
  gets `409`.
- **Regression evidence:** failing test first
  [`21472a5`](https://github.com/Silaatasli/online-pet-adoption-site/commit/21472a5), fix
  [`2b5859f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/2b5859f). Test
  `Two_requests_for_the_same_placement_at_the_same_time_only_one_succeeds` in
  `tests/PetAdoption.Api.Tests/PlacementConcurrencyTests.cs`. The first check on PostgreSQL after the fix
  (2026-12-14) was not recorded. Re-checked on PostgreSQL 17 on 2026-12-18 (main `89b85f4`, 3 runs of finalize,
  finalize, cancel at the same moment): each run one `200` and two `409`, the placement Finalized and the animal
  Adopted ([output in the review of PR #29](https://github.com/Silaatasli/online-pet-adoption-site/pull/29#pullrequestreview-6416869256)).
- **Type:** Concurrency · **Severity:** Major

### D-2: Missing age saved as 0; unknown role saw all animals; long name gave a 500 error

- **Date found:** 2026-12-10 · **Card / PR:** PA-6, PR #7 · **Found by:** peer review (Yonca, "changes requested")
- **Symptom:** three problems in the animal endpoints:
  1. A request without an age saved the animal with age 0, although SR-2 says missing required fields are rejected.
  2. A request with an unknown role such as `X-Role: Admin` saw all animals, like staff.
  3. A name longer than 100 characters gave a `500` error on PostgreSQL.
- **Root cause:**
  1. `Age` was a non-nullable `int` in `CreateAnimalRequest`, so a missing value became 0.
  2. The role header was used as it came. Only the exact value `Applicant` was treated as an applicant, so any other
     value got the wider view.
  3. The domain had no length check. Only the database column had a limit, so the error came from the database.
- **Fix:** `Age` is `int?` and a missing age gives `400`. An unknown role is treated as an applicant (least access).
  Length limits are checked in the domain and the API gives `400`.
- **Regression evidence:** failing tests first
  [`4d09e9a`](https://github.com/Silaatasli/online-pet-adoption-site/commit/4d09e9a), fix
  [`40910a8`](https://github.com/Silaatasli/online-pet-adoption-site/commit/40910a8). Tests
  `Animal_without_an_age_is_rejected_and_not_saved`, `Unknown_role_is_treated_as_an_applicant`,
  `Too_long_name_gives_bad_request` (`tests/PetAdoption.Api.Tests/AnimalEndpointsTests.cs`) and
  `Animal_name_longer_than_100_characters_is_rejected` (`tests/PetAdoption.Domain.Tests/AnimalTests.cs`).
- **Type:** Validation (1, 3), Authorization (2) · **Severity:** Major (2 shows animals that an applicant must not
  see; 1 saves wrong data)

### D-3: Staff could start a review of an On Hold application

- **Date found:** 2026-12-12 · **Card / PR:** PA-11, PR #11 · **Found by:** peer review (Yonca)
- **Symptom:** `/review` moved an On Hold application back to Under Review. The client said this happens only when a
  placement is cancelled (client interview 2, Q1).
- **Root cause:** `StartReview` used the general status table, and the table allows On Hold → Under Review because a
  cancelled placement needs it. The table row alone was not enough for the staff action.
- **Fix:** `StartReview` accepts only a Submitted application; any other status gives `409`.
- **Regression evidence:** TDD cycle 10 (`docs/tdd-log.md`): Red
  [`1752c4f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/1752c4f), Green
  [`50c8959`](https://github.com/Silaatasli/online-pet-adoption-site/commit/50c8959). Tests
  `Staff_cannot_start_a_review_of_an_on_hold_application`, `Staff_can_start_a_review_of_a_submitted_application` and
  `Review_of_an_on_hold_application_is_refused_and_status_is_unchanged`.
- **Type:** State transition · **Severity:** Major

### D-4: The rejection reason had no length limit

- **Date found:** 2026-12-14 · **Card / PR:** PA-10, PR #13 · **Found by:** peer review (Sıla)
- **Symptom:** a rejection reason of any length was accepted, and the database column had no limit.
- **Root cause:** the other text fields had a limit; the new field was added without one.
- **Fix:** the reason is at most 500 characters; a longer one gives `400`.
- **Regression evidence:** TDD cycle 12: Red
  [`97f447a`](https://github.com/Silaatasli/online-pet-adoption-site/commit/97f447a), Green
  [`20bd2e2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/20bd2e2), Refactor
  [`856a5bd`](https://github.com/Silaatasli/online-pet-adoption-site/commit/856a5bd). Test
  `Rejection_with_a_reason_longer_than_500_characters_is_refused`.
- **Type:** Validation · **Severity:** Minor

### D-5: Two approvals for the same animal at the same moment both succeeded

- **Date found:** 2026-12-14 · **Card / PR:** PA-9, PR #14 · **Found by:** peer review (Beyza)
- **Symptom:** two approvals for different applications for the same animal at the same moment both went through, so
  two Pending placements were created. If one was then cancelled, the animal went back to Available while the other
  placement was still Pending.
- **Root cause:** approve checks that the animal is Available and then reserves it, but `Animal.Status` was not a
  concurrency token, so both requests passed the check and both saved.
- **Fix:** `Animal.Status` is a concurrency token. The second approval gets `409`.
- **Regression evidence:** failing test first
  [`72d7706`](https://github.com/Silaatasli/online-pet-adoption-site/commit/72d7706), fix
  [`be8cce1`](https://github.com/Silaatasli/online-pet-adoption-site/commit/be8cce1). Test
  `Two_approvals_for_the_same_animal_at_the_same_time_only_one_succeeds`. Checked again on PostgreSQL: `200` and
  `409`, one placement.
- **Type:** Concurrency · **Severity:** Major

### D-6: Two home visit results for the same placement were both saved

- **Date found:** 2026-12-16 · **Card / PR:** PA-20, PR #18 · **Found by:** peer review (Beyza)
- **Symptom:** two home visit requests for the same placement at the same moment were both saved, and the second
  replaced the first (for example Passed, then Failed). This broke the rule "one visit result, and it cannot be
  changed" (SR-20, SRS review finding R-08).
- **Root cause:** only `Placement.Status` was a concurrency token, and a Passed visit does not change the status, so
  the check did not see the second request.
- **Fix:** `VisitResult` is a concurrency token too (migration `MakeVisitResultConcurrencyToken`, no table change).
- **Regression evidence:** failing test first
  [`525a023`](https://github.com/Silaatasli/online-pet-adoption-site/commit/525a023) (5 visits at the same moment),
  fix [`eb72ea5`](https://github.com/Silaatasli/online-pet-adoption-site/commit/eb72ea5). Test
  `Two_home_visits_for_the_same_placement_at_the_same_time_only_one_is_saved`. The first check on PostgreSQL
  (2026-12-16) was not recorded. Re-checked on PostgreSQL 17 on 2026-12-18 (main `89b85f4`, 3 runs of five visit
  results at the same moment): each run one `200` and four `409`, one result saved
  ([output in the review of PR #29](https://github.com/Silaatasli/online-pet-adoption-site/pull/29#pullrequestreview-6416869256)).
- **Type:** Concurrency · **Severity:** Major

### D-7: A reject and a withdraw at the same moment were both saved

- **Date found:** 2026-12-16 · **Card / PR:** found in PA-12 (PR #20), fixed in PA-33 (PR #22) · **Found by:** peer
  review (Sıla)
- **Symptom:** a reject and a withdraw for the same application at the same moment were both saved, and the history
  showed two conflicting lines (SR-12, SR-15, NFR-3).
- **Root cause:** `AdoptionApplication` had no concurrency token. The problem was there before PA-12; the history made
  it visible.
- **Fix:** the application status is a concurrency token. The later requests get `409` and add no history line.
- **Regression evidence:** TDD cycle 28: Red
  [`e5bcbb2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/e5bcbb2) (CI run
  [49910760196](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49910760196): 4 of 5 parallel
  requests saved), Green [`592aa59`](https://github.com/Silaatasli/online-pet-adoption-site/commit/592aa59) (CI run
  [49911251997](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49911251997)). Tests
  `Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved` and, added in PA-19,
  `Approve_and_reject_for_the_same_application_at_the_same_time_only_one_is_saved`. Checked again on PostgreSQL:
  3 runs, each one `200` and four `409`, one decision line in the history.
- **Type:** Concurrency · **Severity:** Major

### D-8: The API image was published only for amd64

- **Date found:** 2026-12-17 · **Card / PR:** PA-35, PR #26 (blocks PA-26) · **Found by:** setup attempt (Yonca,
  before starting the independent setup attempt PA-26)
- **Symptom:** `docker pull` of the published image failed on an Apple silicon Mac: "no matching manifest for
  linux/arm64".
- **Root cause:** CI built and published the image only for the platform of the build machine (linux/amd64).
- **Fix:** CI builds and publishes linux/amd64 and linux/arm64. The Dockerfile runs the .NET build on the build
  machine's platform and cross-compiles for the target, so the compiler does not run under emulation.
- **Regression evidence:** main CI run
  [50305225929](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50305225929) after the merge is
  green and publishes both platforms. Last check: Yonca's `docker pull` on the Mac in PA-26.
- **Type:** Build and deployment · **Severity:** Major (it blocked the setup attempt on one platform)

### D-9: The docker-image job failed because Docker Hub refused or limited requests

- **Date found:** 2026-12-14 · **Card / PR:** CI, seen on PR #14, PR #20 and main · **Found by:** CI
- **Symptom:** the `docker-image` job failed while setting up the image builder, although `build-and-test` passed and
  the code was fine:
  - PR #14, run [49378474699](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49378474699)
    attempt 1: downloading from Docker's servers failed (network error). Attempt 2 passed.
  - main at `9ecd297`, run
    [49894883693](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49894883693): "authentication
    required".
  - PR #20, run [49895121962](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49895121962),
    attempts 1 to 6: "authentication required" (attempts 1 and 6) and "429 Too Many Requests" (attempts 2 to 5).
- **Root cause:** the build step downloads the builder image `moby/buildkit` from Docker Hub without logging in.
  Docker Hub limits requests without a login, and the CI machines share addresses with many other users, so the limit
  was reached. The error came from the outside service, not from our code.
- **Fix:** none needed in the code. It passed by itself: the next main run
  ([49904437316](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49904437316), merge of PR #20)
  was green with no change to `ci.yml`. The `docker-image` job is not a required check, so it did not block merges.
  Decision in improvement meeting 1: if it happens again, Sıla adds a Docker Hub login to CI (with a token secret),
  which raises the limit.
- **Lesson:** do not keep rerunning a failing job that depends on an outside service: PR #20 was rerun five times and
  it only added requests. Check the error first.
- **Type:** CI infrastructure · **Severity:** Minor

### D-10: CI did not run on a pull request with conflicts, so a Red commit has no CI run

- **Date found:** 2026-12-16 · **Card / PR:** PA-12, PR #20 · **Found by:** team (Beyza, while recording TDD cycle 27)
- **Symptom:** the Red commit of TDD cycle 27
  ([`ac06ea3`](https://github.com/Silaatasli/online-pet-adoption-site/commit/ac06ea3)) and the commits around it have
  no CI run. The cycle has only a local test output (`docs/tdd-log.md`, cycle 27).
- **Root cause:** PR #19 (PA-22) was merged first and changed the same files (`docs/tdd-log.md`,
  `ApplicationEndpoints.cs`). PR #20 then had conflicts, and GitHub does not run the `pull_request` workflow while a
  pull request has conflicts. The Red commit was pushed before main was merged into the branch.
- **Fix:** process change in improvement meeting 1 (2026-12-18), in `docs/workflow-policy.md`: merge main into the
  branch before pushing a Red commit; tell the team before changing shared files; resolve a conflict as soon as it
  appears.
- **Regression evidence:** measured in `docs/improvements.md` (Improvement 1): Red commits with no CI run, before 1,
  target 0.
- **Type:** Process · **Severity:** Major (lost CI evidence for a TDD cycle)

### D-11: TDD cycle numbers 22 to 24 were used twice

- **Date found:** 2026-12-16 · **Card / PR:** PA-22 (PR #19) and PA-12 (PR #20) · **Found by:** team
- **Symptom:** PA-22 and PA-12 both used TDD cycle numbers 22 to 24 at the same time. PA-12's cycles were renumbered
  to 25 to 27, including their tags.
- **Root cause:** there was no rule for who uses which number; each card took the next free number from
  `docs/tdd-log.md` while the other card was still open.
- **Fix:** process change in improvement meeting 1 (2026-12-18), in `docs/workflow-policy.md`: when a card with TDD
  work starts, its cycle numbers are reserved in a comment on the card. First used for PA-32 (cycle 31).
- **Regression evidence:** measured in `docs/improvements.md` (Improvement 1): renumbered cycle numbers, before 3,
  target 0.
- **Type:** Process · **Severity:** Minor

### D-12: A rollback across a migration looked healthy but broke the one open application rule

- **Date found:** 2026-12-19 · **Card / PR:** PA-25, PR #31 · **Found by:** manual test (Sıla, rollback rehearsal in
  the test environment)
- **Symptom:** after rolling back from `sha-cd0d72d` to `sha-1117f82` (before the PA-19 migration), `/health` was
  `Healthy` and the smoke test passed, but a second applicant for the same animal got `500`. Log:
  `23505: duplicate key value violates unique constraint "IX_Applications_AnimalId_ApplicantEmailKey_Open"`.
- **Root cause:** the API only applies migrations forward, so the older version ran on the newer database schema. It
  does not know the column `ApplicantEmailKey`, so the database filled in the default `''`. Two open applications for
  the same animal then had the same key, and the unique index refused the second one. 2 applications were saved with
  an empty key.
- **Fix:** rolled forward to `sha-cd0d72d` and filled the empty keys with the same SQL as the migration (2 rows):
  `UPDATE "Applications" SET "ApplicantEmailKey" = lower(trim("ApplicantEmail")) WHERE "ApplicantEmailKey" = '';`
  Process change in `docs/deployments.md`: check for migrations between the two versions before a rollback, and take a
  backup with `pg_dump` before deploying a version with a new migration.
- **Regression evidence:** after the repair, two applicants for the same animal both got `201` on `sha-cd0d72d`. The
  old smoke test did not show the problem, so it has a new step 7 (a second applicant for the same animal). Times,
  image digests and outputs:
  [rollback rehearsal in `docs/deployments.md`](deployments.md#2026-12-19-rollback-rehearsal-pa-25).
- **Type:** Build and deployment · **Severity:** Major (a valid application was refused, but only after a rollback
  across a migration; found in the test environment)

## Environment problems

Smaller problems in the local setup. They were fixed when they appeared and are not counted as product defects.

- 2026-12-10, PA-8: the health check said Unhealthy because a local PostgreSQL on Windows already used port 5432. Fix:
  the compose database is published on port 15432 (`docker-compose.yml`).
- 2026-12-10, PA-13: Npgsql logged a missing `libgssapi_krb5.so.2` inside the container. Fix: `libgssapi-krb5-2` is
  installed in the runtime image (`Dockerfile`).

## Lessons learned

| # | Lesson | From | Change it led to |
|---|--------|------|------------------|
| L-1 | Merge main into the branch before pushing a Red commit, and resolve conflicts at once: CI does not run on a pull request with conflicts | D-10 | Policy: `docs/workflow-policy.md`, section "Pull requests and TDD work" and policy history 2026-12-18 |
| L-2 | Reserve TDD cycle numbers on the card when it starts | D-11 | Policy: `docs/workflow-policy.md`, same section and history row |
| L-3 | Every status that two requests can change at the same moment needs a concurrency token and a parallel test. D-1, D-5, D-6 and D-7 were all found by review or a manual parallel test, not by the first tests | D-1, D-5, D-6, D-7 | Tests: `PlacementConcurrencyTests.cs` and `ApplicationConcurrencyTests.cs`; later cards (PA-19, PA-33) wrote the parallel test first |
| L-4 | Concurrency tests need a file-based SQLite database: with in-memory SQLite all requests share one connection, so they do not really run at the same time and the problem does not show | D-1 | Test setup: `tests/PetAdoption.Api.Tests/FileDatabaseApiFactory.cs` |
| L-5 | When a status table row is used by a staff action, check that the action allows only the case the client asked for | D-3 | Test: cycle 10; the same kind of finding came up again in review of PR #13 (`MoveTo` is public) |
| L-6 | Before rerunning a failing CI job, read the error; an outside service limit gets worse with reruns | D-9 | Meeting decision: Docker Hub login if the 429 comes back |
| L-7 | A rollback can look healthy and still break a rule. Before a rollback, check for migrations between the two versions; if there are any, restore the backup or roll forward | D-12 | Deployment steps: rollback section and smoke test step 7 in `docs/deployments.md` |

## History

| Date | Change |
|------|--------|
| 2026-12-18 | Log created with D-1 to D-11 (PA-28) |
| 2026-12-19 | Added D-12 and L-7, found in the rollback rehearsal (PA-25) |
