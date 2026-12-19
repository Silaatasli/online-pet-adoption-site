# Fault Injection Exercise

Work item: PA-24. Date: 2026-12-19. Pull request: [#30](https://github.com/Silaatasli/online-pet-adoption-site/pull/30).

We broke one core business rule on purpose to check that the automated tests catch it.

## The rule and the fault

- **Rule:** an animal can have only one finalized placement (the "Luna rule", SR-18, CR-3).
- **Fault:** the check for an already adopted animal was removed from `Placement.MarkFinalized`
  (`src/PetAdoption.Domain/Placement.cs`).

## Evidence

| Step | Commit | CI run | Domain tests | API tests |
|------|--------|--------|--------------|-----------|
| Rule broken | `0a0faaa` | [50481085573](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50481085573), failed | 1 failed, 76 passed | 120 passed |
| Rule restored | `ff28df0` | [50481203323](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50481203323), passed | 77 passed | 120 passed |

The fault was caught by one test,
`PlacementTests.Second_placement_cannot_be_finalized_for_an_animal_that_is_already_adopted`:

```
Assert.Throws() Failure: No exception was thrown
Expected: typeof(System.InvalidOperationException)
```

In the failed run the `docker-image` job was skipped, so no container image was built from the broken code.

## What we learned

- The API test `Luna_a_second_placement_cannot_be_finalized_for_the_same_animal` still passed with the fault. The
  unique index `IX_Placements_AnimalId_Finalized` rejected the second finalized placement, and the API still
  answered 409 Conflict. The rule is protected in two places: the domain check and the database
  ([decision 0002](decisions/0002-second-placement-guard.md)).
- For this reason the API tests alone would not have shown that the domain check was missing. The domain test is
  needed.
- A test caught the fault, so no new test was added.
