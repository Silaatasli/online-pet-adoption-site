# Flow measurements and process improvements

This file records the flow measures from Jira, the bottlenecks we found and the improvement actions we took
(see `docs/workflow-policy.md`, section "Flow measures").

## Improvement 1 (PA-18): first flow measurement

- Period measured: 2026-12-08 (first card moved on the board) to 2026-12-17 23:55
- Source: Jira status history (changelog) of every PA card, and GitHub pull request data (opened, first review, merged)
- Measured by: Beyza
- Meeting: see `docs/meetings/2026-12-18-improvement-meeting-1.md`
- Raw data (so the numbers can be checked again even if cards move later):
  [jira-status-history.csv](evidence/PA-18/jira-status-history.csv),
  [pull-requests.csv](evidence/PA-18/pull-requests.csv)
- Jira screenshots taken on 2026-12-18 before the meeting:
  - [Board columns and the Jira status of each column](evidence/PA-18/board-columns-2026-12-18.png)
  - WIP limits on the board: [Ready max 5](evidence/PA-18/wip-limit-ready-2026-12-18.png),
    [In Progress max 3](evidence/PA-18/wip-limit-in-progress-2026-12-18.png),
    [In Review max 2](evidence/PA-18/wip-limit-in-review-2026-12-18.png)
  - Jira reports page (the board is team-managed, so there is no classic control chart):
    [cycle time chart](evidence/PA-18/cycle-time-chart-2026-12-18.png),
    [items by status, type and assignee](evidence/PA-18/overview-2026-12-18.png),
    [items done in the last 7 days](evidence/PA-18/overview-top-2026-12-18.png)

Check against Jira: the daily averages in Jira's cycle time chart match the table below (for example 2026-12-14:
Jira about 46 h, our data (91.0 h + 1.7 h) / 2 = 46.4 h; 2026-12-16: Jira about 16 h, our data 16.0 h). Jira's
"14 items done in the last 7 days" counts 2026-12-12 to 2026-12-18 and matches the same items in our data.

### Definitions used

As in the workflow policy:

- **Cycle time:** from entering In Progress to entering Done. PA-2 went from Backlog straight to In Review, so its
  cycle time starts at In Review.
- **Throughput:** items that reached Done per week.
- **WIP:** items in In Progress and In Review at the same time.
- **Work item age:** time since an item entered In Progress, for items not yet Done.

Board setup moves on 2026-12-08 before 23:00 (cards moved back and forth while the board was being created) are not
counted.

### Throughput

| Week | Items done | Items |
|------|-----------:|-------|
| 2026-12-07 to 2026-12-13 | 9 | PA-1, PA-2, PA-4, PA-5, PA-6, PA-7, PA-8, PA-13, PA-16 |
| 2026-12-14 to 2026-12-17 (Monday to Thursday) | 13 | PA-9, PA-10, PA-11, PA-12, PA-14, PA-15, PA-17, PA-19, PA-20, PA-21, PA-22, PA-33, PA-34 |

Per day: 12-09: 3, 12-10: 3, 12-11: 2, 12-12: 1, 12-13: 0, 12-14: 2, 12-15: 4, 12-16: 2, 12-17: 5.

### Cycle time (22 items done)

| | Median | Mean | 85th percentile | Max |
|---|---:|---:|---:|---:|
| Cycle time (In Progress to Done) | 1.7 h | 10.4 h | 21.2 h | 91.0 h (PA-11) |
| Time in In Progress | 0.6 h | 3.0 h | 1.5 h | 41.5 h (PA-11) |
| Time in In Review | 0.8 h | 7.4 h | 21.0 h | 49.6 h (PA-11) |

71% of the total cycle time of all items was spent in In Review.

| Item | Assignee | Cycle time | In Progress | In Review |
|------|----------|-----------:|------------:|----------:|
| PA-1 | Sıla | 22.5 h | 1.5 h | 21.0 h |
| PA-2 | Sıla | 21.2 h | – | 21.2 h |
| PA-4 | Yonca | 1.6 h | 1.1 h | 0.5 h |
| PA-5 | Yonca | 4.6 h | 0.2 h | 4.3 h |
| PA-6 | Sıla | 8.0 h | 0.6 h | 7.3 h |
| PA-7 | Beyza | 1.6 h | 0.6 h | 1.0 h |
| PA-8 | Sıla | 1.0 h | 0.2 h | 0.8 h |
| PA-9 | Sıla | 1.6 h | 1.2 h | 0.3 h |
| PA-10 | Yonca | 1.7 h | 0.9 h | 0.8 h |
| PA-11 | Beyza | 91.0 h | 41.5 h | 49.6 h |
| PA-12 | Beyza | 3.8 h | 3.0 h | 0.8 h |
| PA-13 | Sıla | 8.1 h | 0.1 h | 7.9 h |
| PA-14 | Yonca | 6.2 h | 0.1 h | 6.1 h |
| PA-15 | Beyza | 18.8 h | 10.6 h | 8.2 h |
| PA-16 | Yonca | 0.6 h | 0.1 h | 0.5 h |
| PA-17 | Yonca | 1.2 h | 0.4 h | 0.8 h |
| PA-19 | Sıla | 1.0 h | 0.7 h | 0.3 h |
| PA-20 | Sıla | 31.3 h | 1.0 h | 30.3 h |
| PA-21 | Yonca | 0.9 h | 0.3 h | 0.5 h |
| PA-22 | Sıla | 0.7 h | 0.5 h | 0.2 h |
| PA-33 | Sıla | 0.8 h | 0.7 h | 0.1 h |
| PA-34 | Yonca | 0.6 h | 0.1 h | 0.5 h |

