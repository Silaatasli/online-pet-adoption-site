# Use case diagram

- Card: PA-15
- Requirements: UR-1 to UR-7, SR-1 to SR-19, CH-2 (home visit, client interview 2)

The rectangle is the system boundary. Solid use cases are implemented on `main`; dashed ones are planned.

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
        UC3(["Change animal availability<br/>SR-3 · planned"])
        UC4(["Submit application<br/>SR-6, SR-7, SR-8"])
        UC5(["Edit application<br/>SR-9 · planned"])
        UC6(["Withdraw application<br/>SR-10"])
        UC7(["View application status<br/>UR-3 · planned"])
        UC8(["Start review<br/>SR-11, SR-12"])
        UC9(["Add recommendation<br/>SR-11 · planned"])
        UC10(["Approve or reject application<br/>SR-13, SR-14, SR-16"])
        UC11(["Record home visit<br/>CH-2 · planned"])
        UC12(["Finalize or cancel placement<br/>SR-17, SR-18, SR-19"])
        UC13(["View decision history<br/>SR-15 · PA-12, planned"])
        UC14(["View placement of an application<br/>SR-16"])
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
    Staff --- UC14
    Manager --- UC1
    Manager --- UC2
    Manager --- UC3
    Manager --- UC8
    Manager --- UC10
    Manager --- UC12
    Manager --- UC13
    Manager --- UC14
    Vet -. "health info entered by staff" .- UC2

    classDef planned stroke-dasharray: 5 5
    class UC3,UC5,UC7,UC9,UC11,UC13 planned
```

## Notes

- Roles come from the `X-Role` header (simulated authentication, `src/PetAdoption.Api/Roles.cs`). Identity
  verification is outside the system (proposal section 5).
- The veterinarian is a stakeholder who does not use the system; staff enter the health information.
- The manager can do everything staff can do (`Roles.IsStaffOrManager`). Approve, reject, finalize and cancel are
  manager only (`Roles.IsManager`).
- Approving an application also reserves the animal, creates a Pending placement and puts the other open
  applications On Hold (SR-16). These are steps of UC10, not separate use cases.
- Planned use cases come from agreed requirements, not from guesses about the design.
