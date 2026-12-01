# 05 — eLMS UAT Findings Register

**Status:** Open working register; source audit was not runtime validation.  
**Audit source:** Freebuff read-only source audit supplied after PR #118 merge.  
**Critical limitation:** The original D/R/U finding register was not available to Freebuff. D3–D13, R1–R11 and U1–U6 are reconstructed labels and may not map one-to-one to an earlier register.

## 1. Accepted fixes

| ID | Finding | Status | Evidence |
|---|---|---|---|
| D1 | Reflected XSS in admin message query-string output | Accepted / resolved | `Server.HtmlEncode(Request.QueryString["msg"])` in `lms_admin.aspx.cs` and `lms_assign.aspx.cs`; PR #118 |
| D2 | Cross-course assignment-rule child mutation when parent update affects zero rows | Accepted / resolved | `SaveRule` checks parent UPDATE row count and returns before child mutations; transaction remains uncommitted and is rolled back on disposal; PR #118 |

PR #118:
- Accepted remediation commit: `cc05fc0d7955ff005c0cba99883c271c680a04af`
- Merge commit: `f9bf42c59aa8d56bd518d8276c92298af4d2a36e`
- Final acceptance: PASS (as recorded in project context).

## 2. Highest-priority active hardening candidates

These are ChatGPT-adjudicated priorities from the source audit, not yet implementation approvals for every remediation detail.

| ID | Finding | Proposed priority | Current evidence / location | Next gate |
|---|---|---:|---|---|
| N1 | Stored XSS: learner quiz question text is rendered unencoded | P1 | `lms_learn.aspx`, `<%# Eval("QuestionText") %>`; `SaveQuestion` persists supplied text | Reproduce in UAT; approve one-output encoding fix; audit related binding outputs |
| R10 | Progress endpoint accepts client-supplied `mode` | P1 | `lms_progress.ashx.cs` reads form `mode`; `RecordMilestone` branches on it | Reproduce progress manipulation in UAT; confirm server-derived mode and elapsed-time criteria |
| D4 | Question deletion is not scoped to selected topic | P1 proposed | `LmsStore.DeleteQuestion`; caller in `lms_admin.aspx.cs` | Trace callers and data lifecycle; reproduce cross-topic command; approve ownership guard |
| D5 | Question/option deletion can leave historical answer references unresolved | P1 proposed | `tbl_lms_attempt_answer` stores QuestionId/OptionId without FKs to source tables | Trace attempt/certificate dependencies; decide smallest safe retention behavior |
| R2 | Preview matching differs from refresh assignment semantics | P1 proposed | `PreviewMatches` vs `RefreshEnrollments` | Compare same employee population and course exclusions in UAT; approve semantic parity |
| R7 | Questions with no correct option may be excluded from scoring denominator | P1 proposed | `LmsStore` scoring logic | Reproduce with controlled quiz; approve denominator/validation rule |
| R8 | Editing a question replaces option IDs referenced by historical answers | P1 proposed | `SaveQuestion` deletes/reinserts options; attempt-answer records persist IDs | Demonstrate historical score/report impact; approve minimal preservation strategy |
| R11 | Certificate can potentially issue/update with no active topics | P1 proposed | Certificate calculation in `LmsStore` | Reproduce empty-topic case; approve minimum completion rule |
| U1 | Learner sidebar navigation is not configured by the SQL script | P1 delivery blocker | Commented `tlb_EmployeePermissions` inserts; master page visibility check | Obtain role/permission mapping decision; apply/test exact UAT configuration |
| D10 | CSRF/ViewState protection review | P1 security review | LMS postback controls; broader master page is shared ERP surface | Reproduce relevant request forgery scenario; choose LMS-scoped remediation |

## 3. Other source-audit findings

| ID | Finding | Initial classification | Decision/status |
|---|---|---|---|
| D3 | `SaveCourse` ignores zero-row UPDATE and reports success | P2 | Candidate to mirror D2; confirm UAT behavior |
| D6 | `Rule(ruleId)` is not course-scoped | P2 | Candidate to add course predicate and guard; confirm callers |
| D7 | `TablesReady()` checks only `tbl_lms_course` | P2 | Define intended readiness semantics before changing |
| D8 | Enrollment/progress race can surface unique-key exception | P2 | Candidate duplicate-key handling; only handle expected SQL errors |
| D9 | `MyTopics` refreshes enrollments during a read path | P2 / policy | Auto-enrollment side effect needs product decision |
| D11 | Certificate number format has suffix/year coupling and malformed-value risk | P2 / policy | Requires volume and business-numbering decision |
| D12 | Upload validation is extension-based and files are served under web root | P2 / security | Requires allowed file types, content inspection and IIS policy |
| D13 | Arbitrary HTTPS URL may be embedded without a host allowlist/sandbox policy | P2 / policy | Requires approved external-host policy |
| R1 | Preview row cap can misrepresent total match count | P2 | Correct count/label only after behavior confirmed |
| R3 | Exclusion accepts arbitrary employee code without active-employee validation | P2 | Define inactive/unknown employee behavior |
| R4 | Exclusion does not revoke existing enrollment | P2 / policy | Current additive/future-only behavior is documented; do not change without approval |
| R5 | Assignment rule may be saved against inactive course | P2 | Confirm intended inactive-course behavior |
| R6 | Save paths may rely on FK errors for missing parent records | P2 | Add validation only after exact failure path confirmed |
| R9 | Multi-select exact-set scoring permits selecting all options when all are correct | P2 / policy | Product decision; no automatic scoring change |
| U2 | Course and topic save can produce partial outcome | P2 / workflow | Preserve current UI behavior unless an approved atomicity design is chosen |
| U3 | Unbounded grids | P2 / evidence gap | Need actual row counts and performance measurement |
| U4 | Destructive confirmation/lifecycle inconsistencies | P2 / policy | Confirm desired deactivation/deletion lifecycle |
| U5 | ASP.NET error page and `debug=true` configuration concerns | P2 / platform | Platform-wide; park from targeted LMS remediation absent approval |
| U6 | Client progress clamp and quiz retake/history UX limitations | P2 / policy | Separate security/business requirements from feature requests |

## 4. Reproduction and acceptance sequence

Recommended first reproduction batch:
1. N1 stored XSS.
2. R10 progress mode manipulation.
3. D4 cross-topic question delete.
4. D5 historical answer integrity.
5. R2 preview/refresh mismatch.
6. R7/R8/R11 assessment and certificate integrity.
7. U1 learner navigation and authorization mapping.
8. D10 LMS-scoped CSRF/ViewState review.

For each material finding, record:
- Environment and build/commit.
- Preconditions and test identity.
- Exact reproduction steps and request/data values.
- Expected versus actual behavior.
- Screenshots/logs/SQL evidence with secrets and personal data redacted.
- Severity and ChatGPT adjudication.
- Approved minimal remediation.
- Build result, UAT result and regression evidence.
- Freebuff post-review and ChatGPT final acceptance.

## 5. Governance rules

- Freebuff investigates and provides evidence; it does not implement.
- ChatGPT adjudicates severity, behavior and scope.
- Cursor implements only approved changes and owns build/UAT evidence.
- Freebuff independently reviews completed changes.
- ChatGPT grants final acceptance.
- P2 and policy-dependent items remain parked until specifically approved.
- Do not proceed to production deployment readiness until the agreed UAT hardening scope is accepted.
