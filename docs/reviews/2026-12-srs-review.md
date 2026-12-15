# Independent SRS review

- Card: PA-17
- Document reviewed: [docs/requirements/srs.md](../requirements/srs.md), version 1.0 (commit `aa5607c`)
- Reviewers: Cemil, Okay, Göktuğ (another team in the course)
- Review type: written review, sent back as a PDF report ([original report](2026-12-srs-review-report.pdf))
- Deadline given to the reviewers: 2026-12-16
- Report received: 2026-12-15
- Our team: Yonca, Sıla, Beyza
- Notes by: Yonca

The reviewers are not part of our team and did not take part in writing the SRS. They checked validity,
consistency, completeness, realism, verifiability, comprehensibility and traceability.

## Reviewers' summary

The reviewers found the SRS well organized and named the traceability table and the decision tables as strong
points. They named three main issues: the applicant status labels (SR-23), the missing placement transition table,
and applicant identity and login. They found 20 issues: 6 completeness, 4 consistency, 3 verifiability,
3 comprehensibility, 2 traceability, 1 realism and 1 validity (by main criterion).

## Findings

The findings are copied from the report. The IDs are the reviewers' own.

| ID | Section or requirement | Criterion | Issue | Suggestion | Found by |
|---|---|---|---|---|---|
| R-01 | SR-23, SR-25 | Consistency | The label for every Closed application is "Closed: animal adopted". But SR-25 also closes the approved application with reason "Placement cancelled" (e.g. after a failed visit, SR-22). That applicant would see a wrong message. | Show the close reason in the label, e.g. "Closed: placement cancelled". | Cemil |
| R-02 | 6.2, SR-17 | Completeness | The project brief requires explicitly defined placement transitions, but only applications have a transition table. Placement statuses (Pending, Finalized, Cancelled) have no table. | Add a placement status transition table like the one for SR-12. | Okay |
| R-03 | 2, SR-6, SR-8, NFR-2 | Completeness | No requirement says how users log in or how an applicant is identified. The form spec uses "same email" for SR-8, but the 403 "Not an applicant" and the "owner" in NFR-2 suggest user accounts. | Add a requirement for login/roles and define applicant identity (account or email). | Göktuğ |
| R-04 | NFR-2, 7 | Consistency, Traceability | NFR-2 says contact data is returned to staff and the manager, but the traceability table says ApplicationResponse has no contact data. Staff could not contact the applicant for the home visit (SR-20). The listed tests also do not match the measurement (one test per role per endpoint; volunteer and anonymous are not tested). | Return contact data to staff/manager and add the missing role tests. | Cemil |
| R-05 | SR-10, 6.2 | Completeness | An Approved application cannot be withdrawn, and there is no flow for an applicant who changes their mind before the home visit. INT-1 said withdrawal is possible "before the final decision". | Define it: the manager cancels the placement, or Approved → Withdrawn is allowed and triggers SR-25. | Okay |
| R-06 | SR-3 | Completeness | Not defined what happens if an animal becomes sick while it is Pending or has open applications. SR-3 only covers Available ↔ Not Available. | State if this is allowed and what happens to open applications and the placement. | Göktuğ |
| R-07 | SR-13, SR-16 | Completeness | No rule refuses approval when the animal already has a Pending placement. Today this is only guaranteed indirectly (others go On Hold). Two approvals at the same time could create two Pending placements. | Add an explicit rule and a concurrency test, as for SR-18. | Cemil |
| R-08 | SR-20 | Completeness | Not defined whether more than one visit can be recorded for a placement, or whether a result can be changed. INT-2 said a Failed result cannot become Passed. | Allow one visit result per placement, or define the change rules. | Okay |
| R-09 | SR-19, 6.1, 6.2 | Consistency | SR-19 says "close the other applications", the spec and decision table say "the On Hold applications". The final status of the approved application after finalizing is not stated (does it stay Approved?). | Use the same wording and state the final status of the approved application. | Göktuğ |
| R-10 | SR-15 | Verifiability | Requires a reason for every status change, but many changes have no reason (e.g. Start review) and system changes have no user. | List which changes need a reason; record "System" as the actor for automatic changes. | Cemil |
| R-11 | NFR-1 | Verifiability | "Test environment" (local or hosted, network) and "load" (first response or fully rendered) are not defined, so results can differ between testers. | Define the environment and the measurement point (e.g. browser DevTools "Load" time). | Okay |
| R-12 | SR-18 | Verifiability | The same-time (concurrency) requirement is only in the rationale, but it is tested by PlacementConcurrencyTests. | Move it into the statement. | Göktuğ |
| R-13 | 9 (CH-2) | Traceability | CH-2 lists SR-18 as affected, but SR-18 is still version 0.1 and unchanged. UR-6 was changed by CH-2 (v0.3) but shows version 1.0. | Make the change log and version fields agree. | Cemil |
| R-14 | SR-11, SR-24 | Traceability, Realism | The staff recommendation has no card and is not built; SR-24 depends on it. With the 1 January deadline, it is unclear if it will be done. | Create a card, or lower the priority and say so. | Okay |
| R-15 | 6.2, 7 | Comprehensibility | "Luna rule" is an internal name that outside readers will not understand. | Use "one finalized placement per animal rule" or explain the name once. | Göktuğ |
| R-16 | 8, SR-5, SR-12 | Comprehensibility, Traceability | A-1 to A-7 are defined only in another document. SR-5's rationale depends on A-5, which is still open. | Copy the assumptions into this SRS and mark requirements that depend on open ones. | Cemil |
| R-17 | 1, UR-6, SR-17 | Comprehensibility | The status "Changed (CH-2)" mixes change history with build progress. A reader cannot see that SR-17 is partly built (visit check missing). | Keep build status in Status; show the change in Version / change log. | Okay |
| R-18 | SR-25, 6.2 | Consistency | Applications that went On Hold directly from Submitted (A-7) go to Under Review when a placement is cancelled, so they skip the staff "start review" step. | Confirm this is intended, or return them to their previous status. | Göktuğ |
| R-19 | 4.4, 5, 7 | Realism | Several Must (SR-20 to SR-22) and Should (SR-15, SR-23, NFR measurements) requirements are not built, with about two weeks left. | Add a short delivery plan or move some Should items to a later version. | Okay |
| R-20 | NFR-3 | Validity | Only a minimum retention time is set. Applicant data is personal data (KVKK); it is unclear what happens after 2 years. | Add a maximum retention time or anonymization, or list it as out of scope. | Cemil |

