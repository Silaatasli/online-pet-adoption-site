# TDD log

Each cycle follows Red → Green → Refactor with a separate commit for each step. Red commits are protected with a
tag (`tdd-<n>-red`) so they stay in the history even if a pull request is squashed.

Repository: https://github.com/Silaatasli/online-pet-adoption-site

## Summary

| # | Card | Rule under test | Author | Red | Green | Refactor |
|---|---|---|---|---|---|---|
| 1 | PA-6 | An animal cannot be created without a name | Sıla | `0067e79` | `a91fc43` | `1fda1e4` |
| 2 | PA-6 | A new animal starts as Available | Sıla | `7ef362b` | `c17faad` | not needed (see cycle 2) |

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
