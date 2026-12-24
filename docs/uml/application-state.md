# State diagram: adoption application

- Cards: PA-15, PA-36 (update)
- Requirements: SR-6, SR-10, SR-11, SR-12 (confirmed in client interview 2, Q3), SR-13, SR-14, SR-16, SR-19, SR-22, SR-25
- Code: `AdoptionApplication.AllowedTransitions` in `src/PetAdoption.Domain/AdoptionApplication.cs`

```mermaid
stateDiagram-v2
    [*] --> Submitted : applicant submits (animal Available)

    Submitted --> UnderReview : staff start review
    Submitted --> Withdrawn : applicant withdraws
    Submitted --> OnHold : another application for the animal is approved (A-7)

    UnderReview --> Approved : manager approves
    UnderReview --> Rejected : manager rejects [reason]
    UnderReview --> OnHold : another application for the animal is approved
    UnderReview --> Withdrawn : applicant withdraws

    OnHold --> UnderReview : placement cancelled
    OnHold --> Rejected : manager rejects [reason]
    OnHold --> Closed : placement finalized ("Animal adopted")
    OnHold --> Withdrawn : applicant withdraws

    Approved --> Closed : placement cancelled ("Placement cancelled", A-6)

    Approved --> [*]
    Rejected --> [*]
    Withdrawn --> [*]
    Closed --> [*]
```

## Notes

- Any change not drawn here is rejected and the status stays the same (SR-12). The API answers `409 Conflict`.
- Rejected, Withdrawn and Closed are final. Approved is final unless its placement is cancelled.
- `Submitted`, `UnderReview` and `OnHold` are the open statuses (`AdoptionApplication.OpenStatuses`). An applicant
  can have only one open application per animal (SR-8).
- Who triggers each change:

  | Change | Trigger | Endpoint |
  |---|---|---|
  | Submitted → Under Review | Staff or manager (`StartReview`, only from Submitted) | `POST /applications/{id}/review` |
  | → Approved, → Rejected | Manager only (SR-13); reject needs a reason (SR-14) | `POST /applications/{id}/approve`, `/reject` |
  | → Withdrawn | Applicant, same email | `POST /applications/{id}/withdraw` |
  | → On Hold | System, when another application for the animal is approved (SR-16) | `/approve` |
  | On Hold → Closed | System, when the placement is finalized (SR-19) | `POST /placements/{id}/finalize` |
  | On Hold → Under Review, Approved → Closed | System, when the placement is cancelled by the manager or by a Failed home visit (SR-22, SR-25) | `POST /placements/{id}/cancel`, `/visit` |

- `Submitted → On Hold` (A-7) and `Approved → Closed` (A-6) were added in PA-9 as assumptions. The client
  confirmed both in Yonca's follow-up talk with Asude (online, 2026-12-14). Both are in the
  SRS (SR-12, SR-16 and SR-25).
