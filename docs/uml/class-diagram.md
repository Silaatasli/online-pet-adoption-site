# Class diagram: core domain

- Cards: PA-15, PA-36 (update)
- Requirements: SR-1, SR-4, SR-6, SR-8, SR-12 to SR-23, SR-25, CH-2

The classes match `src/PetAdoption.Domain` on `main`.

```mermaid
classDiagram
    direction LR

    class Animal {
        +Guid Id
        +string Name
        +string Species
        +int Age
        +string Gender
        +string HealthStatus
        +string? PhotoUrl
        +string? Breed
        +string? Size
        +string? VaccinationInfo
        +string? Description
        +AnimalStatus Status
        +Create(...)$ Animal
        +MarkPending()
        +Release()
        +MarkAdopted()
    }

    class AnimalStatus {
        <<enumeration>>
        NotAvailable
        Available
        Pending
        Adopted
    }

    class AdoptionApplication {
        +Guid Id
        +Guid AnimalId
        +ApplicantDetails Applicant
        +ApplicationStatus Status
        +string? RejectionReason
        +string? ClosureReason
        +string ApplicantEmailKey
        +IReadOnlyList~StatusChange~ History
        +OpenStatuses$ ApplicationStatus[]
        +Submit(animalId, animalStatus, applicant)$ AdoptionApplication
        +MoveTo(target)
        +StartReview(actor)
        +Withdraw()
        +Approve()
        +Reject(reason)
        +PutOnHold()
        +Close(reason)
        +ReturnToReview()
    }

    class ApplicantDetails {
        <<record>>
        +string Name
        +string Phone
        +string Email
        +string Address
        +string HomeType
        +string OtherPets
        +string Experience
        +string Reason
    }

    class ApplicationStatus {
        <<enumeration>>
        Submitted
        UnderReview
        OnHold
        Approved
        Rejected
        Withdrawn
        Closed
    }

    class Placement {
        +Guid Id
        +Guid ApplicationId
        +Guid AnimalId
        +PlacementStatus Status
        +DateOnly? VisitDate
        +VisitResult? VisitResult
        +string? VisitNote
        +Create(application)$ Placement
        +RecordVisit(date, result, note)
        +MarkFinalized(animal)
        +Cancel()
    }

    class PlacementStatus {
        <<enumeration>>
        Pending
        Finalized
        Cancelled
    }

    class VisitResult {
        <<enumeration>>
        Passed
        Failed
    }

    class ApplicantStatus {
        <<static>>
        +LabelFor(application, placementStatus)$ string
    }

    class StatusChange {
        <<record>>
        +ApplicationStatus? From
        +ApplicationStatus To
        +string Actor
        +DateTimeOffset At
        +string? Reason
    }

    Animal "1" --> "0..*" AdoptionApplication : applied for by
    AdoptionApplication *-- "1" ApplicantDetails
    Animal ..> AnimalStatus
    AdoptionApplication ..> ApplicationStatus
    AdoptionApplication "1" --> "0..1" Placement : approved into
    Animal "1" --> "0..*" Placement : at most 1 Finalized
    Placement ..> PlacementStatus
    Placement ..> VisitResult
    ApplicantStatus ..> AdoptionApplication
    ApplicantStatus ..> PlacementStatus
    AdoptionApplication "1" *-- "0..*" StatusChange : history
```

## Notes

| Class | Status | Card | Requirements |
|---|---|---|---|
| Animal, AnimalStatus | Implemented | PA-6, PA-9 | SR-1, SR-2, SR-4, SR-5 |
| AdoptionApplication, ApplicantDetails, ApplicationStatus | Implemented | PA-7, PA-11, PA-10, PA-9, PA-19 | SR-6 to SR-8, SR-10, SR-12 to SR-14, SR-16, SR-19, SR-25 |
| Placement, PlacementStatus | Implemented | PA-9 | SR-16 to SR-18 |
| Placement (home visit), VisitResult | Implemented | PA-20 | SR-20 to SR-22, CH-2 (client interview 2, Q2) |
| ApplicantStatus | Implemented | PA-22 | SR-23 |
| StatusChange | Implemented | PA-12 | SR-15, NFR-3 |

- "At most 1 Finalized" is the rule of SR-18. It is checked in `Placement.MarkFinalized` and by a unique index in
  the database ([decision 0002](../decisions/0002-second-placement-guard.md)).
- Placement and application refer to each other and to the animal by id (`AnimalId`, `ApplicationId`), not by
  object references. The arrows show these links. An application has at most one placement (unique index on
  `ApplicationId`).
- `ApplicantDetails` is stored in the `Applications` table (EF Core owned type), not in its own table.
- `MarkPending`, `Release` and `MarkAdopted` are called only by the system around a placement (SR-4: users do not
  set Pending or Adopted by hand).
- The home visit is stored in `Placement` (`VisitDate`, `VisitResult`, `VisitNote`), not in a class of its own. A
  placement has only one visit result, and it cannot be changed (SR-20). The first version of this diagram planned a separate `HomeVisit` class.
- `ApplicantEmailKey` is the applicant's email in lower case without spaces around it. A unique index on it and
  `AnimalId` allows only one open application per applicant per animal (SR-8).
- `StatusChange` is stored in its own table (`ApplicationStatusChanges`, EF Core owned collection). Rows are only
  added, never changed or deleted (NFR-3). `Actor` is a role (Applicant, Staff, Manager) or "System", because login
  is simulated (A-9).