## Decisions

Accepted = we change the SRS. Rejected = no change, with the reason. Deferred = kept as an open point, a client
question or a new card.

Decisions made on 2026-12-15. R-14 and R-19 wait for the next team meeting.

| ID | Decision | Reason | Change |
|---|---|---|---|
| R-01 | Accepted | Correct. A cancelled placement closes the approved application with a different reason. | SR-23: Closed shows the closure reason, "Closed: animal adopted" or "Closed: placement cancelled". |
| R-02 | Accepted | Placement statuses also need fixed rules. | New placement transition table in 6.2: Pending to Finalized or Cancelled; no change from Finalized or Cancelled. |
| R-03 | Accepted | Login is simulated in this version: the role comes from the `X-Role` header (`Api/Roles.cs`) and the applicant is identified by email. | New assumption A-9 and a note in section 2. Real login stays out of scope. |
| R-04 | Accepted in part | Correct, no contact data is returned today and the role tests are incomplete. | NFR-2 traceability updated. Returning contact data and the missing role tests go to a new code card. |
| R-05 | Deferred | The client said "before the final decision". It is not clear if approval or finalizing is the final decision. | Open question for the next client session. Until then the manager cancels the placement. |
| R-06 | Deferred | Not discussed with the client. | Open question for the next client session. |
| R-07 | Accepted | Approval already fails when the animal is not Available (`Animal.MarkPending`), and `Two_approvals_for_the_same_animal_at_the_same_time_only_one_succeeds` in `ApiTests/PlacementConcurrencyTests.cs` (PR #14) tests two approvals at the same time. The rule was not written in the SRS. | SR-16 states the rule. |
| R-08 | Accepted | One result per placement keeps the flow simple, and a Failed visit cancels the placement anyway. Our INT-2 notes do not say that a Failed result cannot become Passed. | SR-20: one visit result per placement; it cannot be changed. |
| R-09 | Accepted | The wording differs. | SR-19 says "the On Hold applications". The approved application stays Approved after finalizing. |
| R-10 | Accepted | Not every change has a reason. | SR-15: reason required for reject, close and cancel; actor "System" for automatic changes. |
| R-11 | Accepted | The measurement must be repeatable. | NFR-1: local environment and browser DevTools "Load" time, details agreed with the PA-23 owner. |
| R-12 | Accepted | The rule is tested, so it belongs in the statement. | SR-18 statement includes requests at the same time. |
| R-13 | Accepted | The change log and versions disagree. | SR-18 removed from CH-2 affected list. UR-6 version set to 0.3. |
| R-14 | Deferred | The team decides whether to build the recommendation. | Team decision: a new card, or SR-24 and the recommendation part of SR-11 move to Could. |
| R-15 | Accepted | Outside readers do not know the name. | "Luna rule" explained once (one finalized placement per animal). |
| R-16 | Accepted | The SRS should stand on its own. | A-1 to A-7 copied into section 8. SR-5 marked as depending on open A-5. |
| R-17 | Accepted | Status should only show build progress. | UR-6 and SR-17 Status set to Partly done; the change is shown in Version and the change log. |
| R-18 | Rejected | Intended. The client confirmed in INT-2 Q1 that On Hold applications go back to Under Review. Staff still review them there. | None. |
| R-19 | Deferred | Moving requirements is a team decision. | Discussed at the next team meeting; the result is recorded here. |
| R-20 | Accepted | A valid point about personal data. | Maximum retention and anonymization listed as out of scope for the first version. |

## Summary

- 20 findings: 14 accepted, 1 accepted in part, 1 rejected, 4 deferred.
- The accepted changes are in SRS version 1.1 and recorded as CH-3 in the SRS change log.
- R-05 and R-06 are listed as open questions for the next client session (SRS section 8).
- New code card needed only for R-04: contact data for staff and the manager and the missing role tests.
- R-14 and R-19 are decided at the next team meeting. The result is added here.