### Pull requests (25 merged)

| | Median | Max |
|---|---:|---:|
| Opened to first review | 0.8 h | 41.1 h (#11) |
| Opened to merged | 1.3 h | 90.6 h (#11) |

Pull requests that waited more than 8 hours for a first review: #1, #2 (project start), #11 (PA-11), #18 (PA-20).

13 merge commits brought main into a feature branch before merge ("Update branch", required by branch protection).

### WIP

- Highest WIP: 3 items (PA-1, PA-2, PA-4 on 2026-12-09). Time-weighted average WIP over the period: 1.06.
- Highest In Progress: 2 (limit 3). Highest In Review: 3 (limit 2).
- **WIP limit breach:** In Review had 3 items (PA-1, PA-2, PA-4) from 2026-12-09 21:32 to 21:45. No comment was
  written on the card, as the policy asks.

### Work item age

- At the time of measurement only PA-18 is in progress (entered 2026-12-17 23:54).
- Waiting in Ready (not started): PA-23 since 2026-12-16 22:54, PA-32 since 2026-12-17 00:52.

### Blocked items

No card was flagged as blocked in Jira during the period. PA-11 waited for the client's answer on SR-12 / A-3
(client interview 2, PA-16) while it was in progress, but it was not flagged.

### Bottleneck and action

Chosen in improvement meeting 1 (2026-12-18, notes in `docs/meetings/2026-12-18-improvement-meeting-1.md`).

- **Bottleneck: pull requests that change the same files.** 13 "Update branch" merges for 25 pull requests. PA-12
  (PR #20) and PA-22 (PR #19) changed the same files (`docs/tdd-log.md`, `ApplicationEndpoints.cs`) at the same time.
  While PR #20 had conflicts, GitHub did not run CI, so the Red commit of TDD cycle 27 has only a local test output.
  TDD cycle numbers 22 to 24 were used by two cards and had to be renumbered.
- **Why this one:** it has the most concrete evidence, it directly affects our TDD evidence, and it is easy to
  measure.
- **Action:** before pushing a Red commit, merge main into the branch. When a card with TDD work starts, reserve its
  TDD cycle numbers in a Jira comment on the card. Supporting practices: small pull requests, merge soon after
  approval, tell the team before changing `docs/tdd-log.md` or `ApplicationEndpoints.cs`, resolve conflicts as soon as
  they appear. Added to `docs/workflow-policy.md`.
- **Owner:** Beyza
- **Starts on:** 2026-12-18
- **How we check the effect:**

  | Measure | Before (to 2026-12-17) | Target | After |
  |---------|-----------------------:|-------:|------:|
  | Red commits with no CI run | 1 (cycle 27) | 0 | _to be measured_ |
  | TDD cycle numbers renumbered | 3 (cycles 22 to 24) | 0 | _to be measured_ |

The other candidates: waiting in review (A) is the second improvement (PA-29, see below). Work that waits for the
client (C) is handled by a clearer blocked-work rule. The Docker Hub failure (D) goes into the defect log (PA-28).

## Improvement 2 (PA-29): waiting in review

Planned in improvement meeting 1. The measurement after the change is done in PA-29.

- **Bottleneck:** 71% of the total cycle time was spent in In Review. Four pull requests waited more than 8 h for a
  first review (#1, #2, #11, #18).
- **Action:** whoever opens a pull request assigns a reviewer on it (the member who has done fewer reviews lately) and
  posts the link in the team chat. The first review is done the same day, at most within 8 hours. Document pull
  requests are split into smaller parts where possible. Added to `docs/workflow-policy.md`.
- **Owner:** Beyza
- **Starts on:** 2026-12-18
- **Before (Improvement 1, to 2026-12-17):** median time to the first review 0.8 h; 4 of 25 pull requests waited more
  than 8 h; median time in In Review 0.8 h, 85th percentile 21.0 h; 71% of cycle time in In Review.
- **After:** _to be measured in PA-29_

## History

| Date | Change |
|------|--------|
| 2026-12-18 | First measurement (PA-18) |
| 2026-12-18 | Improvement meeting 1: bottleneck and action for Improvement 1; Improvement 2 planned |
