# Risk Register

Highest risks are reviewed at each checkpoint.

Likelihood and impact: Low / Medium / High.

| ID | Risk | Owner | Likelihood | Impact | Mitigation | Status | Outcome |
|----|------|-------|------------|--------|------------|--------|---------|
| R1 | Final delivery is due on 1 January 2027; fewer than four weeks remain for the planned scope | Sıla | High | High | Keep MVP to four or five capabilities; defer optional features early | Open | v1.0.0 was released on 2026-12-28. SR-3, SR-9, SR-24 and the recommendation in SR-11 were left out on purpose (`docs/release-notes-v1.0.0.md`). Closes when the final report is delivered |
| R2 | Client role-player is not available for weekly feedback | Yonca | Medium | High | Agree on dates in week 1; log open questions and assumptions when feedback is missing | Closed | Three client sessions were held: INT-1, INT-2 and INT-3 (`docs/meetings/`) |
| R3 | TDD evidence is lost (Red commits squashed or not recorded) | Sıla | Medium | High | Keep Red commits on feature branches; tag evidence revisions; record cycles in `docs/tdd-log.md` | Closed | 32 TDD cycles are recorded in `docs/tdd-log.md`. Cycle 27 has no CI run for its Red and Green commits (D-10) |
| R4 | Uneven contribution across members | Yonca | Medium | Medium | Split work into vertical slices; everyone takes requirements, tests, code and reviews | Mitigated | Every member took code items with TDD, document items and reviews. Commit counts still differ between members |
| R5 | Team members' schedules prevent timely reviews, causing a Review bottleneck | Beyza | Medium | Medium | WIP limit on Review; reviews before new work | Occurred, mitigated | 71% of cycle time was spent in In Review (PA-18). After the policy change it was 30%, or about 52% without PA-26, and 2 of 9 pull requests still waited more than 8 hours for a first review (PA-29, `docs/improvements.md`) |
| R6 | Docker / deployment setup problems on members' machines | Sıla | Medium | Medium | Set up Docker Compose by 18 December; independent setup attempt | Occurred, closed | The image did not run on Apple silicon (D-8). Fixed in PA-35; the setup attempt in PA-26 worked on a Mac |
| R7 | Concurrent requests create two placements for one animal | Beyza | Low | High | Database constraint plus integration test for competing requests | Closed | Domain rule, unique index and concurrency tokens (ADR 0002); requests at the same time are tested in `PlacementConcurrencyTests.cs` |

## History

| Date | Change |
|------|--------|
| 2026-12-09 | Register created (PA-1) |
| 2026-12-28 | Final status and outcome of each risk after release v1.0.0 (PA-31) |
