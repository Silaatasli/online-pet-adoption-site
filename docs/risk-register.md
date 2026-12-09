# Risk Register

Highest risks are reviewed at each checkpoint.

Likelihood and impact: Low / Medium / High.

| ID | Risk | Owner | Likelihood | Impact | Mitigation | Status |
|----|------|-------|------------|--------|------------|--------|
| R1 | Final delivery is due on 1 January 2027; fewer than four weeks remain for the planned scope | Sıla | High | High | Keep MVP to four or five capabilities; defer optional features early | Open |
| R2 | Client role-player is not available for weekly feedback | Yonca | Medium | High | Agree on dates in week 1; log open questions and assumptions when feedback is missing | Open |
| R3 | TDD evidence is lost (Red commits squashed or not recorded) | Sıla | Medium | High | Keep Red commits on feature branches; tag evidence revisions; record cycles in `docs/tdd-log.md` | Open |
| R4 | Uneven contribution across members | Yonca | Medium | Medium | Split work into vertical slices; everyone takes requirements, tests, code and reviews | Open |
| R5 | Team members' schedules prevent timely reviews, causing a Review bottleneck | Beyza | Medium | Medium | WIP limit on Review; reviews before new work | Open |
| R6 | Docker / deployment setup problems on members' machines | Sıla | Medium | Medium | Set up Docker Compose by 18 December; independent setup attempt | Open |
| R7 | Concurrent requests create two placements for one animal | Beyza | Low | High | Database constraint plus integration test for competing requests | Open |
