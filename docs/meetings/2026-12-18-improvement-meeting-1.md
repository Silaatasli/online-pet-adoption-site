# Improvement meeting 1

- Date: 2026-12-18
- Time and place: about 01:00, face to face
- Participants: Beyza, Sıla, Yonca
- Notes by: Beyza (Sıla and Yonca also gave their answers in writing; their points are included below)
- Card: PA-18

The measurements are in `docs/improvements.md` (Improvement 1). Everyone reads them before the meeting.

## Agenda (about 30 minutes)

1. Blocked items (5 min)
2. WIP limit breaches (5 min)
3. Flow measures (5 min)
4. Bottleneck: choose one (10 min)
5. One improvement action: owner, date, how we check it (5 min)
6. Policy change, if any (included in 5)

## 1. Blocked items

Data: no card was flagged in Jira. PA-11 waited about 2 days for the client's answer on SR-12 (A-3) and was not
flagged.

Questions:
- Were there other items that waited for someone and were not flagged?
- Do we keep the rule "flag in Jira + comment with the cause and who can unblock it", or change it?

Notes:
- Beyza (PA-11): did not think that waiting for the client's answer counted as blocked.
- Yonca: also waited for the client's answer on A-6 and A-7 and did not flag the cards, for the same reason.
- We keep the rule and make it clear: a card that waits for someone outside the team (client, instructor) is flagged
  as blocked. The comment says who and what we are waiting for. The flag is removed when the answer comes.

## 2. WIP limit breaches

Data: In Review had 3 items (limit 2) on 2026-12-09 for 13 minutes (PA-1, PA-2, PA-4). No comment on the card.

Questions:
- Was this an emergency, or did we not notice the limit?
- Is the In Review limit of 2 right for a team of three, or should it change?

Notes:
- It was not on purpose and it was not an emergency. Nobody noticed it: the board was new and it lasted 13 minutes.
- The In Review limit stays at 2. With three people everyone could have a pull request open at the same time, but the
  limit pushes us to finish reviews first. If we must go over it, we write the reason on the card (as the policy
  already says).

## 3. Flow measures

Data (details in `docs/improvements.md`):
- Throughput: 9 items in week 1, 13 items in week 2 (Monday to Thursday).
- Cycle time: median 1.7 h, 85th percentile 21.2 h, max 91.0 h (PA-11).
- 71% of all cycle time was spent in In Review.
- Time in In Progress: median 0.6 h.
- Pull requests: median 0.8 h to the first review. Four waited more than 8 h: #1, #2, #11, #18.
- 13 "Update branch" merges for 25 pull requests.

Questions:
- Does the board show when work really starts? (Median 0.6 h in In Progress is short. Do we move the card when we
  start, or when the work is almost ready?) If not, our cycle time is mostly review time.
- Why did #11 (PA-11) and #18 (PA-20) wait more than a day for a first review?

Notes:
- Short time in In Progress: Beyza moved PA-12 early (card moved at 20:14, first commit at 22:15). Yonca usually moved
  the card when she started, but on document cards most of the work happened in the pull request, so the time added
  up in In Review. So the short In Progress time is not mainly cards moved late.
- #11 (PA-11, reviewer Yonca): a weekend and the client meeting on 2026-12-12 came in between. The answer on A-3 came
  in that meeting, and Yonca did not want to approve before it. She approved on 2026-12-14. If the card had been
  flagged as blocked, the wait would have been visible on the board.
- #18 (PA-20, Sıla): the wait did not stop Sıla, she worked on other cards. But the card stayed about 30 h in In
  Review, which made the cycle time longer.
- #1 and #2: project start. Everyone was still setting up and we had no habit of assigning reviewers yet.
- Document cards take longer: document pull requests are long, CI does not check them, so the reviewer has to read
  everything, and they depended on the client's answers. Smaller pull requests (for example the SRS section by
  section) would be reviewed faster.
- Review distribution: Yonca had fewer approvals (6) than the others. It was not planned: most of her cards were
  documents and she was added as a reviewer on fewer code pull requests.
- Workload: Sıla finished 10 cards. Card count does not show the amount of work: setup, CI and the backend core were
  with her at the start. The remaining work looks balanced (see "Next work" below).

## 4. Bottleneck candidates

Choose one. The data is above and in `docs/improvements.md`.

| # | Candidate | Evidence |
|---|-----------|----------|
| A | Waiting in review | 71% of cycle time in In Review; #11 and #18 waited more than a day for a first review |
| B | Pull requests that change the same files | 13 "Update branch" merges. PA-12 had real conflicts with PA-22 (`docs/tdd-log.md`, `ApplicationEndpoints.cs`). While PR #20 had conflicts, CI did not run, so the Red commit of TDD cycle 27 has no CI run. TDD cycle numbers 22 to 24 were used twice and had to be renumbered |
| C | Work that waits for the client is not visible | PA-11 waited for the client (A-3) and was not flagged |
| D | CI failure from an outside service | Docker Hub rate limit (429) made the docker-image job fail on main and on PR #20 |
| E | Board does not match real work | Median 0.6 h in In Progress |

