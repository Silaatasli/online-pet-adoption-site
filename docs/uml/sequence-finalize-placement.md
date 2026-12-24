# Sequence diagram: finalize a placement, second placement rejected (Luna rule)

- Cards: PA-15, PA-36 (update)
- Requirements: SR-4, SR-17, SR-18, SR-19, SR-21 (proposal CR-3 and section 9), risk R7
- Code: `POST /placements/{id}/finalize` in `src/PetAdoption.Api/Placements/PlacementEndpoints.cs`,
  `Placement.MarkFinalized` in `src/PetAdoption.Domain/Placement.cs`

The manager finalizes the Pending placement of Luna after a Passed home visit. The diagram shows the normal flow and
the two ways a second finalized placement is refused
([decision 0002](../decisions/0002-second-placement-guard.md)): the domain check, and the database when two requests
save at the same moment.

```mermaid
sequenceDiagram
    actor M as Manager
    participant API as API: POST /placements/{id}/finalize
    participant D as Domain: Placement
    participant DB as Database

    M->>API: finalize placement P, X-Role: Manager
    alt role is not Manager
        API-->>M: 403 Forbidden (SR-17)
    end
    API->>DB: load placement P
    alt placement not found
        DB-->>API: none
        API-->>M: 404 Not Found
    else found
        DB-->>API: P, Luna, applications On Hold for Luna
        API->>D: P.MarkFinalized(Luna)
        alt P is not Pending, or has no Passed home visit
            D-->>API: InvalidOperationException
            API-->>M: 409 Conflict, nothing changed (SR-17, SR-21)
        else Luna is already Adopted
            D-->>API: InvalidOperationException
            API-->>M: 409 Conflict, nothing changed (SR-18)
        else allowed
            D-->>API: P Finalized, Luna Adopted (SR-4)
            API->>D: Close("Animal adopted") for each application On Hold
            D-->>API: applications Closed (SR-19)
            API->>DB: save all changes
            alt another request changed P or Luna first
                DB-->>API: refused (concurrency token or unique index)
                Note over DB: save rolled back, only one placement Finalized
                API-->>M: 409 Conflict (R7)
            else saved
                DB-->>API: ok
                API-->>M: 200 OK, placement Finalized
            end
        end
    end
```

## Notes

- "Luna is already Adopted" means another placement for Luna was finalized before. The domain test for it is TDD
  cycle 15.
- "Another request changed P or Luna first" happens when two finalize requests, or a finalize and a cancel, run at
  the same moment. The tests are in `PlacementConcurrencyTests.cs`.
- The home visit is recorded before this with `POST /placements/{id}/visit` (SR-20). The check for a Passed visit was
  added in PA-20 for CH-2 (TDD cycle 18). A Failed visit cancels the placement, so it can no longer be finalized.
