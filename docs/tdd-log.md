# TDD log

Each cycle follows Red → Green → Refactor with a separate commit for each step. Red commits are protected with a
tag (`tdd-<n>-red`) so they stay in the history even if a pull request is squashed.

Repository: https://github.com/Silaatasli/online-pet-adoption-site

## Summary

| # | Card | Rule under test | Author | Red | Green | Refactor |
|---|---|---|---|---|---|---|
| 1 | PA-6 | An animal cannot be created without a name | Sıla | `0067e79` | `a91fc43` | `1fda1e4` |
| 2 | PA-6 | A new animal starts as Available | Sıla | `7ef362b` | `c17faad` | not needed (see cycle 2) |
| 3 | PA-6 | Species, gender and health status are required; age cannot be negative | Sıla | `8c211fe` | `c58455f` | `5ea481a` |
| 4 | PA-7 | An application cannot be submitted for an animal that is not Available | Beyza | `2a8976c` | `28e5e64` | not needed (see cycle 4) |
| 5 | PA-7 | All eight applicant fields are required | Beyza | `0ff97b2` | `5385505` | not needed (see cycle 5) |
| 6 | PA-11 | A rejected application cannot be approved | Beyza | `e110c57` | `d94993e` | not needed (see cycle 6) |
| 7 | PA-11 | An application cannot be withdrawn after a decision | Beyza | `baf22bf` | `be0410c` | part of Green (see cycle 7) |
| 8 | PA-10 | Only the manager can approve an application | Yonca | `d39f61e` | `b8b3d1e` | `73f1a78` |
| 9 | PA-11 | On Hold can go back to review, be rejected, withdrawn or closed; Closed is final | Beyza | `4f2349a` | `a943a5e` | not needed (see cycle 9) |
| 10 | PA-11 | Staff can start a review only for a Submitted application (defect found in review) | Beyza | `1752c4f` | `50c8959` | not needed (see cycle 10) |
| 11 | PA-10 | Only the manager can reject an application, and a reason is required | Yonca | `a14f733` | `8f741ed` | `9198822` |
| 12 | PA-10 | The rejection reason cannot be longer than 500 characters (from review) | Yonca | `97f447a` | `20bd2e2` | `856a5bd` |
| 13 | PA-9 | A placement is created only for an Approved application and starts as Pending | Sıla | `9f63c38` | `b28e293` | `b6e5051` |
| 14 | PA-9 | A Pending placement can be finalized or cancelled, nothing else; finalizing makes the animal Adopted | Sıla | `9d71b34` | `390125d` | `a237dec` |
| 15 | PA-9 | Luna rule: a second placement cannot be finalized for an animal that is already Adopted | Sıla | `3536541` | `3f5c2eb` | `0fc99ff` |
| 16 | PA-20 | A home visit is recorded only on a Pending placement; a Failed visit needs a note | Sıla | `6d5fd35` | `4ff833d` | `817d248` |
| 17 | PA-20 | Staff and the manager record a home visit through the API; other roles are refused | Sıla | `f04692f` | `dc5efe3` | `634b7c5` |
| 18 | PA-20 | CH-2: a placement is finalized only after a Passed home visit (changes the PA-9 rule) | Sıla | `31d8a43` | `194e64f` | `6780ec8` |
| 19 | PA-20 | A Failed home visit cancels the placement and the cancellation rules apply | Sıla | `251b249` | `5d53750` | `e842494` |
| 20 | PA-20 | Only one home visit result per placement, and it cannot be changed (from the SRS review) | Sıla | `afdb8f8` | `d58ae5d` | `294ad75` |
| 21 | PA-20 | The home visit note is at most 500 characters (from review) | Sıla | `a6d5a36` | `172947f` | `48848f9` |
| 22 | PA-22 | The applicant sees a simple status label (On Hold shows as "In review") | Sıla | `97ed262` | `5004b2f` | `4223399` |
| 23 | PA-22 | The applicant sees the status of their own application only, without contact data | Sıla | `ab71692` | `69e7373` | `2abb11e` |
| 24 | PA-22 | The applicant pages are served and fit a phone screen | Sıla | `8745d59` | `c685c41` | `afb3ff2` |
| 25 | PA-12 | Every application status change is recorded in the history with who, when and why | Beyza | `d1d868f` | `7958c44` | part of Green (see cycle 25) |
| 26 | PA-12 | The history records whether staff or the manager started the review; no other actor can | Beyza | `969adad` | `c9e067c` | `6eff3d9` |
| 27 | PA-12 | Staff and the manager see the application history in order; other roles cannot, and nobody can change it | Beyza | `ac06ea3` | `f26ef17` | not needed (see cycle 27) |
| 28 | PA-33 | Two status changes for the same application at the same moment: only one is saved (defect D-7, from review) | Sıla | `e5bcbb2` | `592aa59` | not needed (see cycle 28) |
| 29 | PA-19 | The database refuses a second open application from the same applicant (email, any case) for the same animal | Sıla | `5348fb6` | `4c61588` | `e5b7438` |
| 30 | PA-19 | Parallel applications from the same applicant: one is saved, the others get 409, not a server error | Sıla | `8668376` | `8cabd9b` | `2f09fdc` |
| 31 | PA-32 | Only staff and the manager see the applicant's contact details; other roles get 403 | Yonca | `6038df1` | `1fce949` | not needed (see cycle 31) |
| 32 | PA-37 | Staff and the manager see the applicant's answers together with the contact details | Yonca | `da86e30` | `464bbc8` | not needed (see cycle 32) |

## Cycle 1: An animal cannot be created without a name

- Card: PA-6 (requirement SR-2)
- Author: Sıla
- Date: 2026-12-10
- Test: `tests/PetAdoption.Domain.Tests/AnimalTests.cs`, `Animal_cannot_be_created_without_a_name`

