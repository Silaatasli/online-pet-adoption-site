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

  | Measure | Before (cycles 1 to 30, to 2026-12-17) | Target | After (cycle 31, from 2026-12-18) |
  |---------|-----------------------:|-------:|------:|
  | Red commits with no CI run | 1 (cycle 27) | 0 | 0 of 1 |
  | TDD cycle numbers renumbered | 3 (cycles 22 to 24) | 0 | 0 of 1 |

- **Result (measured in PA-29, 2026-12-22):** the rule starts on 2026-12-18, the day of the meeting (about 01:00),
  the same start as Improvement 2. One TDD cycle was done after the meeting: cycle 31 (PA-32, Yonca, 2026-12-18,
  16:36 to 17:46). Its Red commit (`6038df1`) is based on the latest main at that time, CI ran on both Red and Green
  (runs 50307629074 failed, 50308789146 passed), and the number 31 was used by one card only. So both measures reached
  the target. Two limits: the number 31 was not reserved in a comment on the card, so that part of the rule was not
  followed; and one cycle is a very small sample, so this shows the rule can work, not that the problem is solved.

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
- **Applied:** the pull request link was posted in the team chat (checked by the team). The reviewer rule was not
  fully followed: in pull requests #27 to #35, Sıla did the first review of 6, Yonca of 3 and Beyza of none. Beyza
  was asked on one of the 5 pull requests opened by the others (#27, together with Sıla, who reviewed it first). On
  #32, #34 and #35 Sıla was chosen, although Beyza had done fewer reviews by then.

### After (measured in PA-29)

- Period: pull requests opened from 2026-12-18 to 2026-12-22 (#27 to #35, all merged); Jira items that entered
  In Review from 2026-12-18 (PA-35, PA-32, PA-18, PA-28, PA-24, PA-25, PA-26, PA-23).
- Same measurement as Improvement 1: first review = first review by another member on GitHub; time in In Review =
  from entering In Review to entering Done in Jira.
- The after period starts on 2026-12-18, the day of the meeting: the team used the review rule from the meeting on,
  before it was written in the policy (PR #28, merged 2026-12-19).
- PR #26 was opened before the rule (2026-12-17) and reviewed after it (22.9 h), so it is in neither group.
- 85th percentile: nearest-rank method (the value at position ⌈0.85 × n⌉ in the sorted list), for both periods and
  for the Jira times in Improvement 1.
- Measured by: Beyza
- Raw data: [pull-requests.csv](evidence/PA-29/pull-requests.csv),
  [jira-status-history.csv](evidence/PA-29/jira-status-history.csv)

| Measure | Before (to 2026-12-17) | After (from 2026-12-18) |
|---------|-----------------------:|------------------------:|
| Pull requests | 25 | 9 |
| Time to the first review, median | 0.8 h | 1.2 h |
| Time to the first review, 85th percentile | 21.1 h | 17.5 h |
| First review after more than 8 h | 4 of 25 (#1, #2, #11, #18) | 2 of 9 (#28, #33) |
| Items in In Review (Jira) | 22 | 8 |
| Time in In Review, median | 0.8 h | 0.5 h |
| Time in In Review, 85th percentile | 21.0 h | 11.1 h |
| Share of cycle time in In Review | 71% | 30% |

- **Result:** partly better. Time in In Review went down (median 0.8 h to 0.5 h, share of cycle time 71% to 30%). The
  time to the first review is mixed: the 85th percentile went down a little (21.1 h to 17.5 h), but the median went up
  (0.8 h to 1.2 h) and the share of pull requests that waited more than 8 hours did not go down (4 of 25 to 2 of 9).
  The sample after the change is small (9 pull requests).
- Most of the drop from 71% to 30% comes from PA-26, which spent about 65 h in In Progress and only 11.1 h in In
  Review. Without PA-26 the share is about 52%, so the review share went down less than the 30% suggests.
- The 85th percentile of the time to the first review depends on the method: with nearest-rank it goes down (21.1 h
  to 17.5 h), with linear interpolation (Excel PERCENTILE.INC) it goes up (13.0 h to 15.3 h). With 9 pull requests
  this value is not reliable, so the result above does not depend on it.
- **Further analysis of the two waits over 8 h:**
  - #28 was opened on Friday 2026-12-18 at 21:45 and got its first review on Saturday at 15:18 (17.5 h).
  - #33 was opened on Saturday 2026-12-19 at 17:21 and got its first review on Tuesday 2026-12-22 at 08:44 (63.4 h).
  - Both waits started at night or at the weekend. If the clock started at 09:00 the next day for a pull request
    opened after 21:00 and weekends were not counted, #28 would be within 8 h. #33 was opened at 17:21, so the 09:00
    rule does not apply to it; only the weekend is left out, and it would still wait about 32.7 h (from Monday
    2026-12-21 00:00). The result would then be 1 of 9.
- Other observation: #34 and #35 were merged about 4.5 h after they were approved. This is not review waiting, but it
  adds to the cycle time.
- **Decision:** the team keeps the rule as it is because the project is ending (team chat, 2026-12-22).

### Lesson and proposal

If the project went on, we would change the rule to: "for a pull request opened after 21:00, the 8 hours start at
09:00 the next day; weekends are not counted". With such a rule the numbers would show the real waiting during
working time, and #33 would still show a pull request that waited a whole working day.

## History

| Date | Change |
|------|--------|
| 2026-12-18 | First measurement (PA-18) |
| 2026-12-18 | Improvement meeting 1: bottleneck and action for Improvement 1; Improvement 2 planned |
| 2026-12-22 | After measurement for Improvements 1 and 2 (PA-29) |
