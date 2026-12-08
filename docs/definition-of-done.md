# Definition of Done

A work item is **Done** only when all of the following are true:

1. Its acceptance criteria are met.
2. Business rules were developed test-first (Red → Green → Refactor), and the relevant tests pass.
   For non-code items this is replaced by: the output document is committed and reviewed.
3. The pull request was reviewed and approved by another team member; review comments are resolved.
4. CI is green on the pull request.
5. Required documentation is updated (requirements status, traceability, setup guide if affected).
6. No unresolved critical defect prevents the intended use.

**Code complete is not release ready.** A release additionally requires a tagged version, a green CI run for that
revision and a successful smoke test (`GET /health`) in the test environment.

## History

| Date | Change | Reason |
|------|--------|--------|
| 2026-12-09 | Initial version proposed (agreed through PA-2 pull request review) | Project start |
