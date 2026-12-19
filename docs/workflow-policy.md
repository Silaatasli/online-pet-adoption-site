# Kanban Workflow Policy

## Work item

A work item is a user story, task or bug in Jira (space `PA`) that one person can finish within a few days.
Larger items are split; the original goal is kept in the parent item.

There are two kinds of work items:

- **Code items** change the product (features, rules, tests, pipeline, deployment). They follow every policy below.
- **Non-code items** produce a document or a record (client sessions, requirements, models, reports). They have no
  automated tests: instead, their output file is committed on a branch and reviewed in a pull request like code.
  Items with no file output, such as a meeting, move to Done when their notes are committed.

## Workflow

The workflow starts when an item enters **Ready** and ends when it reaches **Done**.
Board columns in Jira: Backlog, Ready, In Progress, In Review, Done.

| State | Entry policy | Exit policy | WIP limit |
|-------|--------------|-------------|-----------|
| Backlog | Anyone may add an item; the backlog is kept ordered by priority | Item has a clear description and acceptance criteria | – |
| Ready | Acceptance criteria written; requirement ID linked; small enough | Someone pulls it and assigns themselves | 5 |
| In Progress | Assignee has created a branch `feature/PA-<n>-short-name` | Tests written first and passing; pull request opened | 3 (one per person) |
| In Review | Pull request open, CI running | Approved by another member and CI green | 2 |
| Done | Pull request merged | Definition of Done met | – |

- **Pull, do not push:** a member takes new work only when the WIP limit allows it. Finishing reviews comes before
  starting new work.
- **One item at a time:** a member does not pull a second item from Ready while their current item is in In Progress.
  Once its pull request is open and the item is in In Review, the member may pull the next one. Reviews still come
  before new work.
- **Moving to Done:** the person who merges the pull request moves the item to Done and adds the merge link as a
  comment on the item.
- **WIP limit breach:** allowed only in an emergency. The breach and the reason are noted in the item comment and
  discussed at the next improvement meeting.

## Blocked work

- A blocked item keeps its column and is flagged in Jira with a comment stating the cause and who can unblock it.
- An item that waits for someone outside the team (the client, the instructor) is also blocked: it is flagged, and
  the comment says who and what we are waiting for. The flag is removed when the answer comes.
- Blocked items are reviewed first at every team meeting.

## Pull requests and TDD work

- Whoever opens a pull request assigns a reviewer on it (the member who has done fewer reviews lately) and posts the
  link in the team chat. The first review is done the same day, at most within 8 hours.
- Pull requests are kept small; document pull requests are split into parts where possible. An approved pull request
  is merged soon.
- Before changing shared files (`docs/tdd-log.md`, `ApplicationEndpoints.cs`), tell the team in the chat. A conflict
  is resolved as soon as it appears: CI does not run on a pull request with conflicts.
- When an item with TDD work starts, its TDD cycle numbers are reserved in a comment on the item.
- Before pushing a Red commit, merge main into the branch, so that CI runs on the Red commit.

## Flow measures

- **Cycle time:** from the moment an item enters **In Progress** until it enters **Done**.
- **Throughput:** number of items reaching Done per week.
- **WIP:** number of items in In Progress and In Review.
- **Work item age:** days since an item entered In Progress, for items not yet Done.

Measures are reviewed weekly. At least one observed bottleneck and the action taken are recorded in
`docs/improvements.md`.

## Meetings

- **Weekly improvement meeting:** flow measures, blocked items, WIP breaches and one improvement action.
- **Client feedback session:** weekly when the client role-player is available.

## Policy history

| Date | Change | Reason |
|------|--------|--------|
| 2026-12-09 | Initial policy proposed (agreed through PA-2 pull request review) | Project start |
| 2026-12-18 | Waiting for someone outside the team counts as blocked | Improvement meeting 1: PA-11 and the A-6/A-7 cards waited for the client and were not flagged |
| 2026-12-18 | New section "Pull requests and TDD work": merge main before pushing a Red commit, reserve TDD cycle numbers on the item, tell the team before changing shared files | Improvement meeting 1, Improvement 1: a Red commit with no CI run (cycle 27) and renumbered TDD cycles (22 to 24) |
| 2026-12-18 | Reviewer assigned and link posted in the team chat; first review within 8 hours | Improvement meeting 1, Improvement 2 (PA-29): 71% of cycle time in In Review |
| 2026-12-18 | The person who merges moves the item to Done and adds the merge link | Improvement meeting 1: Done means merged; PA-12 was moved by the person who merged it |
| 2026-12-18 | A member may pull the next item once the current one is in In Review | Improvement meeting 1, decision 7: nobody sits idle while waiting for a review |
