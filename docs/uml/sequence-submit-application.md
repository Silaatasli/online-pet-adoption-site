# Sequence diagram: submit an application

- Cards: PA-15, PA-36 (update)
- Requirements: SR-6, SR-7, SR-8 (Story B in `docs/requirements/initial-requirements.md`)
- Code: `POST /applications` in `src/PetAdoption.Api/Applications/ApplicationEndpoints.cs`

This is the normal flow, with the rejected cases as alternatives. It is implemented on `main` (PA-7, PA-19).

```mermaid
sequenceDiagram
    actor A as Applicant
    participant API as API: POST /applications
    participant D as Domain: AdoptionApplication
    participant DB as Database

    A->>API: application form (animalId, details), X-Role: Applicant
    alt role is not Applicant
        API-->>A: 403 Forbidden
    end
    API->>DB: find animal by id
    alt animal not found
        DB-->>API: none
        API-->>A: 404 Not Found
    else animal found
        DB-->>API: animal (status)
        API->>D: Submit(animalId, animalStatus, details)
        alt animal not Available, or a required field is missing
            D-->>API: exception
            API-->>A: 400 Bad Request (SR-7)
        else valid
            D-->>API: new application (Submitted)
            API->>DB: open application for this animal with the same email?
            alt open application exists
                DB-->>API: yes
                API-->>A: 409 Conflict, nothing saved (SR-8)
            else none
                DB-->>API: no
                API->>DB: save application
                alt the same applicant's other request saved first
                    DB-->>API: refused (unique index)
                    API-->>A: 409 Conflict, nothing saved (SR-8)
                else saved
                    DB-->>API: ok
                    API-->>A: 201 Created, status Submitted (SR-6)
                end
            end
        end
    end
```

## Notes

- The domain checks the rules that need only the application and the animal's status. The API checks the rule
  that needs other applications (SR-8), because the domain has no database access
  ([decision 0003](../decisions/0003-domain-layer.md)). The database also has a unique index for SR-8, which stops two
  requests that pass the API's check at the same moment (PA-19).
- Here both domain exceptions become `400 Bad Request`. The status-change endpoints map a refused change to
  `409 Conflict` instead.
- The same applicant is the same email, compared without case, until real authentication exists.
