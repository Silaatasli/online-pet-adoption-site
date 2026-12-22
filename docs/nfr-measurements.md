# NFR measurements (PA-23)

Checks of the non-functional requirements in the [SRS](requirements/srs.md), section 5.

| Requirement | Limit | Result | Met? |
|---|---|---|---|
| NFR-1 load time | 3 s (3000 ms) or less, 10 of 10 tries | slowest Load 47 ms | yes |
| NFR-2 applicant data | refused roles get 403 and no applicant data | all tests passed | yes |
| NFR-3 history is kept | no way to delete applications or history | no delete endpoint | yes, but 2 years cannot be tested |
| NFR-4 phone screen | page width 360 px or less | 360 px on all three pages | yes |
| NFR-5 staff pages on desktop | page width 1280 px or less | not measured, there are no staff pages | open |

## Conditions

- Date: 2026-12-22, 10:09 to 10:21 (Istanbul), measured by Yonca
- Computer: MacBook Air (Mac17,3), Apple M5, 16 GB memory
- Software: macOS 26.6.2, Google Chrome 159.0.8154.113, Docker Desktop 4.82.0
- System: API and PostgreSQL on the same computer with `docker compose up -d --build`, application code of `main`
  at `91f4811`
- Data: 60 animals and 30 applications, all animals Available, no photos
- Load: one user, one page at a time

To create the same data again, start from an empty database (this deletes all data in it):

```bash
docker compose down -v
docker compose up -d --build
docker compose --profile seed run --rm --entrypoint sh seed /scripts/seed-nfr.sh
```

The script ([scripts/seed-nfr.sh](../scripts/seed-nfr.sh)) prints the number of animals and the three addresses to
open.

## NFR-1: load time

Method: Chrome DevTools, Network tab, "Disable cache" on, no throttling. Each page was reloaded 10 times. "Load" is
the value in the requirement. The animal list and the status page ask the API for their data with a separate request
that "Load" does not have to wait for, so we also wrote down "Finish", the end of the last request.

Times in ms:

| Try | Animal list: Load | Animal list: Finish | Application form: Load | Application form: Finish | Status: Load | Status: Finish |
|---|---|---|---|---|---|---|
| 1 | 18 | 22 | 47 | 23 | 18 | 30 |
| 2 | 17 | 27 | 26 | 23 | 19 | 23 |
| 3 | 16 | 20 | 13 | 9 | 15 | 20 |
| 4 | 24 | 27 | 14 | 9 | 20 | 22 |
| 5 | 20 | 29 | 21 | 18 | 20 | 24 |
| 6 | 13 | 18 | 19 | 16 | 15 | 19 |
| 7 | 19 | 22 | 19 | 15 | 15 | 18 |
| 8 | 20 | 23 | 15 | 11 | 19 | 23 |
| 9 | 14 | 18 | 23 | 19 | 16 | 20 |
| 10 | 13 | 19 | 16 | 14 | 19 | 22 |
| **Slowest** | **24** | **29** | **47** | **23** | **20** | **30** |

Result: met. All 30 Load times, and all Finish times, are far below 3 s.

Screenshots of try 10: [animal list](evidence/PA-23/nfr1-animal-list.png),
[application form](evidence/PA-23/nfr1-application-form.png), [status](evidence/PA-23/nfr1-status.png).

An earlier run of the animal list was not written down, so it was repeated from the start. One screenshot of that run
showed a Finish time of 61 ms, which is also below the limit.

Limits of this measurement: the browser and the server were on the same computer, so there is no internet delay. The
test animals have no photos, and only one user was using the system. A real server with photos will be slower.

## NFR-2: applicant data only for staff and the manager

Method: automated tests, run in CI on every pull request and on `main`.

| Check | Test |
|---|---|
| Staff and the manager get the contact details | `ApplicationDetailsEndpointTests.Staff_and_the_manager_see_the_applicants_contact_details` |
| Volunteer, applicant and no role get 403 and no contact details | `ApplicationDetailsEndpointTests.Other_roles_are_refused_and_get_no_contact_details` |
| The answers of submit, review, approve, reject and withdraw have no contact details | `ApplicationDetailsEndpointTests.Other_application_endpoints_do_not_return_contact_details` |
| Volunteer, applicant and no role cannot read the history | `ApplicationHistoryEndpointTests.Applicants_and_volunteers_cannot_see_the_history` |
| The applicant's status page has no contact details | `ApplicantStatusEndpointTests.Applicant_sees_the_label_of_their_own_application_without_contact_data` |
| Another email cannot see the application's status | `ApplicantStatusEndpointTests.Someone_else_cannot_see_the_application` |

Result: met. All tests passed on `main` at `91f4811`
([CI run 50491169133](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50491169133)).
Login is simulated with the `X-Role` header (A-9), so this shows the role rules, not a real login.

## NFR-3: applications and history are kept

Method: inspection of the code at `91f4811`, plus one automated test.

- The API has only GET and POST endpoints. There is no DELETE, PUT or PATCH endpoint, and no code that deletes
  applications or history.
- `ApplicationHistoryEndpointTests.History_cannot_be_changed_or_deleted_through_the_api` checks that PUT and DELETE
  on the history are refused (405).
- Every history row has a date (`StatusChange.At`), and the first row is written when the application is sent.

Result: met for "not deleted by users". Keeping data for 2 years cannot be tested in this project. Nothing in the
system deletes old data, but backups of the database are not part of the first version.

## NFR-4: phone screen

Method: Chrome DevTools device toolbar, width 360 px. The page width was read in the Console with
`document.documentElement.scrollWidth`. A value over 360 means horizontal scrolling.

| Page | Page width | Screenshot |
|---|---|---|
| Animal list | 360 px | [nfr4-animal-list-360.png](evidence/PA-23/nfr4-animal-list-360.png) |
| Application form | 360 px | [nfr4-application-form-360.png](evidence/PA-23/nfr4-application-form-360.png) |
| Status | 360 px | [nfr4-status-360.png](evidence/PA-23/nfr4-status-360.png) |

Result: met. The error in the Console of the status screenshot is a typing mistake while entering the command, not an
error of the page. The pages were checked in Chrome's phone view, not on a real phone.

## NFR-5: staff pages on desktop

Not measured. The first version has web pages only for applicants; staff and the manager use the API. NFR-5 stays
Agreed (not built) in the SRS. Next step: tell the client at the final session (PA-27), together with the 1280 px
assumption (A-8), and measure it if staff pages are built.
