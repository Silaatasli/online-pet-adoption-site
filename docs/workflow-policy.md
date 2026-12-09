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
- **Moving to Done:** the item's assignee moves it to Done after the pull request is merged.
- **WIP limit breach:** allowed only in an emergency. The breach and the reason are noted in the item comment and
  discussed at the next improvement meeting.

## Blocked work

- A blocked item keeps its column and is flagged in Jira with a comment stating the cause and who can unblock it.
- Blocked items are reviewed first at every team meeting.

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
