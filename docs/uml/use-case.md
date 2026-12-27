# Use case diagram

- Cards: PA-15, PA-36 (update)
- Requirements: UR-1 to UR-7, SR-1 to SR-25, NFR-2

The rectangle is the system boundary. Solid use cases are implemented on `main`; dashed ones are agreed with
the client but not built in the first version.

```mermaid
flowchart LR
    Applicant(["👤 Applicant"])
    Volunteer(["👤 Volunteer"])
    Staff(["👤 Staff"])
    Manager(["👤 Manager"])
    Vet(["👤 Veterinarian<br/>(affected, does not use the system)"])

    subgraph System["Online Pet Adoption Site"]
        direction TB
        UC1(["Browse animals<br/>SR-5"])
        UC2(["Add animal record<br/>SR-1, SR-2"])
        UC3(["Change animal availability<br/>SR-3 · not built"])
        UC4(["Submit application<br/>SR-6, SR-7, SR-8"])
        UC5(["Edit application<br/>SR-9 · not built"])
        UC6(["Withdraw application<br/>SR-10"])
        UC7(["View application status<br/>SR-23"])
        UC8(["Start review<br/>SR-11, SR-12"])
        UC9(["Add recommendation<br/>SR-11, SR-24 · not built"])
        UC10(["Approve or reject application<br/>SR-13, SR-14, SR-16"])
        UC11(["Record home visit<br/>SR-20, SR-22"])
        UC12(["Finalize or cancel placement<br/>SR-17, SR-18, SR-19, SR-21"])
        UC13(["View decision history<br/>SR-15"])
        UC14(["View placement of an application<br/>SR-16"])
        UC15(["View applicant contact details and answers<br/>NFR-2"])
    end

    Applicant --- UC1
    Applicant --- UC4
    Applicant --- UC5
    Applicant --- UC6
    Applicant --- UC7
    Volunteer --- UC1
    Staff --- UC1
    Staff --- UC2
    Staff --- UC3
    Staff --- UC8
    Staff --- UC9
    Staff --- UC11
    Staff --- UC13
    Staff --- UC14
    Staff --- UC15
    Manager --- UC1
    Manager --- UC2
    Manager --- UC3
    Manager --- UC8
    Manager --- UC10
    Manager --- UC11
    Manager --- UC12
    Manager --- UC13
    Manager --- UC14
    Manager --- UC15
    Vet -. "health info entered by staff" .- UC2

    classDef notBuilt stroke-dasharray: 5 5
    class UC3,UC5,UC9 notBuilt
```

## Notes

- Roles come from the `X-Role` header (simulated authentication, `src/PetAdoption.Api/Roles.cs`). Identity
  verification is outside the system (proposal section 5).
- The veterinarian is a stakeholder who does not use the system; staff enter the health information.
- The manager can do everything staff can do (`Roles.IsStaffOrManager`). Approve, reject, finalize and cancel are
  manager only (`Roles.IsManager`).
- Approving an application also reserves the animal, creates a Pending placement and puts the other open
  applications On Hold (SR-16). These are steps of UC10, not separate use cases.
- A Failed home visit (UC11) also cancels the placement (SR-22). The placement can be finalized (UC12) only after a
  Passed visit (SR-21, CH-2).
- Applicants can browse animals, apply and see their status on the web pages. The other use cases are available only
  through the API; staff pages are not built (NFR-5).