### Red
- Commit: [`0067e79`](https://github.com/Silaatasli/online-pet-adoption-site/commit/0067e793e9abba66def684ee84cdaf14e5b7dc98), tag `tdd-1-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48544277061
- The test expects an `ArgumentException` when the name is empty. `Animal.Create` had no check yet.

```
Failed PetAdoption.Domain.Tests.AnimalTests.Animal_cannot_be_created_without_a_name
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.ArgumentException)
Total tests: 1, Failed: 1
```

### Green
- Commit: [`a91fc43`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a91fc43942f3a432b1efe2b9274e2ab9efb8d7a9), tag `tdd-1-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48545073715
- Added a guard in `Animal.Create`: an empty or whitespace-only name throws `ArgumentException`.

```
Passed PetAdoption.Domain.Tests.AnimalTests.Animal_cannot_be_created_without_a_name
Total tests: 1, Passed: 1
```

### Refactor
- Commit: [`1fda1e4`](https://github.com/Silaatasli/online-pet-adoption-site/commit/1fda1e4fec48f216dc2d9871f8587f00eacca24c), tag `tdd-1-refactor`
- Removed trailing whitespace left in the Green step. No behaviour change; all tests still pass.

## Cycle 2: A new animal starts as Available

- Card: PA-6 (requirement SR-1, acceptance criterion "the animal is saved with status Available")
- Author: Sıla
- Date: 2026-12-10
- Test: `tests/PetAdoption.Domain.Tests/AnimalTests.cs`, `New_animal_starts_as_available`
- Before this cycle, `AnimalStatus` and the `Status` property were added without setting a value
  (commit `179990b`), so the test could compile and fail on the assertion.

### Red
- Commit: [`7ef362b`](https://github.com/Silaatasli/online-pet-adoption-site/commit/7ef362b100992f38bdb75d8b8c65c6780c64482b), tag `tdd-2-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48546769358
- A new animal had the default status `NotAvailable`.

```
Failed PetAdoption.Domain.Tests.AnimalTests.New_animal_starts_as_available
  Assert.Equal() Failure
  Expected: Available
  Actual:   NotAvailable
Total tests: 2, Passed: 1, Failed: 1
```

### Green
- Commit: [`c17faad`](https://github.com/Silaatasli/online-pet-adoption-site/commit/c17faad36ae7d90073f3d710e5c7d2c01d0e52e2), tag `tdd-2-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48547240941
- The constructor sets `Status = AnimalStatus.Available`.

```
Passed PetAdoption.Domain.Tests.AnimalTests.New_animal_starts_as_available
Passed PetAdoption.Domain.Tests.AnimalTests.Animal_cannot_be_created_without_a_name
Total tests: 2, Passed: 2
```

### Refactor
- Not needed. The Green change was one assignment in the constructor, with no duplication or unclear naming to
  clean up. All tests pass.

## Cycle 3: Species, gender and health status are required; age cannot be negative

- Card: PA-6 (requirements SR-1, SR-2; photo is optional after CH-1)
- Author: Sıla
- Date: 2026-12-10
- Tests: `tests/PetAdoption.Domain.Tests/AnimalTests.cs`, `Animal_cannot_be_created_without_a_species`,
  `..._without_a_gender`, `..._without_a_health_status`, `..._with_a_negative_age`

### Red
- Commit: [`8c211fe`](https://github.com/Silaatasli/online-pet-adoption-site/commit/8c211fe05cdc0730882941e7e12b6eb37a004cb1), tag `tdd-3-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48547825699
- `Animal.Create` only checked the name, so the four new tests failed.

```
Failed  Animal_cannot_be_created_without_a_species
Failed  Animal_cannot_be_created_without_a_gender
Failed  Animal_cannot_be_created_without_a_health_status
Failed  Animal_cannot_be_created_with_a_negative_age
  Assert.Throws() Failure: No exception was thrown
Total tests: 6, Passed: 2, Failed: 4
```

### Green
- Commit: [`c58455f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/c58455f9806dcd15599a4c0cf8b79227e1f6573b), tag `tdd-3-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48548064150
- Added a check for each required text field and for a negative age, copying the pattern of the name check.

```
Total tests: 6, Passed: 6
```

### Refactor
- Commit: [`5ea481a`](https://github.com/Silaatasli/online-pet-adoption-site/commit/5ea481a7a9dbd06440bfc1ba511f365220df6f93), tag `tdd-3-refactor`
- The four text checks repeated the same pattern. Extracted a `Require(value, fieldName)` helper, so each required
  field is one line. The age rule stays separate because it is a different kind of check. All 6 tests still pass.

## Cycle 4: An application cannot be submitted for an animal that is not Available

- Card: PA-7 (requirement SR-7, Story B)
- Author: Beyza
- Date: 2026-12-11
- Test: `tests/PetAdoption.Domain.Tests/AdoptionApplicationTests.cs`,
  `Application_cannot_be_submitted_for_an_animal_that_is_not_available` (one case each for NotAvailable, Pending
  and Adopted)
- Before this cycle, `AdoptionApplication`, `ApplicationStatus` and `ApplicantDetails` were added without any rule
  (commit [`866e3a0`](https://github.com/Silaatasli/online-pet-adoption-site/commit/866e3a0b4a4e41a533ed154cc6e29c3beb1172dc)),
  so the test could compile and fail on behaviour. `Submit` takes the animal's id and current status, so the
  `Animal` class did not need to change.

### Red
- Commit: [`2a8976c`](https://github.com/Silaatasli/online-pet-adoption-site/commit/2a8976ce8d6e683769dc75148ba894d5d6ffa772), tag `tdd-4-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48656434668
- `Submit` did not check the animal status, so no exception was thrown.

```
Failed ...AdoptionApplicationTests.Application_cannot_be_submitted_for_an_animal_that_is_not_available(animalStatus: Pending)
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed ...(animalStatus: NotAvailable)
  Assert.Throws() Failure: No exception was thrown
Failed ...(animalStatus: Adopted)
  Assert.Throws() Failure: No exception was thrown
Failed!  - Failed: 3, Passed: 7, Skipped: 0, Total: 10
```

### Green
- Commit: [`28e5e64`](https://github.com/Silaatasli/online-pet-adoption-site/commit/28e5e64a946d765bc1e9bd17dac9b29fa2763c6b), tag `tdd-4-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48656683217
- `Submit` throws `InvalidOperationException` unless the animal is Available. `InvalidOperationException` is used
  because the input is valid but the animal's current state does not allow an application.

```
Passed!  - Failed: 0, Passed: 10, Skipped: 0, Total: 10 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 13, Skipped: 0, Total: 13 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. The Green change is a single status check with a clear message; there is no duplication to remove.
  All tests pass.

## Cycle 5: All eight applicant fields are required

- Card: PA-7 (requirement SR-6, acceptance criterion "missing required field → rejected")
- Author: Beyza
- Date: 2026-12-11
- Test: `tests/PetAdoption.Domain.Tests/AdoptionApplicationTests.cs`,
  `Application_cannot_be_submitted_with_a_missing_required_field` (one case per field: name, phone, email,
  address, home type, other pets, experience, reason)
- The Red commit also added `New_application_for_an_available_animal_starts_as_submitted`. That test passed from
  the start because the skeleton (`866e3a0`) already set the status to Submitted; it documents the behaviour and is
  not part of this cycle's evidence.

### Red
- Commit: [`0ff97b2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/0ff97b2d2db5bec1aa760e1c002b2905d2a8b607), tag `tdd-5-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48657085049
- `Submit` did not check the applicant fields, so all eight cases failed.

```
Failed ...Application_cannot_be_submitted_with_a_missing_required_field(applicant: ApplicantDetails { Name = , ... })
  Assert.Throws() Failure: No exception was thrown
(same failure for Phone, Email, Address, HomeType, OtherPets, Experience and Reason)
Failed!  - Failed: 8, Passed: 11, Skipped: 0, Total: 19
```

### Green
- Commit: [`5385505`](https://github.com/Silaatasli/online-pet-adoption-site/commit/53855053fc71818bee6895d7e5023874fff8eccb), tag `tdd-5-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48657337411
- Added a `Require(value, fieldName)` check for each field, following the pattern of `Animal.Create`. An empty or
  whitespace-only value throws `ArgumentException`.

```
Passed!  - Failed: 0, Passed: 19, Skipped: 0, Total: 19 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 13, Skipped: 0, Total: 13 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. Each required field is one line and the helper is small. `Require` is similar to the private helper
  in `Animal`; moving both into a shared helper would change PA-6 code for a very small gain, so we kept them
  separate. All tests pass.

## Cycle 6: A rejected application cannot be approved

- Card: PA-11 (requirement SR-12)
- Author: Beyza
- Date: 2026-12-11
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationStatusTransitionTests.cs`, `Rejected_application_cannot_be_approved`,
  `Submitted_application_cannot_be_approved_without_review`
- Before this cycle, `MoveTo` and `Withdraw` were added without any rule
  (commit [`d88c322`](https://github.com/Silaatasli/online-pet-adoption-site/commit/d88c322ae5ce52a743dfced5420213ea02a3ec6b)).
- The Red commit also added `Submitted_application_can_move_to_under_review`, which passed from the start because the
  skeleton allowed every change; it is not part of this cycle's evidence.
- Only the transitions the client stated directly are covered. On Hold and Closed wait for PA-16 (assumption A-3).

### Red
- Commit: [`e110c57`](https://github.com/Silaatasli/online-pet-adoption-site/commit/e110c5774a58233ac1b45ba545506bbaaa8c87f7), tag `tdd-6-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48658938988
- `MoveTo` changed the status without any check.

```
Failed ...ApplicationStatusTransitionTests.Rejected_application_cannot_be_approved
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed ...ApplicationStatusTransitionTests.Submitted_application_cannot_be_approved_without_review
  Assert.Throws() Failure: No exception was thrown
Failed!  - Failed: 2, Passed: 20, Skipped: 0, Total: 22
```

### Green
- Commit: [`d94993e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/d94993eeb60063248e5afed1417f051bacdc4f3e), tag `tdd-6-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48659692319
- `MoveTo` checks an allowed-transitions table: Submitted → UnderReview / Withdrawn, UnderReview → Approved /
  Rejected / Withdrawn. Any other change throws `InvalidOperationException` and the status stays the same.

```
Passed!  - Failed: 0, Passed: 22, Skipped: 0, Total: 22 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 25, Skipped: 0, Total: 25 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. The rule is one table and one check; adding On Hold and Closed later only adds table rows.

## Cycle 7: An application cannot be withdrawn after a decision

- Card: PA-11 (requirement SR-10)
- Author: Beyza
- Date: 2026-12-11
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationStatusTransitionTests.cs`,
  `Application_cannot_be_withdrawn_after_a_decision` (one case each for Approved and Rejected)
- The Red commit also added `Withdrawn_application_cannot_change_status`, which already passed because of the table
  from cycle 6; it is not part of this cycle's evidence.

### Red
- Commit: [`baf22bf`](https://github.com/Silaatasli/online-pet-adoption-site/commit/baf22bf17967a1e9b62e553ab2c366e4ba089baf), tag `tdd-7-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48660272466
- `Withdraw` set the status to Withdrawn without any check.

```
Failed ...ApplicationStatusTransitionTests.Application_cannot_be_withdrawn_after_a_decision(decision: Approved)
  Assert.Throws() Failure: No exception was thrown
Failed ...ApplicationStatusTransitionTests.Application_cannot_be_withdrawn_after_a_decision(decision: Rejected)
  Assert.Throws() Failure: No exception was thrown
Failed!  - Failed: 2, Passed: 23, Skipped: 0, Total: 25
```

### Green
- Commit: [`be0410c`](https://github.com/Silaatasli/online-pet-adoption-site/commit/be0410ca5d290a1938b907a5193fe0213ed3113e), tag `tdd-7-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48660624012
- `Withdraw` now calls `MoveTo(Withdrawn)`, so the same table decides when withdrawal is allowed.

```
Passed!  - Failed: 0, Passed: 25, Skipped: 0, Total: 25 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 25, Skipped: 0, Total: 25 - PetAdoption.Api.Tests.dll
```

### Refactor
- Done as part of Green: the smallest change that passed was to reuse `MoveTo`, which also removed the second place
  that set the status. No separate refactor commit was needed. All tests pass.

## Cycle 8: Only the manager can approve an application

- Card: PA-10 (requirement SR-13)
- Author: Yonca
- Date: 2026-12-14
- Tests: `tests/PetAdoption.Api.Tests/ApplicationStatusEndpointsTests.cs`,
  `Manager_approves_an_application_under_review`, `Only_the_manager_can_approve_an_application`
  (no role, Applicant, Volunteer, Staff)
- The rule is about who sends the request, so the tests are at the API level. Which status can be approved is
  already decided by the transition table from cycles 6 and 9.

### Red
- Commit: [`d39f61e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/d39f61e72376be655631263def8b9617be56454c), tag `tdd-8-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49356465706
- There was no approve endpoint yet, so every request returned `404`.

```
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Only_the_manager_can_approve_an_application(role: "Volunteer")
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Only_the_manager_can_approve_an_application(role: "Applicant")
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Only_the_manager_can_approve_an_application(role: null)
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Only_the_manager_can_approve_an_application(role: "Staff")
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Manager_approves_an_application_under_review
  Expected: OK
  Actual:   NotFound
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 5, Passed: 39, Skipped: 0, Total: 44 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`b8b3d1e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/b8b3d1e06eba87ed00f12de84ea17d6a81c35129), tag `tdd-8-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49357597956
- Added `Roles.IsManager` and `POST /applications/{id}/approve`. Any role other than Manager gets `403` and the
  status is unchanged. The manager's request goes through `MoveTo(Approved)`, so a status change the table does not
  allow returns `409`.

```
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 44, Skipped: 0, Total: 44 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`73f1a78`](https://github.com/Silaatasli/online-pet-adoption-site/commit/73f1a783ce5f93a2cbe0eefd420e509b5a5e40be), tag `tdd-8-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49358435825
- Added `Approve()` to `AdoptionApplication` and the endpoint now calls it, the same way `/review` and `/withdraw`
  call `StartReview()` and `Withdraw()`. No behaviour change; all tests still pass.

## Cycle 9: On Hold and Closed transitions

- Card: PA-11 (requirement SR-12)
- Author: Beyza
- Date: 2026-12-12
- Source: client interview 2 (`docs/meetings/2026-12-12-client-interview-2.md`, Q1 and Q3). The client confirmed SR-12
  (assumption A-3) and added On Hold → Rejected by the manager with a reason.
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationStatusTransitionTests.cs`, `On_hold_application_can_move_to`
  (UnderReview, Rejected, Withdrawn, Closed), `On_hold_application_cannot_be_approved_without_review`,
  `Closed_application_cannot_change_status` (five target statuses)
- Cycle number 8 is kept for Yonca.
- The reason and the manager-only check for a rejection belong to PA-10. Moving applications to On Hold and Closed
  automatically belongs to PA-9.

### Red
- Commit: [`4f2349a`](https://github.com/Silaatasli/online-pet-adoption-site/commit/4f2349a96d56858f608002ef26217bd0b2fbe2e1), tag `tdd-9-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48988926086
- The table had no On Hold row, so even putting an application On Hold failed.

```
Failed PetAdoption.Domain.Tests.ApplicationStatusTransitionTests.On_hold_application_can_move_to(target: UnderReview)
  System.InvalidOperationException : An application cannot move from UnderReview to OnHold.
Failed PetAdoption.Domain.Tests.ApplicationStatusTransitionTests.Closed_application_cannot_change_status(target: Approved)
  System.InvalidOperationException : An application cannot move from UnderReview to OnHold.
Failed!  - Failed: 10, Passed: 25, Skipped: 0, Total: 35 - PetAdoption.Domain.Tests.dll
```

### Green
- Commit: [`a943a5e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a943a5e53ae6dd6a6354d1fa0f1ee5d9d2144ad7), tag `tdd-9-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48989040007
- Added UnderReview → OnHold and OnHold → UnderReview / Rejected / Withdrawn / Closed. Closed has no row, so it is final.

```
Passed!  - Failed: 0, Passed: 35, Skipped: 0, Total: 35 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 38, Skipped: 0, Total: 38 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. As expected in cycle 6, the change only added table rows.

## Cycle 10: Staff can start a review only for a Submitted application

- Card: PA-11 (requirement SR-12; client interview 2, Q1)
- Author: Beyza
- Date: 2026-12-12
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationStatusTransitionTests.cs`,
  `Staff_cannot_start_a_review_of_an_on_hold_application`, `Staff_can_start_a_review_of_a_submitted_application`;
  `tests/PetAdoption.Api.Tests/ApplicationStatusEndpointsTests.cs`,
  `Review_of_an_on_hold_application_is_refused_and_status_is_unchanged`
- Defect found in review: Yonca's review of PR #11 noted that `POST /applications/{id}/review` let staff move an
  On Hold application back to Under Review. The client said this happens only when a placement is cancelled.
- Root cause: cycle 9 added the OnHold → UnderReview row to the table, and the endpoint checked only the table.
  The row is still needed for PA-9 (cancelled placement), so the rule for starting a review must be separate.
- The Red commit added `StartReview()` with the old behaviour (it only called `MoveTo(UnderReview)`) and made the
  endpoint use it, so the tests fail on the rule and not on a compile error.
  `Staff_can_start_a_review_of_a_submitted_application` passed from the start; it is not part of this cycle's evidence.

### Red
- Commit: [`1752c4f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/1752c4f591cd4596fa5d07f72726e6e4a46b102a), tag `tdd-10-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48990803912

```
Failed PetAdoption.Domain.Tests.ApplicationStatusTransitionTests.Staff_cannot_start_a_review_of_an_on_hold_application
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed!  - Failed: 1, Passed: 36, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Review_of_an_on_hold_application_is_refused_and_status_is_unchanged
  Expected: Conflict
  Actual:   OK
Failed!  - Failed: 1, Passed: 38, Skipped: 0, Total: 39 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`50c8959`](https://github.com/Silaatasli/online-pet-adoption-site/commit/50c89591636b49bddbf5fec4c443680283df45d3), tag `tdd-10-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48990908136
- `StartReview()` throws unless the application is Submitted; the endpoint returns `409` and the status is unchanged.
  The OnHold → UnderReview row stays in the table for PA-9.

```
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 39, Skipped: 0, Total: 39 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. One guard in one method.
- Lesson: when a row is added to the transition table, check every endpoint that calls `MoveTo` for that target.

## Cycle 11: Only the manager can reject an application, and a reason is required

- Card: PA-10 (requirements SR-13, SR-14; client interview 2, Q3)
- Author: Yonca
- Date: 2026-12-14
- Tests: `tests/PetAdoption.Api.Tests/ApplicationStatusEndpointsTests.cs`,
  `Manager_rejects_an_application_with_a_reason` (Under Review and On Hold),
  `Rejection_without_a_reason_is_refused_and_status_is_unchanged` (empty and spaces only),
  `Only_the_manager_can_reject_an_application` (no role, Applicant, Volunteer, Staff)
- The Red commit also added `RejectApplicationRequest` and an empty `RejectionReason` in `ApplicationResponse` so the
  tests compile and fail on the rule, not on a compile error.

### Red
- Commit: [`a14f733`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a14f7330e18eb8bc9eb39fa6662d4479b63b5596), tag `tdd-11-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49360384111
- There was no reject endpoint yet, so every request returned `404`.

```
Failed ...ApplicationStatusEndpointsTests.Rejection_without_a_reason_is_refused_and_status_is_unchanged(reason: "   ")
  Expected: BadRequest
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Rejection_without_a_reason_is_refused_and_status_is_unchanged(reason: "")
  Expected: BadRequest
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Only_the_manager_can_reject_an_application(role: "Applicant")
  Expected: Forbidden
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Only_the_manager_can_reject_an_application(role: null)
  Expected: Forbidden
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Only_the_manager_can_reject_an_application(role: "Volunteer")
  Expected: Forbidden
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Only_the_manager_can_reject_an_application(role: "Staff")
  Expected: Forbidden
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Manager_rejects_an_application_with_a_reason(status: UnderReview)
  Expected: OK
  Actual:   NotFound
Failed ...ApplicationStatusEndpointsTests.Manager_rejects_an_application_with_a_reason(status: OnHold)
  Expected: OK
  Actual:   NotFound
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 8, Passed: 44, Skipped: 0, Total: 52 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`8f741ed`](https://github.com/Silaatasli/online-pet-adoption-site/commit/8f741ed0fa32e32b630648c604775148a2a5f892), tag `tdd-11-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49361456809
- Added `RejectionReason` and `Reject(reason)` to `AdoptionApplication`. An empty reason throws `ArgumentException`,
  then `MoveTo(Rejected)` checks the table. Added `POST /applications/{id}/reject` (manager only) and the
  `AddRejectionReason` migration (one nullable text column). The response now includes the reason.

```
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 52, Skipped: 0, Total: 52 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`9198822`](https://github.com/Silaatasli/online-pet-adoption-site/commit/919882236fbacdc6f4d20b0ce6eb7ecdb900f02a), tag `tdd-11-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49362286580
- Moved the `400` for a missing reason into `ChangeStatus`, so `/reject` looks like `/approve`. `StartReview`,
  `Approve` and `Withdraw` never throw `ArgumentException`, so their endpoints work the same. Also removed the
  `= null` default on `RejectionReason` that was only there for the Red step. All tests still pass.

## Cycle 12: The rejection reason cannot be longer than 500 characters

- Card: PA-10 (requirement SR-14)
- Author: Yonca
- Date: 2026-12-14
- Source: Sıla's review of PR #13. The reason column had no length limit, unlike the text fields on Animal.
- Test: `tests/PetAdoption.Api.Tests/ApplicationStatusEndpointsTests.cs`,
  `Rejection_with_a_reason_longer_than_500_characters_is_refused`
- Sıla also asked for 404 tests for `/approve` and `/reject` and 409 tests for status changes the table does not
  allow. They were added in [`a4d0cc3`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a4d0cc3e6ce4891e086a9940499c720ff5133054)
  and passed from the start, so they are not part of this cycle's evidence.

### Red
- Commit: [`97f447a`](https://github.com/Silaatasli/online-pet-adoption-site/commit/97f447a58c493d145ca0f7514e18e3cdf5ebd791), tag `tdd-12-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49366446231
- `Reject` only checked that the reason was not empty, so a 501 character reason was accepted.

```
Failed PetAdoption.Api.Tests.ApplicationStatusEndpointsTests.Rejection_with_a_reason_longer_than_500_characters_is_refused
  Expected: BadRequest
  Actual:   OK
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 1, Passed: 52, Skipped: 0, Total: 53 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`20bd2e2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/20bd2e23eada1842ea0fb037a1b82c5452d93952), tag `tdd-12-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49367471902
- Added `RejectionReasonMaxLength = 500` and a length check in `Reject`. `HasMaxLength(500)` on the column and the
  `LimitRejectionReasonLength` migration (text to varchar(500)). The column was added today and no reason over 500
  characters was stored.

```
Passed!  - Failed: 0, Passed: 37, Skipped: 0, Total: 37 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 53, Skipped: 0, Total: 53 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`856a5bd`](https://github.com/Silaatasli/online-pet-adoption-site/commit/856a5bd2d3e9fdde4638af84c58c55fa7fa692cd), tag `tdd-12-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49370013154
- `Require` now takes an optional max length, like `Animal.Require`, and `Reject` uses it instead of a separate
  check. Same error message as Animal. No behaviour change; all tests still pass.

## Cycle 13: A placement is created only for an Approved application and starts as Pending

- Card: PA-9 (requirement SR-16)
- Author: Sıla
- Date: 2026-12-14
- Tests: `tests/PetAdoption.Domain.Tests/PlacementTests.cs`,
  `Placement_for_an_approved_application_starts_as_pending`,
  `Placement_cannot_be_created_for_an_application_that_is_not_approved`
- The Red commit also added `PlacementStatus` and an empty `Placement.Create` so the tests compile and fail on the
  rule, not on a compile error.

### Red
- Commit: [`9f63c38`](https://github.com/Silaatasli/online-pet-adoption-site/commit/9f63c388823d255850787322f48f8708699cd5bb), tag `tdd-13-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49377127991
- `Create` returned an empty placement: it did not keep the application id and accepted an application that was
  only Under Review.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Placement_cannot_be_created_for_an_application_that_is_not_approved
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed PetAdoption.Domain.Tests.PlacementTests.Placement_for_an_approved_application_starts_as_pending
  Assert.Equal() Failure: Values differ
  Expected: 69387c76-66f3-4798-9472-3bf3d7686036
  Actual:   00000000-0000-0000-0000-000000000000
Failed!  - Failed: 2, Passed: 37, Skipped: 0, Total: 39 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`b28e293`](https://github.com/Silaatasli/online-pet-adoption-site/commit/b28e2933db08cd5038eae61caf3076e871128214), tag `tdd-13-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49378053808
- `Create` throws `InvalidOperationException` unless the application is Approved, and otherwise returns a new
  placement with the application id, the animal id and status Pending.

```
Passed!  - Failed: 0, Passed: 39, Skipped: 0, Total: 39 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`b6e5051`](https://github.com/Silaatasli/online-pet-adoption-site/commit/b6e50513de716b12086d7b100c2dbee594a91c9f), tag `tdd-13-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49378474699 (tests passed in the first attempt; the docker-image job failed on a network error while pulling the build tool and passed on re-run, attempt 2)
- Fixed the indentation of the new constructor, added comments for the EF Core constructor and the SR-16 rule, and
  added the missing final newlines. No behaviour change; all tests still pass.

## Cycle 14: A Pending placement can be finalized or cancelled, nothing else

- Card: PA-9 (requirements SR-4, SR-17)
- Author: Sıla
- Date: 2026-12-14
- Tests: `tests/PetAdoption.Domain.Tests/PlacementTests.cs`,
  `Pending_placement_can_be_finalized_and_the_animal_becomes_adopted`, `Pending_placement_can_be_cancelled`,
  `Cancelled_placement_cannot_be_finalized`, `Finalized_placement_cannot_be_cancelled`
- The method is called `MarkFinalized`, not `Finalize`, because `Finalize` is the name C# uses for object cleanup.
- The Red commit added empty `MarkFinalized` and `Cancel` methods so the tests compile and fail on the rule.

### Red
- Commit: [`9d71b34`](https://github.com/Silaatasli/online-pet-adoption-site/commit/9d71b341b19af786aa6d72abb0a5fdd37486e43a), tag `tdd-14-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49379990858
- The empty methods left the placement Pending and did not refuse any change.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Pending_placement_can_be_cancelled
  Assert.Equal() Failure: Values differ
  Expected: Cancelled
  Actual:   Pending
Failed PetAdoption.Domain.Tests.PlacementTests.Finalized_placement_cannot_be_cancelled
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed PetAdoption.Domain.Tests.PlacementTests.Cancelled_placement_cannot_be_finalized
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed PetAdoption.Domain.Tests.PlacementTests.Pending_placement_can_be_finalized_and_the_animal_becomes_adopted
  Assert.Equal() Failure: Values differ
  Expected: Finalized
  Actual:   Pending
Failed!  - Failed: 4, Passed: 39, Skipped: 0, Total: 43 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`390125d`](https://github.com/Silaatasli/online-pet-adoption-site/commit/390125df05596c3d45d977ae71d33f7ada870db9), tag `tdd-14-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49380651344
- `MarkFinalized` and `Cancel` throw `InvalidOperationException` unless the placement is Pending. Finalizing also
  calls the new `Animal.MarkAdopted()`, so the animal becomes Adopted (SR-4).

```
Passed!  - Failed: 0, Passed: 43, Skipped: 0, Total: 43 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`a237dec`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a237dec558515f77b6e6ee98c3593c921a8d1fb9), tag `tdd-14-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49380998375
- The same Pending check was written twice; it moved into `RequirePending(action)`. Added comments for SR-4 and
  SR-17 and fixed the indentation. No behaviour change; all tests still pass.

## Cycle 15: Luna rule: a second placement cannot be finalized for an adopted animal

- Card: PA-9 (requirement SR-18; proposal CR-3, scenario in section 9 and testable rule in section 10)
- Author: Sıla
- Date: 2026-12-14
- Test: `tests/PetAdoption.Domain.Tests/PlacementTests.cs`,
  `Second_placement_cannot_be_finalized_for_an_animal_that_is_already_adopted`
- Two Pending placements exist for Luna. The first is finalized, so Luna is Adopted. Finalizing the second must be
  refused, the second stays Pending and the first stays Finalized.
- This is the check in the domain code. Two requests at the same moment are covered later in PA-9 by a database
  constraint and an integration test.

### Red
- Commit: [`3536541`](https://github.com/Silaatasli/online-pet-adoption-site/commit/35365419bc27811f21344dc5c2964b8a8ca4c8df), tag `tdd-15-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49381703124
- `MarkFinalized` only checked that the placement was Pending, so the second placement was finalized too.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Second_placement_cannot_be_finalized_for_an_animal_that_is_already_adopted
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed!  - Failed: 1, Passed: 43, Skipped: 0, Total: 44 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`3f5c2eb`](https://github.com/Silaatasli/online-pet-adoption-site/commit/3f5c2eb18b9e3d7c0b68a19cf1644660d7d4b9ff), tag `tdd-15-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49382020221
- `MarkFinalized` throws `InvalidOperationException` when the animal is already Adopted, before anything changes.

```
Passed!  - Failed: 0, Passed: 44, Skipped: 0, Total: 44 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`0fc99ff`](https://github.com/Silaatasli/online-pet-adoption-site/commit/0fc99ffe74d07dd56179e279bf8ab3f946380057), tag `tdd-15-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49382147380
- Named the rule in a comment (SR-18, CR-3) and fixed the indentation of the test. No behaviour change; all tests
  still pass.

## Cycle 16: A home visit is recorded only on a Pending placement

- Card: PA-20 (requirement SR-20; requirement change CH-2)
- Author: Sıla
- Date: 2026-12-15
- Tests: `tests/PetAdoption.Domain.Tests/PlacementTests.cs`, `Passed_home_visit_is_recorded_on_a_pending_placement`,
  `Failed_home_visit_without_a_note_is_refused_and_nothing_is_recorded`,
  `Home_visit_cannot_be_recorded_for_a_placement_that_is_not_pending`
- A missing note is wrong input, so it throws `ArgumentException` (`400` in the API, as for a rejection without a
  reason). A visit on a placement that is not Pending throws `InvalidOperationException` (`409`).
- The Red commit added the `VisitResult` enum, the visit properties and an empty `RecordVisit` so the tests compile.

### Red
- Commit: [`6d5fd35`](https://github.com/Silaatasli/online-pet-adoption-site/commit/6d5fd357bb18403ed371e2d4f82bb927b0a9f483), tag `tdd-16-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49536392355
- The empty method saved nothing and refused nothing.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Passed_home_visit_is_recorded_on_a_pending_placement
Failed PetAdoption.Domain.Tests.PlacementTests.Home_visit_cannot_be_recorded_for_a_placement_that_is_not_pending
  Assert.Throws() Failure: No exception was thrown
Failed PetAdoption.Domain.Tests.PlacementTests.Failed_home_visit_without_a_note_is_refused_and_nothing_is_recorded
  Assert.Throws() Failure: No exception was thrown
Failed!  - Failed: 3, Passed: 55, Skipped: 0, Total: 58 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 78, Skipped: 0, Total: 78 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`4ff833d`](https://github.com/Silaatasli/online-pet-adoption-site/commit/4ff833db5a4554d57966739b4ef9e8a5676f39ed), tag `tdd-16-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49536680107
- `RecordVisit` checks that the placement is Pending, requires a note for a Failed visit and then saves the date,
  result and note.

```
Passed!  - Failed: 0, Passed: 58, Skipped: 0, Total: 58 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 78, Skipped: 0, Total: 78 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`817d248`](https://github.com/Silaatasli/online-pet-adoption-site/commit/817d248cf020626e525796847d1899a7f2103735), tag `tdd-16-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49536872625
- Fixed the indentation and moved the visit date used by the tests into one `VisitDay` field. No behaviour change.

## Cycle 17: Staff and the manager record a home visit through the API

- Card: PA-20 (requirement SR-20)
- Author: Sıla
- Date: 2026-12-15
- Tests: `tests/PetAdoption.Api.Tests/PlacementEndpointsTests.cs`, `Staff_and_the_manager_record_a_passed_home_visit`
  (Staff, Manager), `Failed_home_visit_without_a_note_is_refused_and_not_saved`,
  `Volunteers_and_applicants_cannot_record_a_home_visit` (Volunteer, Applicant, no role)
- The order changed from the first plan: the endpoint comes before the finalize rule, so the PA-9 API tests can record
  a visit before they finalize (cycle 18).

### Red
- Commit: [`f04692f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/f04692fd1db7136333a61873145a098cedfbd84e), tag `tdd-17-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49537315468
- The endpoint did not exist yet, so every request got `404`.

```
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Failed_home_visit_without_a_note_is_refused_and_not_saved
  Expected: BadRequest
  Actual:   NotFound
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Volunteers_and_applicants_cannot_record_a_home_visit(role: "Volunteer")
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Staff_and_the_manager_record_a_passed_home_visit(role: "Staff")
(6 failed in total)
Passed!  - Failed: 0, Passed: 58, Skipped: 0, Total: 58 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 6, Passed: 78, Skipped: 0, Total: 84 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`dc5efe3`](https://github.com/Silaatasli/online-pet-adoption-site/commit/dc5efe36d47eef992a917c05cba05803eedd8b46), tag `tdd-17-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49538601469
- New endpoint `POST /placements/{id}/visit` (staff and the manager), `400` for a missing date, result or note,
  visit fields in `PlacementResponse`, the result stored as text, and migration `AddHomeVisit` (three new columns in
  `Placements`).

```
Passed!  - Failed: 0, Passed: 58, Skipped: 0, Total: 58 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 84, Skipped: 0, Total: 84 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`634b7c5`](https://github.com/Silaatasli/online-pet-adoption-site/commit/634b7c5b2acec0ddb4865eff307c4748c34e838f), tag `tdd-17-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49538800469
- The three tests share a `PostVisit` helper, and the endpoint is documented in the README. No behaviour change.

## Cycle 18: CH-2: a placement is finalized only after a Passed home visit

- Card: PA-20 (requirements SR-17, SR-21; requirement change CH-2)
- Author: Sıla
- Date: 2026-12-15
- Tests: `Placement_without_a_passed_home_visit_cannot_be_finalized` in
  `tests/PetAdoption.Domain.Tests/PlacementTests.cs` and in `tests/PetAdoption.Api.Tests/PlacementEndpointsTests.cs`
- **This cycle changes a rule that was already implemented in PA-9.** Old rule (cycle 14): the manager can finalize any
  Pending placement. New rule (CH-2, client interview 2, Q2): only after a Passed home visit. See the change log in
  `docs/requirements/srs.md`.

### Red
- Commit: [`31d8a43`](https://github.com/Silaatasli/online-pet-adoption-site/commit/31d8a436011d4fa1f40dc05f3d6851d7c5093e68), tag `tdd-18-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49539402876
- With the old rule, a placement without a visit was finalized.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Placement_without_a_passed_home_visit_cannot_be_finalized
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.InvalidOperationException)
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Placement_without_a_passed_home_visit_cannot_be_finalized
  Expected: Conflict
  Actual:   OK
Failed!  - Failed: 1, Passed: 58, Skipped: 0, Total: 59 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 1, Passed: 84, Skipped: 0, Total: 85 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`194e64f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/194e64ffde219a52327649ba52e760ca8afa5652), tag `tdd-18-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49539744854
- `MarkFinalized` refuses a placement without a Passed visit.
- Regression: with the new rule in place, six PA-9 tests that tested the old rule failed (local run before they were
  updated):

```
Failed PetAdoption.Domain.Tests.PlacementTests.Second_placement_cannot_be_finalized_for_an_animal_that_is_already_adopted
Failed PetAdoption.Domain.Tests.PlacementTests.Finalized_placement_cannot_be_cancelled
Failed PetAdoption.Domain.Tests.PlacementTests.Pending_placement_can_be_finalized_and_the_animal_becomes_adopted
Failed!  - Failed: 3, Passed: 56, Skipped: 0, Total: 59 - PetAdoption.Domain.Tests.dll
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Luna_a_second_placement_cannot_be_finalized_for_the_same_animal
Failed PetAdoption.Api.Tests.PlacementConcurrencyTests.Two_finalize_requests_at_the_same_time_leave_one_finalized_placement
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Manager_finalizes_a_placement_the_animal_is_adopted_and_the_others_are_closed
Failed!  - Failed: 3, Passed: 82, Skipped: 0, Total: 85 - PetAdoption.Api.Tests.dll
```

- These tests now record a Passed visit before they finalize. Two more tests did not fail but would have passed for
  the wrong reason, so they were updated too: in
  `Two_requests_for_the_same_placement_at_the_same_time_only_one_succeeds` only the cancel request could still
  succeed, and `Cancelled_placement_cannot_be_finalized` would be refused for the missing visit. In the Luna tests
  both placements have a Passed visit, so the second one is refused by the Luna rule and not by the missing visit.

```
Passed!  - Failed: 0, Passed: 59, Skipped: 0, Total: 59 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 85, Skipped: 0, Total: 85 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`6780ec8`](https://github.com/Silaatasli/online-pet-adoption-site/commit/6780ec895b1e9996425bc05677b67cce782b377a), tag `tdd-18-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49539861980
- The concurrency tests share a `VisitedPlacement` helper, and the README row for finalize names the new rule. No
  behaviour change.

## Cycle 19: A Failed home visit cancels the placement

- Card: PA-20 (requirements SR-22, SR-25; client interview 2, Q1 and Q2)
- Author: Sıla
- Date: 2026-12-15
- Tests: `Failed_home_visit_with_a_note_cancels_the_placement` in `tests/PetAdoption.Domain.Tests/PlacementTests.cs`,
  `Failed_home_visit_cancels_the_placement_and_the_animal_and_applications_go_back` in
  `tests/PetAdoption.Api.Tests/PlacementEndpointsTests.cs`

### Red
- Commit: [`251b249`](https://github.com/Silaatasli/online-pet-adoption-site/commit/251b249741232d3fbdaa2848e59d241cb0b9cee2), tag `tdd-19-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49540010200
- A Failed visit was saved, but the placement stayed Pending.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Failed_home_visit_with_a_note_cancels_the_placement
  Expected: Cancelled
  Actual:   Pending
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Failed_home_visit_cancels_the_placement_and_the_animal_and_applications_go_back
  Expected: Cancelled
  Actual:   Pending
Failed!  - Failed: 1, Passed: 59, Skipped: 0, Total: 60 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 1, Passed: 85, Skipped: 0, Total: 86 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`5d53750`](https://github.com/Silaatasli/online-pet-adoption-site/commit/5d53750ca8d809e7d9530dfc4ef31203ea4829c9), tag `tdd-19-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49540121589
- A Failed visit sets the placement to Cancelled. The visit endpoint then closes the approved application ("Placement
  cancelled"), sets the animal back to Available and moves the applications on hold back to Under Review, as the
  cancel endpoint does.

```
Passed!  - Failed: 0, Passed: 60, Skipped: 0, Total: 60 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 86, Skipped: 0, Total: 86 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`e842494`](https://github.com/Silaatasli/online-pet-adoption-site/commit/e84249432d26135a8063f4eece8a3384942fcec2), tag `tdd-19-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49540232677
- The cancellation rules were written twice (cancel and visit endpoints); they moved into one `ApplyCancellation`
  method (SR-25). README updated. No behaviour change.

## Cycle 20: Only one home visit result per placement

- Card: PA-20 (requirement SR-20, version 1.1)
- Author: Sıla
- Date: 2026-12-15
- Tests: `Second_home_visit_cannot_be_recorded_and_the_first_result_stays` in
  `tests/PetAdoption.Domain.Tests/PlacementTests.cs`, `Second_home_visit_is_refused_and_the_first_result_stays` in
  `tests/PetAdoption.Api.Tests/PlacementEndpointsTests.cs`
- Source: the independent SRS review (PA-17, finding R-08) asked whether a visit result can be recorded twice or
  changed. The team decided: one result per placement, and it cannot be changed (SRS 1.1, SR-20). Before this cycle a
  second visit replaced the first one.

### Red
- Commit: [`afdb8f8`](https://github.com/Silaatasli/online-pet-adoption-site/commit/afdb8f8f17e21fb95eaa1455c3e5cfe5b2432429), tag `tdd-20-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49542886329
- A second visit after a Passed visit was accepted.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Second_home_visit_cannot_be_recorded_and_the_first_result_stays
  Expected: typeof(System.InvalidOperationException)
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Second_home_visit_is_refused_and_the_first_result_stays
  Expected: Conflict
  Actual:   OK
Failed!  - Failed: 1, Passed: 60, Skipped: 0, Total: 61 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 1, Passed: 86, Skipped: 0, Total: 87 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`d58ae5d`](https://github.com/Silaatasli/online-pet-adoption-site/commit/d58ae5dc4d73d8e3e4047583995a7c75c35c6406), tag `tdd-20-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49542964196
- `RecordVisit` throws `InvalidOperationException` when a visit result is already recorded, so the API returns `409`.

```
Passed!  - Failed: 0, Passed: 61, Skipped: 0, Total: 61 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 87, Skipped: 0, Total: 87 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`294ad75`](https://github.com/Silaatasli/online-pet-adoption-site/commit/294ad756daa3f31986ffe90b30c8e13de9be248f), tag `tdd-20-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49543103297
- The README row for the visit endpoint names the rule. The code change was already small and in one place, so there
  was nothing else to clean up. No behaviour change.

## Cycle 21: The home visit note is at most 500 characters

- Card: PA-20 (requirement SR-20)
- Author: Sıla
- Date: 2026-12-16
- Tests: `Home_visit_note_longer_than_the_limit_is_refused_and_nothing_is_recorded` in
  `tests/PetAdoption.Domain.Tests/PlacementTests.cs`, `Home_visit_note_longer_than_the_limit_is_refused_and_not_saved`
  in `tests/PetAdoption.Api.Tests/PlacementEndpointsTests.cs`
- Source: review of PR #18 (Beyza) asked for the same limit as the rejection reason (cycle 12).
- The Red commit added the constant `Placement.VisitNoteMaxLength = 500` so the tests compile.

### Red
- Commit: [`a6d5a36`](https://github.com/Silaatasli/online-pet-adoption-site/commit/a6d5a36e6f898fd28a78c039c255e55724e55bbc), tag `tdd-21-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49876093891
- A note of 501 characters was saved.

```
Failed PetAdoption.Domain.Tests.PlacementTests.Home_visit_note_longer_than_the_limit_is_refused_and_nothing_is_recorded
  Expected: typeof(System.ArgumentException)
Failed PetAdoption.Api.Tests.PlacementEndpointsTests.Home_visit_note_longer_than_the_limit_is_refused_and_not_saved
  Expected: BadRequest
  Actual:   OK
Failed!  - Failed: 1, Passed: 61, Skipped: 0, Total: 62 - PetAdoption.Domain.Tests.dll
Failed!  - Failed: 1, Passed: 88, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`172947f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/172947f5d44a20912c2a5aeb812090f42fd7db4f), tag `tdd-21-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49876387206
- `RecordVisit` refuses a note longer than 500 characters (`400` in the API). The database column has the same limit
  (migration `LimitVisitNoteLength`).

```
Passed!  - Failed: 0, Passed: 62, Skipped: 0, Total: 62 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 89, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`48848f9`](https://github.com/Silaatasli/online-pet-adoption-site/commit/48848f9aecb1f7600a6cf14f05fc6f3db1fbd308), tag `tdd-21-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49876722613
- The note is trimmed once, and the README names the limit. No behaviour change.

The same review also found a defect: two home visits for the same placement at the same moment could both be saved.
It was fixed in this pull request with a failing test first
([`525a023`](https://github.com/Silaatasli/online-pet-adoption-site/commit/525a0233b36653bf54412cf1341032aeacb1eae4), CI run https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49875359841 failed) and then
the fix ([`eb72ea5`](https://github.com/Silaatasli/online-pet-adoption-site/commit/eb72ea5c2013611de49cdb91cec0277b694f1944), the visit result is a concurrency token).
It goes into the defect log (PA-28).

## Cycle 22: The applicant sees a simple status label

- Card: PA-22 (requirement SR-23)
- Author: Sıla
- Date: 2026-12-16
- Tests: `tests/PetAdoption.Domain.Tests/ApplicantStatusTests.cs` (7 tests)
- On Hold is shown as "In review", and a Closed application shows its closure reason (SRS review R-01).
- The Red commit added `ApplicantStatus.LabelFor` returning an empty string so the tests compile.

### Red
- Commit: [`97ed262`](https://github.com/Silaatasli/online-pet-adoption-site/commit/97ed2621d74ce51cec1ac4052e145cf2a928b186), tag `tdd-22-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49882591780
- Every label was empty.

```
Failed PetAdoption.Domain.Tests.ApplicantStatusTests.Submitted_application_is_received
  Expected: "Received"
  Actual:   ""
Failed PetAdoption.Domain.Tests.ApplicantStatusTests.Closed_application_shows_the_closure_reason
  Expected: "Closed: animal adopted"
  Actual:   ""
Failed!  - Failed: 7, Passed: 62, Skipped: 0, Total: 69 - PetAdoption.Domain.Tests.dll
```

### Green
- Commit: [`5004b2f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/5004b2ff365a47258bb6e8362180a066c0855ba6), tag `tdd-22-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49882734117
- `ApplicantStatus.LabelFor` maps each application status, and the placement status, to a short label.

```
Passed!  - Failed: 0, Passed: 69, Skipped: 0, Total: 69 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 89, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`4223399`](https://github.com/Silaatasli/online-pet-adoption-site/commit/422339939d5bec0332fbd0e0d6a8cf07db13252b), tag `tdd-22-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49882907722
- The labels are written as one switch expression. No behaviour change.

## Cycle 23: The applicant follows their own application

- Card: PA-22 (requirement SR-23)
- Author: Sıla
- Date: 2026-12-16
- Tests: `tests/PetAdoption.Api.Tests/ApplicantStatusEndpointTests.cs` (4 tests)
- `GET /applications/{id}/status?email=...` returns the label only to the email used in the application, and
  returns no contact data (assumption A-9: the applicant is identified by email).

### Red
- Commit: [`ab71692`](https://github.com/Silaatasli/online-pet-adoption-site/commit/ab71692f0564e0de849c2acdcf5dc1b6417d0eeb), tag `tdd-23-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49883281947
- The endpoint did not exist yet.

```
Failed PetAdoption.Api.Tests.ApplicantStatusEndpointTests.Applicant_sees_the_label_of_their_own_application_without_contact_data
  Expected: OK
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicantStatusEndpointTests.Someone_else_cannot_see_the_application
  Expected: Forbidden
  Actual:   NotFound
Failed!  - Failed: 4, Passed: 89, Skipped: 0, Total: 93 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`69e7373`](https://github.com/Silaatasli/online-pet-adoption-site/commit/69e7373cf03fd82201725f5ad5a96b536cbcf122), tag `tdd-23-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49883436071
- The endpoint returns `404` for an unknown application, `403` for a missing or different email, and otherwise the
  label and the rejection reason.

```
Passed!  - Failed: 0, Passed: 69, Skipped: 0, Total: 69 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`2abb11e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/2abb11ebc42e455f2013f955c9dd74c9ea29772e), tag `tdd-23-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49883516478
- The README documents the endpoint, and the test helpers are put in order. No behaviour change.

## Cycle 24: The applicant pages are served and fit a phone screen

- Card: PA-22 (requirement SR-23)
- Author: Sıla
- Date: 2026-12-16
- Tests: `Applicant_page_is_served_and_fits_a_phone_screen` in `tests/PetAdoption.Api.Tests/ApplicantPagesTests.cs`
  (3 cases: `/`, `/apply.html`, `/status.html`)

### Red
- Commit: [`8745d59`](https://github.com/Silaatasli/online-pet-adoption-site/commit/8745d595820978f07e823bc767de6684d6d5a2b9), tag `tdd-24-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49883617185
- The API served no pages.

```
Failed PetAdoption.Api.Tests.ApplicantPagesTests.Applicant_page_is_served_and_fits_a_phone_screen(path: "/", heading: "Animals for adoption")
  Expected: OK
  Actual:   NotFound
Failed!  - Failed: 3, Passed: 93, Skipped: 0, Total: 96 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`c685c41`](https://github.com/Silaatasli/online-pet-adoption-site/commit/c685c4140bbf78430c2b2630398c0df02540f436), tag `tdd-24-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49883823662
- Three static pages in `wwwroot` (animal list, application form, status) with a mobile-first style sheet. The API
  serves them with `UseDefaultFiles` and `UseStaticFiles`.

```
Passed!  - Failed: 0, Passed: 69, Skipped: 0, Total: 69 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 96, Skipped: 0, Total: 96 - PetAdoption.Api.Tests.dll
```

Manual check: the three pages were opened in Edge with a 360 px wide screen (device emulation). None of them scrolls
sideways (page width 360, content width 360).

### Refactor
- Commit: [`afb3ff2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/afb3ff2f8dd4e94fac2b684b421cbcc98d76ceed), tag `tdd-24-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49885085574
- The animal list says "1 year old" instead of "1 years old", and a photo that cannot be loaded is hidden. No
  behaviour change in the API.

## Cycle 25: Every application status change is recorded in the history

- Card: PA-12 (requirement SR-15)
- Author: Beyza
- Date: 2026-12-16
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationHistoryTests.cs`,
  `Submitting_an_application_records_the_first_history_line_by_the_applicant`,
  `Rejection_is_recorded_with_the_manager_and_the_reason`,
  `Closing_an_application_is_recorded_with_the_system_as_actor_and_the_closure_reason`
- Who: login is simulated with `X-Role` (A-9), so the actor is a role (Applicant, Staff, Manager) or "System" for
  automatic changes (SR-15, review finding R-10).
- A scaffolding commit ([`837f0ac`](https://github.com/Silaatasli/online-pet-adoption-site/commit/837f0ac1e6c28583d8dad7bcadffe5c2812c31a7)) added an
  empty `History` list and the `StatusChange` record, so the tests compile and fail on the assertion.

### Red
- Commit: [`d1d868f`](https://github.com/Silaatasli/online-pet-adoption-site/commit/d1d868f5360375f28e2b6d673f86e654903ae346), tag `tdd-25-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49887780619
- No status change was recorded, so the history was empty.

```
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Closing_an_application_is_recorded_with_the_system_as_actor_and_the_closure_reason
  Assert.Equal() Failure: Values differ
  Expected: 4
  Actual:   0
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Rejection_is_recorded_with_the_manager_and_the_reason
  Assert.Equal() Failure: Values differ
  Expected: 3
  Actual:   0
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Submitting_an_application_records_the_first_history_line_by_the_applicant
  Assert.Single() Failure: The collection was empty
Failed!  - Failed: 3, Passed: 62, Skipped: 0, Total: 65 - PetAdoption.Domain.Tests.dll
```

### Green
- Commit: [`7958c44`](https://github.com/Silaatasli/online-pet-adoption-site/commit/7958c446708fb7ef1260182f67b5a0b4ffa14398), tag `tdd-25-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49888034925
- Every status change goes through one private `ChangeStatus` method, which writes a history line (old status, new
  status, actor, time, reason). Submit and withdraw are recorded as Applicant, approve and reject as Manager,
  On Hold, Close and return to review as System. Rejection and closure lines carry their reason.
- `StartReview()` records "Staff" for now; recording Staff or Manager from the request is the next cycle.

```
Passed!  - Failed: 0, Passed: 65, Skipped: 0, Total: 65 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 89, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

### Refactor
- Part of Green. All status changes now go through one private `ChangeStatus` method, so the history is written in
  one place and there is no duplication to remove. All tests pass.

## Cycle 26: The history records whether staff or the manager started the review

- Card: PA-12 (requirement SR-15)
- Author: Beyza
- Date: 2026-12-16
- Tests: `tests/PetAdoption.Domain.Tests/ApplicationHistoryTests.cs`,
  `Starting_a_review_records_the_role_that_started_it` (Staff, Manager),
  `Only_staff_or_the_manager_can_be_recorded_as_starting_a_review` (Applicant, System, empty)
- In cycle 25 `StartReview()` always recorded "Staff", because the tests did not check who started the review.
- The Red commit added `StartReview(string actor)` with the old behaviour (it ignored the actor and called
  `StartReview()`), so the tests compile and fail on the assertion. The Staff case passed from the start; it is not
  part of this cycle's evidence.

### Red
- Commit: [`969adad`](https://github.com/Silaatasli/online-pet-adoption-site/commit/969adadeefd874acd8391adb712d0cbc1a9193f4), tag `tdd-26-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49888107227
- The actor was ignored: a review started by the manager was recorded as Staff, and any actor was accepted.

```
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Only_staff_or_the_manager_can_be_recorded_as_starting_a_review(actor: "")
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.ArgumentException)
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Only_staff_or_the_manager_can_be_recorded_as_starting_a_review(actor: "Applicant")
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.ArgumentException)
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Only_staff_or_the_manager_can_be_recorded_as_starting_a_review(actor: "System")
  Assert.Throws() Failure: No exception was thrown
  Expected: typeof(System.ArgumentException)
Failed PetAdoption.Domain.Tests.ApplicationHistoryTests.Starting_a_review_records_the_role_that_started_it(actor: "Manager")
  Assert.Equal() Failure: Strings differ
  Expected: "Manager"
  Actual:   "Staff"
Failed!  - Failed: 4, Passed: 66, Skipped: 0, Total: 70 - PetAdoption.Domain.Tests.dll
```

### Green
- Commit: [`c9e067c`](https://github.com/Silaatasli/online-pet-adoption-site/commit/c9e067cc7c5e60ec3f1f5cd5082c4c6090f39424), tag `tdd-26-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49888170889
- `StartReview(actor)` accepts only Staff or Manager (`ArgumentException` otherwise) and writes that actor to the
  history. `POST /applications/{id}/review` passes the caller's role from `X-Role`.

```
Passed!  - Failed: 0, Passed: 70, Skipped: 0, Total: 70 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 89, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`6eff3d9`](https://github.com/Silaatasli/online-pet-adoption-site/commit/6eff3d9a7a5299bf04487fcc0dead8e4f37ab0be), tag `tdd-26-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49888234784
- Removed the old `StartReview()` without an actor, so there is one way to start a review. The tests that used it
  now call `StartReview(Actors.Staff)` (one line each in four placement test files). No behaviour change.

```
Passed!  - Failed: 0, Passed: 70, Skipped: 0, Total: 70 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 89, Skipped: 0, Total: 89 - PetAdoption.Api.Tests.dll
```

## Cycle 27: Staff and the manager see the application history

- Card: PA-12 (requirements SR-15, NFR-3)
- Author: Beyza
- Date: 2026-12-16
- Tests: `tests/PetAdoption.Api.Tests/ApplicationHistoryEndpointTests.cs`,
  `Staff_and_the_manager_see_the_whole_history_in_order` (Staff, Manager),
  `Applicants_and_volunteers_cannot_see_the_history` (no role, Applicant, Volunteer),
  `History_cannot_be_changed_or_deleted_through_the_api`, `History_of_an_unknown_application_is_not_found`
- Before this cycle the history was stored in its own table
  ([`37106c1`](https://github.com/Silaatasli/online-pet-adoption-site/commit/37106c1bd451fc4f776a6d32a61b63e418c65bc6), migration `AddApplicationHistory`).
  The first test also checks this: the review and the rejection are made through the API, then read back.
- The Red commit added the response record `StatusChangeResponse` so the tests compile.
  `History_of_an_unknown_application_is_not_found` passed from the start (no endpoint means 404); it is not part of
  this cycle's evidence.
- No CI run for Red and Green: PR #20 had a merge conflict with `main` at that time (PR #19 was merged), and GitHub
  does not run pull request checks while there is a conflict. The outputs below are from a local run. The conflict
  was solved in the next commit and CI passed again.

### Red
- Commit: [`ac06ea3`](https://github.com/Silaatasli/online-pet-adoption-site/commit/ac06ea34873f139a3c6559380bdd6fb14ef7e9cb), tag `tdd-27-red`
- CI run: none (see above), local run
- There was no history endpoint, so every request returned 404.

```
Failed PetAdoption.Api.Tests.ApplicationHistoryEndpointTests.History_cannot_be_changed_or_deleted_through_the_api
  Expected: MethodNotAllowed
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationHistoryEndpointTests.Applicants_and_volunteers_cannot_see_the_history(role: "Volunteer")
  Expected: Forbidden
  Actual:   NotFound
(same failure for no role and Applicant)
Failed PetAdoption.Api.Tests.ApplicationHistoryEndpointTests.Staff_and_the_manager_see_the_whole_history_in_order(role: "Staff")
  Expected: OK
  Actual:   NotFound
(same failure for Manager)
Failed!  - Failed: 6, Passed: 90, Skipped: 0, Total: 96 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`f26ef17`](https://github.com/Silaatasli/online-pet-adoption-site/commit/f26ef179fc5b8116b42bf99e64d6e318aa1f6b2a), tag `tdd-27-green`
- CI run: none (see above), local run
- `GET /applications/{id}/history` returns the history oldest first to staff and the manager, `403` to other roles
  and `404` for an unknown application. There is no PUT or DELETE, so those return `405`.

```
Passed!  - Failed: 0, Passed: 70, Skipped: 0, Total: 70 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 96, Skipped: 0, Total: 96 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. The endpoint has the same shape as the other read endpoints (role check, 404, response record).

## Cycle 28: Two status changes for the same application at the same moment, only one is saved

- Card: PA-33 (requirements SR-12, SR-15, NFR-3), defect D-7
- Author: Sıla
- Date: 2026-12-17
- Test: `Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved` in
  `tests/PetAdoption.Api.Tests/ApplicationConcurrencyTests.cs`
- Source: review of PR #20 (PA-12). The application had no concurrency check, so a reject and a withdraw at the same
  moment were both saved, and the history showed two conflicting lines. The same kind of defect was fixed for
  placements in D-6. The test sends two rejects and three withdraws at the same moment, like the D-6 test.
- No stub was needed: the test compiles against the existing API.

### Red
- Commit: [`e5bcbb2`](https://github.com/Silaatasli/online-pet-adoption-site/commit/e5bcbb2004f7a2ec3e387a13dcf6db541a80218b), tag `tdd-28-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49910760196
- 4 of the 5 requests were saved in CI (5 of 5 locally). The test failed in 5 of 5 local runs.

```
Failed PetAdoption.Api.Tests.ApplicationConcurrencyTests.Reject_and_withdraw_for_the_same_application_at_the_same_time_only_one_is_saved
  Assert.Single() Failure: The collection contained 4 matching items
Failed!  - Failed: 1, Passed: 103, Skipped: 0, Total: 104 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`592aa59`](https://github.com/Silaatasli/online-pet-adoption-site/commit/592aa591bdc70f3ecaed88c38367bce91ce2cfe8), tag `tdd-28-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49911251997
- The application status is a concurrency token. The second update finds the status already changed and fails, so
  the API returns `409` and its history line is not saved. Migration `MakeApplicationStatusConcurrencyToken` changes
  no table (the token is checked by EF Core). The test passed in 5 of 5 local runs.

```
Passed!  - Failed: 0, Passed: 77, Skipped: 0, Total: 77 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 104, Skipped: 0, Total: 104 - PetAdoption.Api.Tests.dll
```

Manual check on PostgreSQL (docker compose, existing data): both new migrations ran at start-up and the existing
applications were kept. Two rejects and three withdraws for the same application at the same moment, 3 runs: each
time one request got `200` and four got `409`, and the history had one decision line.

### Refactor
- Not needed. The fix is one line in the database mapping, with the same comment style as the other tokens.

Follow-up: review of PR #22 (Beyza) suggested the riskier pair, approve and reject at the same moment, because approve
also reserves the animal and creates a placement. The test
`Approve_and_reject_for_the_same_application_at_the_same_time_only_one_is_saved` was added in PR #24 (PA-19,
commit [`89554fa`](https://github.com/Silaatasli/online-pet-adoption-site/commit/89554faae23be437f1f34e6659279c571bebb084)). It uses the same concurrency token, so it
passed at once and is not a TDD cycle. To check that it can fail, the token was removed for a local run: the test
failed 3 of 3 times, and passed again with the token.

## Cycle 29: The database refuses a second open application from the same applicant

- Card: PA-19 (requirement SR-8)
- Author: Sıla
- Date: 2026-12-17
- Tests: `tests/PetAdoption.Api.Tests/OpenApplicationDatabaseRuleTests.cs` (refused for the same email and for the
  same email in another case; allowed after the earlier application is closed; allowed for another animal or email)
- Until now SR-8 was checked only in the API. The tests save applications straight through the database context, so
  only a database rule can stop the second one. The same person may type their email in a different case (A-9), so
  the rule compares a normalized email.
- No stub was needed: the tests compile against the existing code.

### Red
- Commit: [`5348fb6`](https://github.com/Silaatasli/online-pet-adoption-site/commit/5348fb6336aad256ae8772c626deafd5adbe6776), tag `tdd-29-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50070364639
- The database saved the second open application. The two "allowed" tests passed, as expected: they guard against
  a rule that is too strict.

```
Failed PetAdoption.Api.Tests.OpenApplicationDatabaseRuleTests.Database_refuses_a_second_open_application_for_the_same_animal_and_email(firstEmail: "ayse.db@example.com", secondEmail: "ayse.db@example.com")
  Assert.Throws() Failure: No exception was thrown
Failed PetAdoption.Api.Tests.OpenApplicationDatabaseRuleTests.Database_refuses_a_second_open_application_for_the_same_animal_and_email(firstEmail: "ayse.case@example.com", secondEmail: " Ayse.Case@Example.com ")
  Assert.Throws() Failure: No exception was thrown
Failed!  - Failed: 2, Passed: 106, Skipped: 0, Total: 108 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`4c61588`](https://github.com/Silaatasli/online-pet-adoption-site/commit/4c615883a68b0d8e85dfffeedd719005ad90ec64), tag `tdd-29-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50070662351
- `AdoptionApplication.ApplicantEmailKey` keeps the email without spaces and in lower case. A unique index on
  animal and email key, only for open statuses (`IX_Applications_AnimalId_ApplicantEmailKey_Open`), refuses the second
  open application. The filter is built from `AdoptionApplication.OpenStatuses`, so the two cannot drift apart.
  Migration `EnforceOneOpenApplicationPerApplicant` fills the key for existing applications before it creates the
  index.

```
Passed!  - Failed: 0, Passed: 77, Skipped: 0, Total: 77 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 108, Skipped: 0, Total: 108 - PetAdoption.Api.Tests.dll
```

### Refactor
- Commit: [`e5b7438`](https://github.com/Silaatasli/online-pet-adoption-site/commit/e5b74387987f53ad516127e59d5019958935d491), tag `tdd-29-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50070741975
- The API's open application check compares the email key, so the API and the database use the same rule. No
  behaviour change.

## Cycle 30: Parallel applications from the same applicant get 409, not a server error

- Card: PA-19 (requirement SR-8)
- Author: Sıla
- Date: 2026-12-17
- Test: `Same_applicant_applies_for_the_same_animal_several_times_at_once_only_one_is_saved` in
  `tests/PetAdoption.Api.Tests/ApplicationConcurrencyTests.cs` (5 requests at the same moment, the email in
  different cases)

### Red
- Commit: [`8668376`](https://github.com/Silaatasli/online-pet-adoption-site/commit/8668376d0e9e3c19f6e9b281f88314b1fe5edbe7), tag `tdd-30-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50070916920
- All requests passed the API check at the same moment. The index kept one application, but the error for the
  others was not handled, so the API would have answered with a server error. The test failed in 5 of 5 local runs.
  (The CI run tests the branch merged with `main`, which had 3 more tests from PA-21.)

```
Failed PetAdoption.Api.Tests.ApplicationConcurrencyTests.Same_applicant_applies_for_the_same_animal_several_times_at_once_only_one_is_saved
  Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
Failed!  - Failed: 1, Passed: 111, Skipped: 0, Total: 112 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`8cabd9b`](https://github.com/Silaatasli/online-pet-adoption-site/commit/8cabd9b8f4777f6b8a036ca27d3b3b1b29cef0e0), tag `tdd-30-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50071271003
- When saving fails on the index, the API returns `409` with the same message as the normal check. The test passed in
  5 of 5 local runs.

```
Passed!  - Failed: 0, Passed: 77, Skipped: 0, Total: 77 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 109, Skipped: 0, Total: 109 - PetAdoption.Api.Tests.dll
```

Manual check on PostgreSQL (docker compose, existing data): before the migration, no applicant had two open
applications for the same animal. The migration ran at start-up and filled the key for all 18 existing applications.
The same email in another case got `409`; after a withdrawal a new application got `201`. Five applications at the
same moment with the email in different cases, 3 runs: each time one `201` and four `409`.

### Refactor
- Commit: [`2f09fdc`](https://github.com/Silaatasli/online-pet-adoption-site/commit/2f09fdc909e5f3bee10c1754020e44c80345dd6d), tag `tdd-30-refactor`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50071356234
- The duplicate message is one constant. No behaviour change.

## Cycle 31: Only staff and the manager see the applicant's contact details

- Card: PA-32 (requirement NFR-2, from review finding R-04)
- Author: Yonca
- Date: 2026-12-18
- Tests: `tests/PetAdoption.Api.Tests/ApplicationDetailsEndpointTests.cs`,
  `Staff_and_the_manager_see_the_applicants_contact_details` (Staff, Manager),
  `Other_roles_are_refused_and_get_no_contact_details` (Volunteer, Applicant, no role)

### Red
- Commit: [`6038df1`](https://github.com/Silaatasli/online-pet-adoption-site/commit/6038df19f44e5d46b88f68c3c8810f9e26b5ecac), tag `tdd-31-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50307629074
- There was no endpoint for one application, so all 5 requests got 404 instead of 200 or 403.

```
Failed PetAdoption.Api.Tests.ApplicationDetailsEndpointTests.Other_roles_are_refused_and_get_no_contact_details(role: "Applicant")
  Expected: Forbidden
  Actual:   NotFound
Failed PetAdoption.Api.Tests.ApplicationDetailsEndpointTests.Staff_and_the_manager_see_the_applicants_contact_details(role: "Staff")
  Expected: OK
  Actual:   NotFound
Failed!  - Failed: 5, Passed: 113, Skipped: 0, Total: 118 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`1fce949`](https://github.com/Silaatasli/online-pet-adoption-site/commit/1fce949e79ccd79b3f96427a3939941e7cfc8a13), tag `tdd-31-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50308789146
- New endpoint GET /applications/{id}. Only Staff and Manager get `200` with `ApplicationDetailsResponse` (name,
  phone, email, address); other roles get `403`, an unknown ID gets `404`. `ApplicationResponse` still has no
  contact data.

```
Passed!  - Failed: 0, Passed: 77, Skipped: 0, Total: 77 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 118, Skipped: 0, Total: 118 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. The endpoint follows the same steps as the history endpoint (role check, 404, response); there is no
  duplication to remove. All tests pass.

After the cycle, two more tests were added ([`f929539`](https://github.com/Silaatasli/online-pet-adoption-site/commit/f929539c7ef0099bd54525211b957b53e37b001f)): `Unknown_application_gives_404` and
`Other_application_endpoints_do_not_return_contact_details` (submit, review, approve, reject, withdraw). They check
existing behaviour and passed on the first run, so they are not part of this cycle's evidence.

## Cycle 32: Staff and the manager see the applicant's answers

- Card: PA-37 (requirement NFR-2, UR-4, from the final client session, PA-27)
- Author: Yonca
- Date: 2026-12-27
- Test: `tests/PetAdoption.Api.Tests/ApplicationDetailsEndpointTests.cs`,
  `Staff_and_the_manager_see_the_applicants_answers` (Staff, Manager)

### Red
- Commit: [`da86e30`](https://github.com/Silaatasli/online-pet-adoption-site/commit/da86e309e62bf0dc9f6926f5ba055572681ec900), tag `tdd-32-red`
- CI run (failed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/52015481417
- GET /applications/{id} returned only the contact details, so home type, other pets, experience and reason were
  missing for both roles.

```
Failed PetAdoption.Api.Tests.ApplicationDetailsEndpointTests.Staff_and_the_manager_see_the_applicants_answers(role: "Manager")
  Expected: ["House", "None", "Had a dog before", "Lives near a park"]
  Actual:   [null, null, null, null]
Failed PetAdoption.Api.Tests.ApplicationDetailsEndpointTests.Staff_and_the_manager_see_the_applicants_answers(role: "Staff")
  Expected: ["House", "None", "Had a dog before", "Lives near a park"]
  Actual:   [null, null, null, null]
Failed!  - Failed: 2, Passed: 120, Skipped: 0, Total: 122 - PetAdoption.Api.Tests.dll
```

### Green
- Commit: [`464bbc8`](https://github.com/Silaatasli/online-pet-adoption-site/commit/464bbc8a49fcd95baed992e2e5412572eb252328), tag `tdd-32-green`
- CI run (passed): https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/52015850395
- `ApplicationDetailsResponse` now also has the home type, other pets, experience and reason. The role check did not
  change: other roles still get `403`.

```
Passed!  - Failed: 0, Passed: 77, Skipped: 0, Total: 77 - PetAdoption.Domain.Tests.dll
Passed!  - Failed: 0, Passed: 122, Skipped: 0, Total: 122 - PetAdoption.Api.Tests.dll
```

### Refactor
- Not needed. The change only adds four fields to the response; there is no duplication to remove. All tests pass.

After the cycle, the tests for refused roles (Volunteer, Applicant, no role) and for the other application endpoints
were extended to check that they do not return the applicant's answers either ([`20bd44e`](https://github.com/Silaatasli/online-pet-adoption-site/commit/20bd44e75b46e72892461a71c5bf9335d2c0d4d8)).
They check existing behaviour and passed on the first run, so they are not part of this cycle's evidence.