Notes (which one and why):
- **The team chose B.** It has the most concrete evidence (13 "Update branch" merges, a real conflict, a Red commit
  with no CI run, renumbered TDD cycles), it directly affects our TDD evidence, and it is easy to measure.
- Beyza (PA-12): PA-12 touched the same files as PA-22. While the pull request had conflicts, GitHub did not run CI,
  so the Red commit of cycle 27 has only a local test output. Merging main into the branch before pushing the Red
  commit would have avoided this. The renumbering of cycles 22 to 24 has the same root: parallel work on shared files
  (`docs/tdd-log.md`).
- Sıla: keep the "branch must be up to date" rule. It makes CI run on the latest main, and main has never been broken
  because of it. To have fewer conflicts: keep pull requests small, merge soon after approval, say so in the team chat
  before changing shared files (`docs/tdd-log.md`, `ApplicationEndpoints.cs`), and resolve a conflict as soon as it
  appears, because CI does not run while a pull request has conflicts. TDD cycle numbers are reserved when a card
  starts; giving numbers at merge time would cause the same clash again. This was already done for PA-32 (start from
  31).
- A (waiting in review) is measured later as the second improvement (PA-29), proposed by Yonca. Sıla proposed the
  review rule for it (see section 6).
- C is solved by the policy clarification in section 1. E: see the notes in section 3.
- D (Docker Hub 429) goes into the defect log (PA-28). The docker-image job is not a required check, so it does not
  block merges. The error comes from the outside service and passed by itself the next day. If it happens again, we
  add a Docker Hub login to CI (needs a token secret), which raises the limit (Sıla).

## 5. Improvement action

- Action: before pushing a Red commit, merge main into the branch. When a card with TDD work starts, reserve its TDD
  cycle numbers in a Jira comment on the card (for example "TDD cycles 31 to 33 are used in this card").
  Supporting practices: small pull requests, merge soon after approval, tell the team in the chat before changing
  `docs/tdd-log.md` or `ApplicationEndpoints.cs`, resolve conflicts as soon as they appear.
- Owner: Beyza
- Starts on: 2026-12-18
- How we check the effect (measure before and after): in the TDD cycles after this date, count Red commits with no CI
  run and TDD cycle numbers that had to be renumbered. Before: 1 Red commit with no CI run (cycle 27), 3 renumbered
  cycle numbers (22 to 24). Target after: 0 and 0.

## 6. Policy change

- Change to `docs/workflow-policy.md`:
  - Blocked work: a card that waits for someone outside the team (client, instructor) is flagged as blocked; the
    comment says who and what we are waiting for; the flag is removed when the answer comes.
  - TDD work: merge main into the branch before pushing a Red commit; reserve the TDD cycle numbers in a card comment
    when the card starts.
  - Moving to Done: the person who merges the pull request moves the card to Done and adds the merge link as a comment
    on the card (proposed by Sıla: Done means merged). Before, the assignee moved the card.
  - Review (second improvement, PA-29): whoever opens a pull request assigns a reviewer on the pull request (the member
    who has done fewer reviews lately) and posts the link in the team chat. The first review is done the same day, at
    most within 8 hours.
- Added to the policy history table: yes

## Decisions

1. Bottleneck: B (pull requests that change the same files). Action, owner and measurement in section 5.
2. The four policy changes in section 6 apply from 2026-12-18.
3. The In Review WIP limit stays at 2. A breach is written on the card with the reason.
4. The second improvement (PA-29) is A, waiting in review. The review rule starts on 2026-12-18; the "before" values
   are the ones in `docs/improvements.md` (Improvement 1). Owner: Beyza.
5. Docker Hub 429 and the CI that did not run on the conflicting PR #20 go into the defect log (PA-28). If the 429
   happens again, Sıla adds a Docker Hub login to CI.
6. Document pull requests are split into smaller parts where possible (for example the SRS section by section).
7. Nobody pulls a second card from Ready while their current card is still in In Progress (In Progress limit: one
   per person). Once the pull request is open and the card is in In Review, the member may pull the next card, so
   nobody sits idle while waiting for a review. Reviews still come before new work.
8. PA-32 is done before PA-23: PA-32 is a code card and changes NFR-2 in the SRS; PA-23 (measurements) makes more
   sense after that.
9. PR #26 (arm64 image) was not the independent setup attempt itself (PA-26) but a separate task that makes the
   attempt possible, so it gets its own card, and the pull request title uses the new card key.

## Next work

| Member | Now | Next |
|--------|-----|------|
| Sıla | – | PA-25, then PA-30 (release v1.0), PA-31 (final report) |
| Beyza | PA-18 (meeting notes and `docs/improvements.md`) | PA-28 (defect log), then PA-24 (fault injection), PA-29 (second improvement) |
| Yonca | PA-32 (TDD from cycle 31) | PA-26 (setup on a Mac, after the CI work), PA-23 (NFR measurements), PA-27 (last client session) |

## Follow-up (after the meeting)

- 2026-12-18: decision 9 done: the card PA-35 was opened, PR #26 was renamed to PA-35 and merged.
- 2026-12-18: PA-32 (PR #27) merged, as agreed before PA-23.

## Open questions

- None.
