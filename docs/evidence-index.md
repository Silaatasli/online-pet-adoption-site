# Evidence index

- Card: PA-30
- Release: [v1.0.0](https://github.com/Silaatasli/online-pet-adoption-site/releases/tag/v1.0.0)
  ([release notes](release-notes-v1.0.0.md))
- Source revision for final assessment: commit `79f41d8` (the merge commit tagged v1.0.0)
- Repository: https://github.com/Silaatasli/online-pet-adoption-site
- Jira project: [PA](https://petadoption-team.atlassian.net/browse/PA-1) (every change is linked to a work item; the
  key is in the branch name and the pull request title)

This page points to the evidence for each part of the project. Each linked document has its own details and history.

## 1. Requirements and change log

| What | Where |
|---|---|
| Project proposal (problem, stakeholders, first rules, Luna scenario) | [proposal.md](proposal.md) |
| First requirements and first change requests | [requirements/initial-requirements.md](requirements/initial-requirements.md) |
| SRS (UR, SR and NFR requirements, status of each one, assumptions) | [requirements/srs.md](requirements/srs.md) |
| Requirement changes (CH-1 to CH-3) and document history | [SRS section 9](requirements/srs.md#9-change-log) |
| Traceability: requirement → card → code → tests | [SRS section 7](requirements/srs.md#7-traceability) |
| Acceptance scenarios AS-1 to AS-3 and their tests | [SRS section 10](requirements/srs.md#10-acceptance-scenarios) |
| Independent review of the SRS by another team | [reviews/2026-12-srs-review.md](reviews/2026-12-srs-review.md), [report (PDF)](reviews/2026-12-srs-review-report.pdf) |
| Risk register | [risk-register.md](risk-register.md) |

## 2. Models and design

| What | Where |
|---|---|
| Architecture, endpoints and responsibilities | [architecture.md](architecture.md) |
| Use case diagram | [uml/use-case.md](uml/use-case.md) |
| Class diagram (core domain) | [uml/class-diagram.md](uml/class-diagram.md) |
| State diagram (application) | [uml/application-state.md](uml/application-state.md) |
| Sequence diagrams | [submit an application](uml/sequence-submit-application.md), [finalize a placement](uml/sequence-finalize-placement.md) |
| Design decisions | [0001 database](decisions/0001-database.md), [0002 second placement guard](decisions/0002-second-placement-guard.md), [0003 domain layer](decisions/0003-domain-layer.md) |

## 3. TDD

| What | Where |
|---|---|
| TDD log: 32 cycles with Red and Green commits, and a Refactor commit where needed. Every cycle has CI runs except cycle 27 (D-10) | [tdd-log.md](tdd-log.md) |
| Red commits kept with tags `tdd-<n>-red` | [tags](https://github.com/Silaatasli/online-pet-adoption-site/tags) |
| Tests at release | 77 domain tests and 123 API tests, all passing |

## 4. CI, deployments and rollback

| What | Where |
|---|---|
| CI pipeline (build, test, container image for amd64 and arm64) | [.github/workflows/ci.yml](../.github/workflows/ci.yml) |
| All CI runs | [Actions](https://github.com/Silaatasli/online-pet-adoption-site/actions/workflows/ci.yml) |
| Container images (tag `sha-<commit>` for each commit on main, and `latest`) | [GitHub Packages](https://github.com/Silaatasli/online-pet-adoption-site/pkgs/container/online-pet-adoption-site) |
| Deployment log, smoke test, backup, health check and logs | [deployments.md](deployments.md) |
| Rollback rehearsal (PA-25) | [deployments.md, rollback rehearsal](deployments.md#2026-12-19-rollback-rehearsal-pa-25) |
| Independent setup attempt on another computer (PA-26) | [setup-attempts.md](setup-attempts.md) |
| Release v1.0.0: commit, CI run and image | [GitHub release](https://github.com/Silaatasli/online-pet-adoption-site/releases/tag/v1.0.0) |

## 5. Quality and defects

| What | Where |
|---|---|
| Defect log (D-1 to D-12) and lessons learned | [defect-log.md](defect-log.md) |
| Fault injection exercise (PA-24) | [fault-injection.md](fault-injection.md) |
| NFR measurements (PA-23) | [nfr-measurements.md](nfr-measurements.md) |
| Definition of Done | [definition-of-done.md](definition-of-done.md) |

## 6. Process measurements and improvements

| What | Where |
|---|---|
| Kanban workflow policy (WIP limits, review rule, moving to Done) | [workflow-policy.md](workflow-policy.md) |
| Flow measurements and both improvements (PA-18, PA-29) | [improvements.md](improvements.md) |
| Raw data: Jira status history and pull requests | [PA-18](evidence/PA-18/), [PA-29](evidence/PA-29/) |
| Improvement meeting | [meetings/2026-12-18-improvement-meeting-1.md](meetings/2026-12-18-improvement-meeting-1.md) |

## 7. Client meetings and acceptance

| What | Where |
|---|---|
| Client interview 1 (first requirements) | [meetings/2026-12-09-client-interview-1.md](meetings/2026-12-09-client-interview-1.md) |
| Client interview 2 (home visit change, CH-2) | [meetings/2026-12-12-client-interview-2.md](meetings/2026-12-12-client-interview-2.md) |
| Final demo and acceptance (PA-27) | [meetings/2026-12-23-client-interview-3.md](meetings/2026-12-23-client-interview-3.md) |
| Changes asked in the final session | [PA-37](https://petadoption-team.atlassian.net/browse/PA-37) (full application for staff), [PA-38](https://petadoption-team.atlassian.net/browse/PA-38) (rejection reason, screenshots in [evidence/PA-38](evidence/PA-38/)) |

## 8. Full trace of one requirement: SR-18, the Luna rule

SR-18: an animal that already has a Finalized placement cannot get a second one, also when two finalize requests
arrive at the same time.

| Step | Evidence |
|---|---|
| Source | Client interview 1, [Placement](meetings/2026-12-09-client-interview-1.md#placement); candidate requirement CR-3 and the Luna scenario in the proposal ([sections 8 to 10](proposal.md#8-candidate-requirements)) |
| Requirement | [SR-18 in the SRS](requirements/srs.md#44-placement); its wording was made stricter after the independent review (REV-1 R-12, CH-3) |
| Design | [Decision 0002](decisions/0002-second-placement-guard.md): the check is in the domain and in the database; [sequence diagram](uml/sequence-finalize-placement.md) |
| Code | `Placement.MarkFinalized` in [src/PetAdoption.Domain/Placement.cs](../src/PetAdoption.Domain/Placement.cs); unique index for one Finalized placement per animal in [src/PetAdoption.Api/Data/PetAdoptionDbContext.cs](../src/PetAdoption.Api/Data/PetAdoptionDbContext.cs) |
| TDD | [Cycle 15](tdd-log.md#cycle-15-luna-rule-a-second-placement-cannot-be-finalized-for-an-adopted-animal) (PA-9): Red `3536541` failed in [CI](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49381703124), Green `3f5c2eb` passed in [CI](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/49382020221) |
| Tests | `PlacementTests.cs` (domain); `PlacementEndpointsTests.cs` (`Luna_a_second_placement_cannot_be_finalized_for_the_same_animal`); `PlacementConcurrencyTests.cs` (`Two_finalize_requests_at_the_same_time_leave_one_finalized_placement`); acceptance scenario AS-1 in `AcceptanceScenarioTests.cs` |
| Defect found and fixed | [D-1](defect-log.md#d-1-two-finalize-requests-for-the-same-placement-both-succeeded): two finalize requests at the same time both succeeded; fixed in PA-9 by making the placement status a concurrency token |
| Client acceptance | Final demo, step 6 ([meetings/2026-12-23-client-interview-3.md](meetings/2026-12-23-client-interview-3.md#what-was-shown)) |
| Release | Included in [v1.0.0](https://github.com/Silaatasli/online-pet-adoption-site/releases/tag/v1.0.0) |

## 9. Contributions

| What | Where |
|---|---|
| Pull requests opened by each member | [Silaatasli](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+author%3ASilaatasli), [yyonca](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+author%3Ayyonca), [beyzaucarr](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+author%3Abeyzaucarr) |
| Pull requests reviewed by each member | [Silaatasli](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+reviewed-by%3ASilaatasli), [yyonca](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+reviewed-by%3Ayyonca), [beyzaucarr](https://github.com/Silaatasli/online-pet-adoption-site/pulls?q=is%3Apr+reviewed-by%3Abeyzaucarr) |
| Commits | [Contributors](https://github.com/Silaatasli/online-pet-adoption-site/graphs/contributors), or `git shortlog -sn` in the repository |
| TDD cycles and their author | [tdd-log.md](tdd-log.md) (Author column) |
| Jira work items by assignee | [PA items ordered by assignee](https://petadoption-team.atlassian.net/issues/?jql=project%20%3D%20PA%20ORDER%20BY%20assignee) |

## 10. Gaps in the evidence

We list these so the evidence can be read correctly.

- **Merge links on Jira items.** Since improvement meeting 1 (2026-12-18), the person who merges a pull request adds
  the merge link to the Jira item. This was not done for every item at first. The missing links were added on
  2026-12-27, so their comment dates are later than the merge dates. The pull request title always has the Jira
  key.
- **Cycle 27 has no CI run for its Red and Green commits** (D-10) and **cycle numbers 22 to 24 used twice** (D-11). Both are explained in
  the defect log and led to policy changes.
- **NFR-5 is not measured,** because there are no staff pages in the first version.
