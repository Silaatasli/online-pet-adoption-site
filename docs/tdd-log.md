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
