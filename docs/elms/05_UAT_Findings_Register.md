# ATS eLMS — UAT Findings & Closure Register

| Field | Value |
|---|---|
| Version | 2.0 |
| Last updated | 2026-12-02 |
| Status | UAT HARDENING IN PROGRESS |
| Repository | `Aminrup-Technologies/WebApplication1` |
| Repository path | `docs/elms/05_UAT_Findings_Register.md` |
| Documentation branch | `docs/elms-module-documentation-baseline` |
| Documentation PR | [#119](https://github.com/Aminrup-Technologies/WebApplication1/pull/119) |
| Target branch | `Jul_to_Sep_2026_Suport_N_Dev_Works` |
| Line references | Source inspected on this branch after integration of merge commit `0ecfe710ab3ae327049857e30528129aa4ef98a3` |

## 1. Document control

This is the single authoritative eLMS UAT findings register for ChatGPT, Cursor and Freebuff during UAT hardening. Do not create a second register.

Scope:

- Record the accepted D1 and D2 baseline.
- Record all 29 reconstructed findings exactly once: D3–D13, R1–R11, U1–U6 and N1.
- Record review finding F-1 separately. F-1 is not one of the 29 reconstructed findings.
- Record the approved investigation and remediation sequence, the closure gates, and the production-readiness dependency.

Intended use:

- ChatGPT adjudicates severity, expected behavior and scope.
- Freebuff investigates and reviews within the limits recorded for each batch.
- Cursor implements only an approved change and supplies build and UAT evidence.
- A status in this register is only as strong as the evidence class recorded beside it.

### Original-register reconstruction limitation

The original D/R/U finding register was not available when the labels were reconstructed. D3–D13, R1–R11 and U1–U6 are reconstructed labels. They must not be treated as a proven one-to-one mapping to an earlier register. N1 was identified in the post-PR #118 source audit and is included in the 29. If the original register is later supplied, reconcile labels here; do not open a parallel register.

D1 and D2 are outside the 29. They remain accepted baseline fixes from PR #118.

## 2. Evidence classification

These categories are not interchangeable. A build result does not prove runtime behavior. A source reading does not prove a defect was reproduced. A developer report does not replace independent review. A policy note does not change product behavior.

| Code | Meaning |
|---|---|
| SRC | Source-code inspection of the repository files and symbols named in the finding. |
| RUN | Runtime reproduction with recorded steps and observed behavior. |
| DB | Database inspection or query evidence, including schema constraints. |
| BUILD | Build or compilation evidence. |
| UAT | Controlled authenticated UAT, or another relevant controlled UAT, with the scenario recorded. |
| REVIEW | Independent Freebuff review, or ChatGPT review of supplied evidence. State which reviewer and what was actually reviewed. |
| POLICY | An approved product or business decision. Until that decision is recorded, the item stays open. |

Evidence recorded for Batch 01 was supplied by Cursor. ChatGPT reviewed that supplied evidence. ChatGPT did not independently execute the build or the UAT. This register does not record a Freebuff independent post-review of the corrected F-1 commit.

## 3. Severity definitions

| Severity | Meaning |
|---|---|
| P0 | Security, data corruption, production-breaking or otherwise critical defect. None of the current reconstructed findings is classified P0 in this register. |
| P1 | Required remediation directly related to the approved UAT hardening objective. |
| P2 | Optional, unrelated, policy-dependent or insufficiently evidenced. Park until adjudicated. |

Initial Freebuff classification and ChatGPT-adjudicated severity are separate columns. This update does not raise or lower either one.

## 4. Closure rules

A finding is CLOSED only when the applicable evidence, remediation, regression acceptance, independent review and ChatGPT final acceptance are recorded.

A finding cannot be marked CLOSED merely because:

- source code was changed;
- a commit exists;
- a build passed;
- a developer reports UAT success.

Policy-dependent items remain open until the decision is recorded in this register.

Source-only findings are marked source-only or not reproduced. Source inspection can justify an investigation. It does not by itself prove the runtime defect.

Compilation alone is not UAT.

D1 and D2 are the only findings currently CLOSED / ACCEPTED. N1, R10 and F-1 are merged and are not marked CLOSED.

## 5. Accepted baseline — D1 and D2

These two fixes are retained separately from the 29 reconstructed findings.

### D1 — Reflected XSS in admin message query-string output

- Status: CLOSED / ACCEPTED.
- Remediation: `Server.HtmlEncode(Request.QueryString["msg"])` in `lms_admin.aspx.cs` (about line 30) and `lms_assign.aspx.cs` (about line 27).
- PR: [#118](https://github.com/Aminrup-Technologies/WebApplication1/pull/118).
- Remediation commit: `cc05fc0d7955ff005c0cba99883c271c680a04af`.
- Merge commit: `f9bf42c59aa8d56bd518d8276c92298af4d2a36e`.
- Recorded acceptance: authenticated UAT of hostile payload rendering and normal message readability; Freebuff post-review PASS; ChatGPT final acceptance PASS. See `docs/elms/07_Change_History.md`.

### D2 — Cross-course assignment-rule child mutation when parent UPDATE affects zero rows

- Status: CLOSED / ACCEPTED.
- Remediation: `LmsStore.SaveRule` checks the parent UPDATE affected-row count and returns before child DELETE/INSERT when that count is zero (`LmsStore.cs`, about lines 465–473). The transaction is still uncommitted at the return, so disposal rolls it back.
- Same PR #118, remediation commit and merge commit as D1.
- Recorded acceptance: UAT of mismatched course/rule rejection and a valid same-course update; Freebuff post-review PASS; ChatGPT final acceptance PASS.

## 6. Master findings register

Reconstructed finding count: **29**. Each ID below appears once. D1 and D2 are not in this table. F-1 is not in this table.

| ID | Finding title | Problem | Evidence classification / current evidence | Exact known file / symbol locations | Initial Freebuff classification | ChatGPT-adjudicated severity | Risk | Current status | Proposed smallest safe remediation / investigation | Regression acceptance criteria | Next owner / gate |
|---|---|---|---|---|---|---|---|---|---|---|---|
| D3 | SaveCourse ignores zero-row UPDATE and reports success | An UPDATE of `tbl_lms_course` by id sets `Ok = true` and "Course updated." without reading the affected-row count. | SRC. Not reproduced. | `LmsStore.SaveCourse`, `LmsStore.cs` about lines 102–141. Caller `lms_admin.aspx.cs` `btnSaveCourse_Click`. | P2 | No separate upgrade recorded; retain P2 | A missing course id can be reported as a successful update. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce a zero-row update. Inspect callers and side effects. If approved, return a failure and leave the database unchanged, mirroring the D2 affected-row check. | A zero-row course update returns failure, writes no course row, and leaves any following topic save uncommitted. A real course update still succeeds. Admin course and topic regression passes. | Batch 06 investigation. No implementation approval. |
| D4 | DeleteQuestion is not scoped to the selected topic | `DeleteQuestion(int questionId)` deletes the question and its options by question id only. The admin command handler does not apply the topic check used when a question is opened. | SRC. Not reproduced. | `LmsStore.DeleteQuestion`, about lines 392–401. Caller `lms_admin.aspx.cs` `gvQuestions_RowCommand`, about lines 262–273. Compare `LoadQuestion`, about lines 284–290. | P1 proposed | P1 | A crafted question id can delete a question outside the selected topic, then `DeactivateIfInvalid` can change that other topic. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Trace every `DeleteQuestion` caller, selected topic and course ownership, authorization, and deletion side effects. Batch 02 is read-only until ChatGPT approves a remediation. | Cross-topic deletion is rejected. That question and its options stay unchanged. Legitimate same-topic deletion follows the approved lifecycle. Admin regression passes. | Batch 02. Freebuff read-only investigation. |
| D5 | Question or option deletion can leave historical attempt-answer references unresolved | Attempt answers store `QuestionId` and `OptionId`. The setup script defines a foreign key to the attempt only. Question and option deletion is a hard delete. | SRC and schema inspection of `scripts/create_lms_module.sql`. Not reproduced. The audited schema showed no foreign key from attempt answers to question or option. | `tbl_lms_attempt_answer`, script about lines 195–207. `LmsStore.DeleteQuestion`. `LmsStore.SaveQuestion` option replacement, about line 359. `LmsStore.SubmitAttempt` inserts, about lines 929–942. | P1 proposed | P1 | Historical attempts can point at rows that no longer exist, so score history and certificates can become uninterpretable. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Trace deletion and edit paths, attempt-answer consumers, certificate and report consumers, transactions, `IsActive`, and constraints. Do not introduce soft-delete or versioning unless a later decision approves it. | Historical attempts stay interpretable and stable. No misleading history and no orphaned references under the approved rule. Normal quiz and admin behavior stays correct. | Batch 02. Freebuff read-only investigation. |
| D6 | Rule(ruleId) is not course-scoped | `Rule` loads an assignment rule by id only. `LoadRule` binds that row without comparing `CourseId` to the course on the page. | SRC. Not reproduced. | `LmsStore.Rule`, about lines 521–528. Caller `lms_assign.aspx.cs` `LoadRule`, about lines 106–120. | P2 | No separate upgrade recorded; retain P2 | A rule id from another course can be displayed in the selected course context. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Inspect every caller and the course context. Test cross-course loading and valid same-course loading before any guard is approved. | A rule from another course is not bound or saved into the selected course. A valid same-course rule still loads and saves. | Batch 06 investigation. No implementation approval. |
| D7 | TablesReady checks only tbl_lms_course | Readiness is `OBJECT_ID` of `dbo.tbl_lms_course` only. Later LMS tables and columns are not checked. | SRC. Not reproduced. | `LmsStore.TablesReady`, about lines 81–85. Callers include the LMS page load paths. Schema script `scripts/create_lms_module.sql`. | P2 | No separate upgrade recorded; retain P2 | A partial schema can be treated as ready and fail later inside a user action. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Define the intended readiness semantics. Test missing-table and missing-column cases. No schema change without approval. | The approved readiness check matches the objects the pages actually use. A complete schema still opens the module. An incomplete schema fails before partial writes. | Batch 06 investigation. No schema change. |
| D8 | Enrollment or progress race can surface a unique-key exception | Refresh inserts enrollments, then `EnsureProgress` inserts progress rows. Both statements use `NOT EXISTS`, and both tables have unique keys. `Exec` does not catch duplicate-key errors. | SRC plus schema inspection. Not reproduced. | `LmsStore.RefreshEnrollments`, about lines 583–617. `LmsStore.EnsureProgress`, about lines 1132–1142. `UQ_tbl_lms_enrollment` and `UQ_tbl_lms_topic_progress` in `scripts/create_lms_module.sql`, about lines 149 and 171. | P2 | No separate upgrade recorded; retain P2 | Concurrent refresh or read-path refresh can raise an unhandled unique-key exception. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce the concurrency or duplicate path. If approved, handle only SQL errors 2601 and 2627. Preserve transaction semantics and let unrelated errors surface. | Two concurrent matching enrollments leave one enrollment and its progress rows. Unrelated SQL errors still fail. Existing enrollments and attempts stay intact. | Batch 06 investigation. No implementation approval. |
| D9 | MyTopics refreshes enrollments during a read path | Opening My Topics or the LMS home summary calls `RefreshEnrollments` before the read. That insert path can add enrollments. | SRC. Not reproduced. POLICY. | `LmsStore.MyTopics`, about lines 629–631. Callers `lms_mylearning.aspx.cs` about line 19 and `lms_home.aspx.cs` about line 22. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | A GET/read can add enrollments. Whether that is the intended additive policy is undecided. | OPEN — POLICY / SOURCE-ONLY | Product decision required. Do not change GET/read behavior without explicit approval. | Observed behavior matches the approved additive assignment policy, including exclusions and already-enrolled employees. | Separate policy decision. No code change. |
| D10 | LMS postbacks lack an established anti-forgery / CSRF protection strategy | LMS destructive postbacks were not found with an anti-forgery token or `ViewStateUserKey`. The shared master page is wider than LMS. | SRC of LMS pages and `webmaster.Master.cs`. Not reproduced. Platform configuration was not re-audited here. | LMS postback controls in `lms_admin.aspx` / `.cs` and `lms_assign.aspx` / `.cs`. Shared `webmaster.Master.cs`. | P1 security review | P1 | A forged authenticated postback may perform an LMS admin action if the browser sends the session cookie. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Investigate LMS scope only unless a wider change is separately approved. Reproduce the relevant forged request before choosing a control. | A forged LMS request without the approved protection is rejected. WebForms lifecycle, ViewState, Session, authorization and legitimate admin operations still work. | Batch 04 investigation. No platform-wide edit. |
| D11 | Certificate number generator has suffix / year coupling and malformed-value risk | The next number takes `MAX(CAST(RIGHT(CertificateNo, 5) AS INT))` for the current-year prefix `LMS-yyyy-`. | SRC. Not reproduced. | `LmsStore.NextCertificateNo`, about lines 1122–1129. Callers `UpsertTopicCertificate` and `UpsertCourseCertificateIfComplete`. Unique `UQ_tbl_lms_certificate_No`. | P2 | No separate upgrade recorded; retain P2 | A non-numeric last-five characters value can throw. Year rollover and suffix width are coupled to the current format. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Inspect format, parsing, concurrency and volume. Reproduce boundary and malformed values. Preserve existing certificate numbers unless a change is approved. | Existing numbers are unchanged. A normal issue still allocates a unique number. A malformed stored number follows the approved failure behavior. Concurrent issues do not duplicate a number. | Batch 07 investigation. No numbering change. |
| D12 | Upload validation is extension-based and files are served under the web root | Uploads are accepted by extension and size, stored under `~/erp_images/Lms`, and later rendered from that URL. | SRC. Not reproduced. SECURITY. | `lms_admin.aspx.cs` `StoreUpload`, about lines 188–207. `LmsStore.ContentTypeForExtension`, about lines 1288–1294. `LmsStore.IsStoredContentPath`, about lines 1304–1311. | P2 / SECURITY | No separate upgrade recorded; retain P2 / SECURITY | A renamed disallowed file can be stored and retrieved directly if the extension is accepted. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Inventory accepted types, validation and serving. Test disallowed content and direct retrieval. Policy is required before implementation. | Disallowed content is rejected and is not retrievable as an LMS upload. Allowed PDF, video and image uploads still open for an assigned learner. Direct retrieval matches the approved serving policy. | Batch 07. Policy before implementation. |
| D13 | An arbitrary HTTPS URL can be embedded without an approved host or sandbox policy | Any absolute `https` URL passes `ValidateContent`. PDF and other non-video kinds render in an iframe. | SRC. Not reproduced. POLICY. | `LmsStore.ValidateContent`, about lines 1314–1325. `lms_learn.aspx.cs` `PlayerMarkup`, about lines 88–104. `LmsStore.PlayerKind`, about lines 698–708. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | Learner browsers can be sent to an unapproved host inside the lesson frame. | OPEN — POLICY / SOURCE-ONLY | Inventory supported providers. Obtain the host and framing policy. Test allowed and disallowed hosts only after approval. | Allowed hosts play. Disallowed hosts are refused. YouTube, uploaded files and approved embeds still play. A blank or refused frame does not mark content complete by itself. | Batch 07. Policy before implementation. |
| R1 | Preview TOP 200 can misrepresent the total matching employee count | `MatchEmployees` returns `TOP 200`, and the preview message uses that row count as the number of matching employees. | SRC. Not reproduced. | `LmsStore.PreviewMatches`, about lines 490–507. `LmsStore.MatchEmployees`, about lines 1145–1173. Caller `lms_assign.aspx.cs` `btnPreview_Click`. | P2 | No separate upgrade recorded; retain P2 | Administrators can believe the match population is 200 when more employees match. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Compare the displayed count with the full match count above and below 200. Preserve filters and performance. | Below 200, the displayed count equals the full match count. Above 200, the UI states both the cap and the full count, or another approved presentation. Filters stay the same. | Batch 07 investigation. No implementation approval. |
| R2 | Assignment preview differs from actual refresh semantics | Preview counts active employees matching the form filters, capped at 200. Refresh enrolls from saved active rules on active courses, applies exclusions, and skips existing enrollments. | SRC. Not reproduced. | `LmsStore.PreviewMatches` and `LmsStore.MatchEmployees`. `LmsStore.RefreshEnrollments`, about lines 583–617. | P1 proposed | P1 | Administrators can refresh a different population from the one the preview displayed. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Compare identical employee populations, including exclusions and existing enrollments. Approved preview semantics must match actual assignment outcomes. | For the same rule, course and employee set, preview outcome and refresh outcome match the approved semantics. Excluded and already-enrolled employees follow that rule. Filters and performance stay acceptable. | Batch 05 investigation. No implementation approval. |
| R3 | Exclusion accepts an arbitrary employee code | `Exclude` inserts any non-empty code. It does not use `MissingActiveEmployees`, which rule save does use. | SRC. Not reproduced. | `LmsStore.Exclude`, about lines 549–568. Caller `lms_assign.aspx.cs` `btnExclude_Click`, about lines 168–175. Contrast `MissingActiveEmployees`, about lines 1183–1193. | P2 | No separate upgrade recorded; retain P2 | Unknown or inactive codes can be stored as future exclusions. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Test unknown, inactive and valid employee codes. Obtain the approved behavior before changing the insert. | Unknown, inactive and valid codes each follow the approved outcome. A valid exclusion still blocks future enrollment. Existing attempts and certificates stay. | Batch 06 investigation. No implementation approval. |
| R4 | Exclusion does not revoke an existing enrollment | The save message states future enrollment only. Refresh skips excluded employees and does not delete an existing enrollment, attempts or certificates. | SRC. Not reproduced. POLICY. Current behavior is future-only exclusion. | `LmsStore.Exclude`, about line 567. `LmsStore.RefreshEnrollments`, exclusion predicate about line 612. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | Operators may expect exclusion to remove current learners. The code keeps them. | OPEN — POLICY / SOURCE-ONLY | Do not implement revocation without explicit approval. Record the decision, then test against it. | Behavior matches the approved policy for an already-enrolled employee, a future match, attempts and certificates. | Separate policy decision. No revocation change. |
| R5 | An assignment rule may be saved against an inactive course | `SaveRule` does not read course `IsActive`. Refresh joins only active courses, so a saved rule may enroll nobody until the course is active. | SRC. Not reproduced. | `LmsStore.SaveRule`, about lines 425–487. `LmsStore.RefreshEnrollments`, about line 589. | P2 | No separate upgrade recorded; retain P2 | Rules can accumulate on inactive courses and enroll later when the course is activated. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce the save and establish the intended behavior before any correction. | The approved inactive-course outcome is what UAT observes. An active-course rule still saves and refreshes. | Batch 06 investigation. No implementation approval. |
| R6 | Save paths may rely on foreign-key errors for missing parent records | Rule insert and question insert send the parent id through to SQL. Missing parents are left to the foreign keys. `Exec` does not translate those errors. | SRC. Not reproduced. | `LmsStore.SaveRule` insert, about lines 453–458, FK `FK_tbl_lms_assignment_rule_Course`. `LmsStore.SaveQuestion` insert, about lines 366–373, FK `FK_tbl_lms_question_Topic`. `LmsStore.SaveCourse` is the course parent. | P2 | No separate upgrade recorded; retain P2 | A missing parent becomes an unhandled SQL exception rather than a controlled validation message. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce missing-parent cases. Any approved handling must use controlled errors and preserve transactions and database contracts. | A missing course or topic returns the approved message, rolls back, and writes no child rows. A valid parent still saves. Unrelated SQL errors still surface. | Batch 06 investigation. No implementation approval. |
| R7 | Questions with no correct option may be excluded from the scoring denominator | `SubmitAttempt` scores only questions whose correct-option set is non-empty. If none qualify, the learner message is "This topic has no questions yet." | SRC. Not reproduced. | `LmsStore.SubmitAttempt`, about lines 867–910, especially 882–889. | P1 proposed | P1 | Score, pass/fail, attempt and certificate can ignore questions that have no correct option. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce controlled quizzes. Establish the denominator and validation behavior before changing scoring. | The approved denominator is applied. Score, pass/fail, stored attempt and certificate match that rule. A normal all-valid quiz is unchanged. | Batch 03 investigation. No scoring change yet. |
| R8 | Editing a question replaces option IDs referenced by historical answers | An update deletes `tbl_lms_option` rows for the question and inserts new rows. Attempt answers keep the old option ids, and those columns have no foreign key to `tbl_lms_option`. | SRC. Not reproduced. | `LmsStore.SaveQuestion`, about lines 345–383, delete at about line 359. `tbl_lms_attempt_answer`. | P1 proposed | P1 | Historical answers can no longer be joined to the option text that was selected. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce the historical-attempt impact. Preserve historical answer meaning. Do not introduce a quiz-versioning architecture unless a later decision says so. | After an approved edit, prior attempts still show the approved historical meaning. New attempts use the edited question. Certificates already issued stay stable under the approved rule. | Batch 03 investigation. No versioning design. |
| R9 | Multi-select exact-set scoring may permit selecting all options when all are correct | A scored question is correct when the selected option set equals the correct option set. Multi questions may be saved with every option correct. The Phase-1 blueprint context supplied for this register indicates single-correct questions. | SRC. Not reproduced. POLICY. Source also implements `QuestionType` `Multi`. | `LmsStore.SubmitAttempt`, about line 907. `LmsStore.SaveQuestion` Multi branch, about lines 327–333. `CK_tbl_lms_question_QuestionType` in `scripts/create_lms_module.sql`. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | If Multi is unsupported, current scoring can mark an all-correct selection as right. If Multi is supported, changing it would break that type. | OPEN — POLICY / SOURCE-ONLY | Confirm supported question types and scoring semantics. Do not change scoring without policy approval. | UAT matches the approved type list and scoring rule. Single-correct questions still pass and fail as they do today. | Separate policy decision. No scoring change. |
| R10 | Client-supplied progress mode can influence progress calculation | The handler still reads form `mode`, but `RecordMilestone` now replaces a mode that does not match the persisted player kind. | SRC, BUILD and UAT. Cursor supplied the build and authenticated UAT. ChatGPT reviewed that evidence and did not execute it. | `lms_progress.ashx.cs` `ProcessRequest`, about lines 36–40. `LmsStore.RecordMilestone`, about lines 711–741. `LmsStore.PlayerKind`, about lines 698–708. | P1 | P1 | A forged mode could previously choose the video progress branch for non-video content. The merged change derives the mode from persisted type and URL. | IMPLEMENTED / BUILD PASS / UAT PASS / MERGED | Remediation is merged. Keep authoritative mode derivation in `RecordMilestone`. Do not reopen the client mode as an authority. | Forged mode against PDF and video topics does not change the persisted player path. Legitimate PDF, video and YouTube progress still complete. Quiz unlock, certificate, learner isolation and disposable-data cleanup still pass. | Merged in PR #120. Not CLOSED. Final acceptance is still separate from the Cursor-supplied UAT. |
| R11 | A certificate may be issued or updated when a course has zero active topics | Course-certificate completion counts active topics that are not yet passed. A count of zero does not block the upsert. A null average is stored as score 0. | SRC. Not reproduced. | `LmsStore.UpsertCourseCertificateIfComplete`, about lines 1038–1081. Called from `SubmitAttempt` after a passing topic attempt, about lines 961–964. | P1 proposed | P1 | An empty active-topic course can receive a course certificate once the method runs. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce an empty-topic course. Define the minimum completion rule before changing certificate writes. | An invalid empty-topic certificate is not issued or updated. A course with active topics still issues only under the approved completion rule. Existing valid certificates remain readable. | Batch 03 investigation. No certificate-rule change yet. |
| U1 | Learner navigation or access may be unavailable | `LmsAdmin` forces the eLMS menu, including My Learning, visible. Other roles depend on `tlb_EmployeePermissions`. The setup script leaves those sidebar inserts commented out. | SRC. Not reproduced. Delivery blocker. | `webmaster.Master.cs`, about lines 58–66 and `ApplyPermissions` about line 162. `webmaster.Master`. `scripts/create_lms_module.sql`, about lines 273–285. | P1 delivery blocker | P1 | An ordinary eligible learner may have no sidebar path. A broad grant could expose admin items. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Inspect the actual permission model and the approved learner roles. Do not invent role mappings. | An ordinary eligible learner can open the approved learner pages. Admin-only controls stay hidden for that learner. Direct lesson access still requires assignment. | Batch 05. Decision before any permission data change. |
| U2 | Course and topic save can produce a partial outcome | Course save commits through `SaveCourse` before topic save. A later topic failure returns after the course has already been saved. | SRC. Not reproduced. | `lms_admin.aspx.cs` `btnSaveCourse_Click`, about lines 125–144, and `SaveTopicFromForm`. | P2 | No separate upgrade recorded; retain P2 | The operator can see a topic error while the course insert or update has already persisted. | OPEN — SOURCE-ONLY / NOT REPRODUCED | Reproduce a topic failure after a course save and document what persisted. Atomicity requires approval. | The recorded persistence matches the approved transaction boundary. A valid course-and-topic save still redirects with both ids. | Batch 07 investigation. No atomicity change. |
| U3 | Unbounded grids | LMS GridViews inspected for this register do not set `AllowPaging`. No row counts or timings were collected. | SRC inventory only. EVIDENCE GAP. Not a measured performance defect. | `lms_admin.aspx` `gvCourses`, `gvTopics`, `gvQuestions`. `lms_assign.aspx` `gvPreview`, `gvRules`, `gvExclude`, `gvEnrolled`. `lms_mylearning.aspx` `gvTopics`, `gvCourses`. | P2 / EVIDENCE GAP | No separate upgrade recorded; retain P2 / EVIDENCE GAP | Large result sets may make admin or learner pages slow. The size of that risk is unknown. | OPEN — EVIDENCE GAP | Collect row counts, query timings and page response measurements before proposing optimization. | A proposal names the measured pages, counts and timings. Any later change keeps current results correct for small sets. | Batch 07. Measurement before design. |
| U4 | Destructive confirmation and lifecycle behavior are inconsistent | Question delete asks for confirmation and hard-deletes. Rule deactivate has no confirmation in the markup and leaves enrollments in place. | SRC. Not reproduced. POLICY. | `lms_admin.aspx` question delete confirm, about line 188. `LmsStore.DeleteQuestion`. `lms_assign.aspx` deactivate control, about line 70. `LmsStore.DeactivateRule`, about lines 543–546. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | Operators can remove questions, or deactivate rules, without a single approved lifecycle. | OPEN — POLICY / SOURCE-ONLY | Inventory delete and deactivate paths. Obtain the lifecycle policy. Ensure no unintended history loss. | Each destructive action matches the approved confirm, deactivate or delete behavior. Historical attempts and certificates follow that policy. | Batch 07. Policy before implementation. |
| U5 | ASP.NET error handling and debug configuration concerns | Platform-wide error and debug configuration was parked. This documentation pass did not find a `Web.config` in the workspace search, so the earlier concern is neither closed nor re-proven here. | PLATFORM. Evidence gap for this pass. | No LMS-specific `web.config` edit is authorized. Shared ASP.NET configuration, when reviewed, is outside targeted LMS remediation. | P2 / PLATFORM | No separate upgrade recorded; retain P2 / PLATFORM | Debug or detailed errors on a shared host would affect the whole ERP application. | PARKED / PLATFORM-WIDE REVIEW | No `web.config` change in targeted LMS remediation without explicit approval. | A future platform review records the actual configuration and the approved change separately from LMS batches. | Separate platform review. No LMS batch. |
| U6 | Client-side progress clamp and quiz retake / history UX limitations | Video and YouTube progress advance on the server by at most 10 points above the stored percent. The page also limits client seek. Quiz failure text says the learner can retake. A separate attempt-history view was not found on the learner page. | SRC. Not reproduced. POLICY. The server clamp is an integrity control and is separate from a UX request. | `LmsStore.RecordMilestone`, about lines 742–746. `lms_learn.aspx` progress script, from about line 52. `LmsStore.SubmitAttempt` retake message, about line 978. | P2 / POLICY | No separate upgrade recorded; retain P2 / POLICY | Tightening or relaxing the clamp changes progress integrity. History UX is a product request until specified. | OPEN — POLICY / SOURCE-ONLY | Separate the security and integrity defect, if any remains after R10, from the UX request. Reproduce server impact and obtain requirements before changes. | Forged progress does not outrun the approved server rule. Legitimate playback still reaches the milestone. Retake and history behavior match the approved requirement. | Batch 07. Requirements before a UX change. |
| N1 | Stored XSS in learner quiz question text | Question text is stored as supplied and was rendered into the learner page. The merged page binds question text with the encoding expression `<%#: %>`. Stored text is not rewritten. | SRC, BUILD and UAT. Cursor supplied the build and authenticated UAT. ChatGPT reviewed that evidence and did not execute it. | `lms_learn.aspx` question binding, about line 44. `LmsStore.SaveQuestion`, text parameters about lines 347–370. Option text is bound separately in `lms_learn.aspx.cs` `rptQuestions_ItemDataBound` and is outside this remediation. | P1 | P1 | Stored question markup could execute for a learner. The merged output encodes question text. | IMPLEMENTED / BUILD PASS / UAT PASS / MERGED | Remediation is merged. Keep output encoding. Do not HTML-encode the stored question as a substitute for output encoding. | A malicious question payload renders as literal text and does not execute. Ordinary question text, options, submit, pass and fail still work. | Merged in PR #120. Not CLOSED. Option-text encoding was not part of this change. |

## 7. Detailed finding records

Section 7 preserves the finding baseline and the acceptance criteria. Statuses here match section 6.

### 7.1 Batch 01 merged record

This record covers the merged N1 and R10 remediations and the separate F-1 review correction. Each has one detailed subsection below.

PR: [#120](https://github.com/Aminrup-Technologies/WebApplication1/pull/120)

- Source branch: `fix/elms-uat-n1-r10`
- Target branch: `Jul_to_Sep_2026_Suport_N_Dev_Works`
- State: MERGED on 2026-12-02
- Merge commit: `0ecfe710ab3ae327049857e30528129aa4ef98a3`
- Implementation commits: `c642a469ab9fe565b40f9fd1a461a2917b5d31ee` and `11d54876362d7d4de9ddfaede3837b406d1759ee`
- Application diff of the merged PR: 3 files, +13 / −3
  - `WebApplication1/bussiness/production/LmsStore.cs`
  - `WebApplication1/bussiness/production/lms_learn.aspx`
  - `WebApplication1/bussiness/production/lms_progress.ashx.cs`

Batch 01 status for N1 and R10: **IMPLEMENTED / BUILD PASS / UAT PASS / MERGED**.

Recorded Cursor evidence:

- Build PASS.
- Authenticated UAT PASS.
- N1 payload rendered as literal text and the script did not execute.
- R10 forged-mode tests were run against PDF and video topics.
- Legitimate PDF, video and YouTube progress paths were tested.
- Quiz unlock and the certificate path were tested.
- Learner isolation and disposable-data cleanup were tested.

Limitations, which are part of the record:

- Cursor supplied the build and authenticated UAT evidence.
- ChatGPT reviewed that evidence and did not independently execute the build or the UAT.
- No production validation is claimed.
- No Freebuff independent post-review of the corrected F-1 commit is claimed.
- Batch 01 is not marked CLOSED / ACCEPTED.

#### N1 — Stored XSS in learner quiz question text

- ChatGPT severity: P1.
- Location: `lms_learn.aspx`, question text binding; `LmsStore.SaveQuestion`.
- Current binding: `<strong><%#: Eval("QuestionText") %></strong>` at about line 44.
- Remediation: HTML-encode question text at output. The stored question remains unchanged.
- UAT: the malicious payload rendered literally; script did not execute; normal quiz behavior was retained.
- Status: IMPLEMENTED / BUILD PASS / UAT PASS / MERGED. PR #120.
- Related observation, not a new finding: option text is assigned with `DataTextField = "OptionText"` in `rptQuestions_ItemDataBound`. That binding was not the N1 change. Do not treat option text as covered by the N1 UAT record unless a later test says so.

#### R10 — Client-supplied progress mode can influence progress calculation

- ChatGPT severity: P1.
- Locations: `lms_progress.ashx.cs` still reads `Request.Form["mode"]` and passes it to `LmsStore.RecordMilestone`. `RecordMilestone` computes `persistedMode` with `PlayerKind(ContentType, ContentUrl)` and, when the supplied mode differs, uses `persistedMode` (about lines 737–741).
- Remediation: derive the authoritative mode from the persisted topic content type and URL.
- UAT: forged-mode tests; legitimate PDF, video and YouTube playback; quiz unlock and certificate; learner isolation and cleanup.
- Status: IMPLEMENTED / BUILD PASS / UAT PASS / MERGED. PR #120.
- This entry is the only R10 remediation record. R10 is not also an open implementation item.

#### F-1 — Redundant progress topic lookup

F-1 is a Ponytail review finding. It is not one of the reconstructed D/R/U/N findings and it is not a 30th reconstructed item.

- Remediation: the handler-level `LearnerTopic` lookup and the unused `System.Data` import were removed in commit `11d54876362d7d4de9ddfaede3837b406d1759ee`. That commit touches only `lms_progress.ashx.cs` (−9 lines). Authoritative mode derivation remains in `LmsStore.RecordMilestone`.
- `MarkContentOpened` keeps its own `LearnerTopic` guard (about lines 677–679) because `lms_learn.aspx.cs` calls it directly (about line 52) as well as `RecordMilestone` (about line 720).
- Status: CORRECTED / BUILD PASS / UAT PASS / CHATGPT REVIEW PASS / MERGED.
- ChatGPT reviewed the corrected F-1 change. This register does not say that ChatGPT re-ran the build or UAT, and it does not say that Freebuff independently reviewed the corrected F-1 commit.

### 7.2 D3 — SaveCourse ignores a zero-row UPDATE and reports success

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.SaveCourse`. The update branch assigns `result.Ok = true` after `Exec` without capturing the affected-row count.
- Investigation: reproduce a zero-row update; inspect callers and side effects. `btnSaveCourse_Click` can continue into a topic save when `result.Ok` is true.
- Smallest safe change, only if approved: return a truthful failure and leave the database unchanged.
- Acceptance: the zero-row update fails and does not persist a course or a dependent topic change; a matching course id still updates; admin regression passes.
- Batch 06. Next gate: reproduction and ChatGPT scope approval.

### 7.3 D4 — DeleteQuestion is not scoped to the selected topic

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.DeleteQuestion`; caller `lms_admin.aspx.cs` `gvQuestions_RowCommand`.
- Source fact: the command parses a question id and calls `DeleteQuestion` when the command name is `DeleteQuestion`. `LoadQuestion` refuses a question whose `TopicId` is not the selected topic. Delete does not use that check. `DeleteQuestion` then deletes options, deletes the question, and may call `DeactivateIfInvalid` on the question's topic.
- Investigation: trace all callers, arguments, topic and course ownership, authorization, and deletion side effects.
- Acceptance: cross-topic deletion is rejected; that question and its options are unchanged; legitimate same-topic deletion follows the approved lifecycle; admin regression passes.
- Batch 02. Freebuff may investigate read-only under section 8. Freebuff must not implement.

### 7.4 D5 — Question or option deletion can leave historical attempt answers unresolved

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC plus the setup script. Not reproduced. `tbl_lms_attempt_answer` stores `QuestionId` and `OptionId`. The create-table statement in `scripts/create_lms_module.sql` has `FK_tbl_lms_attempt_answer_Attempt` only.
- Investigation: trace question and option deletion and edit paths, attempt-answer references, certificate and report consumers, transactions, `IsActive`, and constraints.
- Do not automatically introduce soft-delete or versioning.
- Acceptance: historical attempts remain interpretable and stable; history is not misleading; references are not left unresolved under the approved rule; normal quiz and admin behavior remains correct.
- Batch 02, together with D4.

### 7.5 D6 — Rule(ruleId) is not course-scoped

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.Rule`; caller `lms_assign.aspx.cs` `LoadRule`.
- Investigation: inspect callers and course context. Test cross-course loading and valid same-course loading.
- Acceptance: a foreign course rule is not shown or saved as if it belonged to the selected course; the same-course rule still loads.
- Batch 06.

### 7.6 D7 — TablesReady checks only tbl_lms_course

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.TablesReady`; LMS schema setup script `scripts/create_lms_module.sql`.
- Investigation: define the intended readiness semantics and test missing-table and missing-column cases. No schema change without approval.
- Acceptance: the approved check fails closed on a partial LMS schema and passes on a complete one, before user data is written.
- Batch 06.

### 7.7 D8 — Enrollment or progress race can surface a unique-key exception

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC and schema. Not reproduced.
- Locations: `LmsStore.RefreshEnrollments`, `LmsStore.EnsureProgress`, and unique constraints `UQ_tbl_lms_enrollment` and `UQ_tbl_lms_topic_progress`.
- Investigation: reproduce the concurrency or duplicate path. Only handle expected SQL duplicate-key errors 2601 and 2627 if that handling is approved. Preserve transaction semantics. Unrelated errors must still propagate.
- Acceptance: a duplicate collision leaves one consistent enrollment and progress row; no partial progress corruption; other SQL exceptions are unchanged.
- Batch 06.

### 7.8 D9 — MyTopics refreshes enrollments during the read path

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Locations: `lms_mylearning.aspx.cs`, `lms_home.aspx.cs`, `LmsStore.RefreshEnrollments` via `LmsStore.MyTopics`.
- Product decision required. Do not change GET/read behavior without explicit approval.
- Acceptance: behavior matches the approved additive assignment policy.
- Separate policy track. Not in an implementation batch.

### 7.9 D10 — LMS postbacks lack an established anti-forgery / CSRF strategy

- Initial classification: P1 security review. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced. This pass found no anti-forgery API use under the LMS production pages. It did not audit machine or IIS configuration.
- Scope: LMS destructive postback controls. The shared master page is wider ERP scope. Investigate LMS scope only unless a wider change is separately approved.
- Acceptance: reproduce the relevant forged request and verify the protection. Preserve the WebForms lifecycle, ViewState, Session, authorization and legitimate admin operations.
- Batch 04.

### 7.10 D11 — Certificate numbers couple the suffix to the year and can fail on malformed values

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.NextCertificateNo`.
- Investigation: inspect format, parsing, concurrency and volume. Reproduce boundary and malformed cases. Preserve existing identifiers unless a change is approved.
- Acceptance: existing certificate numbers still resolve; new numbers stay unique under concurrent issue; a malformed stored value follows the approved error behavior.
- Batch 07.

### 7.11 D12 — Upload validation is extension-based and files are served under the web root

- Initial classification: P2 / SECURITY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Locations: `lms_admin.aspx.cs` `StoreUpload`; `LmsStore.ContentTypeForExtension`; stored path root `/erp_images/Lms/`.
- Accepted extensions in source: `.mp4`, `.webm`, `.ogg`, `.m4v`, `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`, `.pdf`. Size cap in `StoreUpload`: 200 MB. Content bytes are not inspected in this method.
- Investigation: inventory accepted types, validation and serving. Test disallowed content and direct retrieval. Policy is required before implementation.
- Acceptance: disallowed content is rejected and not served as an LMS object; allowed types still upload and play for an assigned learner.
- Batch 07.

### 7.12 D13 — Arbitrary HTTPS URLs can be embedded without an approved host or sandbox policy

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: external content rendering in `lms_learn.aspx.cs` `PlayerMarkup`, after `LmsStore.ValidateContent`.
- Source fact: YouTube is recognized by `PlayerKind` / `YoutubeId`. Other absolute HTTPS URLs become iframe `src` values. Uploaded files under `/erp_images/Lms/` are the other accepted form.
- Investigation: inventory supported providers, obtain the host and framing policy, then test allowed and disallowed hosts.
- Acceptance: only approved hosts and stored LMS files render; disallowed hosts do not; approved playback still reaches the existing progress rules.
- Batch 07.

### 7.13 R1 — Preview TOP 200 can misrepresent the total matching employee count

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.PreviewMatches` through `MatchEmployees`.
- Investigation: compare the displayed count with the full match count above and below 200. Preserve filters and performance.
- Acceptance: the number the administrator reads is the full match count, or the page explicitly shows both the returned cap and the full count. Filter results stay the same.
- Batch 07.

### 7.14 R2 — Assignment preview differs from actual refresh semantics

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Locations: `LmsStore.PreviewMatches`, `LmsStore.RefreshEnrollments`.
- Source differences to test, not a completed runtime proof: preview does not apply `tbl_lms_assignment_exclude` or existing `tbl_lms_enrollment`; refresh does. Refresh also requires an active course and an active rule. Preview's message count is the capped grid count from R1.
- Investigation: compare identical employee populations, including exclusions and existing enrollments. Approved preview semantics must match actual assignment outcomes.
- Acceptance: the same input produces the approved preview count and the approved refresh inserts, with exclusions and existing enrollments accounted for the same way.
- Batch 05.

### 7.15 R3 — Exclusion accepts an arbitrary employee code

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: exclusion save path `LmsStore.Exclude`.
- Investigation: test unknown, inactive and valid employee codes, then obtain the approved behavior.
- Acceptance: each of those three inputs follows the approved result. Valid future exclusion still works. Current attempts and certificates are not deleted by the exclusion insert.
- Batch 06.

### 7.16 R4 — Exclusion does not revoke an existing enrollment

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced. The stored message is "Employee excluded from future enrollment. Existing attempts and certificates stay."
- Current behavior to preserve until a decision: future-only exclusion; refresh is additive; existing enrollments, attempts and certificates are retained.
- Do not implement revocation without explicit approval.
- Acceptance: must match the approved policy, including the already-enrolled employee.
- Separate policy track.

### 7.17 R5 — An assignment rule may be saved against an inactive course

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Investigation: reproduce the save against an inactive course and establish the intended behavior before any correction.
- Acceptance: UAT shows the approved outcome for inactive and active courses, and refresh of an active course is unchanged.
- Batch 06.

### 7.18 R6 — Save paths may rely on foreign-key errors for missing parent records

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Locations: `SaveRule`, `SaveQuestion`, and the related parent-child paths. `SaveCourse` creates the course parent.
- Investigation: reproduce missing-parent cases. Use controlled errors if a change is approved. Preserve transactions and database contracts.
- Acceptance: missing parent writes nothing and returns the approved message; valid parent-child saves still commit; the foreign keys remain in place.
- Batch 06.

### 7.19 R7 — Questions with no correct option may be excluded from the scoring denominator

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Location: `LmsStore.SubmitAttempt` scoring.
- Investigation: reproduce controlled quizzes, including a question with options and zero correct flags, a mixed quiz, and a quiz whose every question has a correct option. Establish denominator and validation behavior.
- Acceptance: score, pass/fail, attempt rows and certificate outcomes match the approved rule. A normal quiz is unchanged.
- Batch 03.

### 7.20 R8 — Editing a question replaces option IDs referenced by historical answers

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Locations: `LmsStore.SaveQuestion` and the assessment / history consumers, including `tbl_lms_attempt_answer`.
- Investigation: reproduce the historical-attempt impact. Preserve historical answer meaning. No speculative quiz-versioning architecture.
- Acceptance: a completed attempt remains interpretable after the question is edited under the approved rule; a new attempt uses the new options; admin edit of text and correct answers still works.
- Batch 03.

### 7.21 R9 — Multi-select exact-set scoring may permit selecting all options when all are correct

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Policy context supplied with this register: the Phase-1 blueprint indicates single-correct questions.
- Source context that must stay visible: `QuestionType` allows `Single`, `Multi` and `TrueFalse`, and `SubmitAttempt` uses set equality.
- Do not change scoring without policy approval. Confirm the supported types first.
- Acceptance: the approved type list and scoring rule are what UAT demonstrates. This register does not choose between "Multi is unsupported" and "Multi is supported".
- Separate policy track.

### 7.22 R11 — A certificate may be issued or updated when there are zero active topics

- Initial classification: P1 proposed. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Location: course certificate calculation and upsert in `LmsStore.UpsertCourseCertificateIfComplete`.
- Source path: if the count of active topics without `PassedOn` is zero, the method continues. `AVG` of no rows yields a null average, which the method stores as score 0, then updates or inserts a course certificate. The method is reached from a passing topic attempt, so the empty-course path still needs a reproduction that can call it.
- Investigation: reproduce an empty-topic course, define the minimum completion rule, and only then change the write.
- Acceptance: an invalid certificate is not issued or updated for a course with no active topics; a normal course still certifies only when its active topics are complete; topic certificates for a real passed topic still work.
- Batch 03.

### 7.23 U1 — Learner navigation or access may be unavailable

- Initial classification: P1 delivery blocker. ChatGPT severity: P1.
- Evidence: SRC. Not reproduced.
- Locations: `webmaster.Master.cs`, `webmaster.Master`, and the commented permission inserts in `scripts/create_lms_module.sql`.
- Source fact: an `LmsAdmin` user is shown `eLMS`, `LMS_Home`, `LMS_MyLearning`, `LMS_Admin` and `LMS_Assign`. Other visibility goes through `tlb_EmployeePermissions`. The script comment says learner and admin sidebar rows are not inserted.
- Investigation: inspect the actual permission model and the approved learner roles. Verify ordinary eligible learner access. Protect admin-only controls. Do not invent role mappings or `Emp_PermissionValue` values.
- Acceptance: an approved learner role sees the learner entry and can open an assigned topic; that role does not see admin or assignment controls; an admin still can.
- Batch 05.

### 7.24 U2 — Course and topic save can produce a partial outcome

- Initial classification: P2. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Location: `lms_admin.aspx.cs` `btnSaveCourse_Click`.
- Investigation: reproduce a topic failure after the course save and document which rows persisted. An atomic transaction requires approval.
- Acceptance: the documented persistence matches the approved boundary. A successful combined save still lands on the course and topic.
- Batch 07.

### 7.25 U3 — Unbounded grids

- Initial classification: P2 / EVIDENCE GAP. ChatGPT severity: not separately raised.
- Evidence: the named GridViews do not set `AllowPaging`. No row counts, query timings or page timings are recorded.
- Investigation: collect those measurements before proposing optimization.
- Acceptance: any later proposal cites the measurements and preserves the current rows for a small result.
- Batch 07. Not an approved performance change.

### 7.26 U4 — Destructive confirmation and lifecycle behavior are inconsistent

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Known inventory from this pass: question delete confirms, then hard-deletes the question and options; rule deactivate has no confirm attribute in `lms_assign.aspx` and sets `IsActive = 0` only, with the UI message that existing enrollments stay. This inventory is not a complete lifecycle catalogue.
- Investigation: finish the delete and deactivate inventory, obtain the lifecycle policy, and ensure no unintended history loss.
- Acceptance: each action confirms or withholds confirmation as approved, and history follows that policy.
- Batch 07.

### 7.27 U5 — ASP.NET error handling and debug configuration

- Initial classification: P2 / PLATFORM. ChatGPT severity: not separately raised.
- Status: PARKED / PLATFORM-WIDE REVIEW.
- This documentation pass did not locate a `Web.config` in the workspace. That absence does not close the finding and does not prove the deployed configuration.
- No `web.config` change in targeted LMS remediation without explicit approval.
- Separate platform review.

### 7.28 U6 — Client-side progress clamp and quiz retake / history UX

- Initial classification: P2 / POLICY. ChatGPT severity: not separately raised.
- Evidence: SRC. Not reproduced.
- Source facts: for video and YouTube, `RecordMilestone` limits the next percent to the stored percent plus 10. The learner script also pulls a seek back to the high-water mark. Failed quiz text tells the learner they can retake. This pass did not find a learner attempt-history list on `lms_learn.aspx`.
- Separate any remaining security or integrity defect from a UX or feature request. R10's mode authority is already merged and is not reopened here.
- Investigation: reproduce the server impact and obtain requirements before changes.
- Acceptance: progress integrity matches the approved server rule, and retake or history UX matches a written requirement.
- Batch 07.

## 8. Batch execution plan

This sequence is the approved investigation and remediation order. It is not blanket implementation approval. A batch may be implemented only after ChatGPT has adjudicated the finding, the scope and the acceptance criteria.

1. Batch 01: N1 + R10 + F-1. Implemented, build passed, UAT passed, merged through PR #120 at `0ecfe710ab3ae327049857e30528129aa4ef98a3`.
2. Batch 02: D4 + D5. Next Freebuff read-only investigation.
3. Batch 03: R7 + R8 + R11. Assessment and certificate integrity.
4. Batch 04: D10. LMS-scoped CSRF / security investigation.
5. Batch 05: R2 + U1. Assignment consistency and learner access.
6. Batch 06: D3, D6, D7, D8, R3, R5, R6. Data-access and persistence correctness.
7. Batch 07: D11, D12, D13, R1, U2, U3, U4, U6. Operational and lifecycle investigation.
8. Separate policy decisions: D9, R4, R9, U5. U5 is also parked as a platform-wide review.

### Batch 02 authorization

Freebuff is authorized only to:

- trace every `DeleteQuestion` caller and command path;
- establish the selected topic and course ownership context and the authorization check;
- trace question and option deletion paths;
- trace attempt-answer and certificate or report dependencies;
- inspect `IsActive`, foreign-key constraints, transaction boundaries and side effects;
- reproduce only against approved disposable UAT data if that access exists;
- provide exact files, symbols, line references, SQL evidence and reproducible steps;
- recommend the smallest safe remediation options and the regression risks.

Freebuff must not edit code, SQL, configuration or documentation. Freebuff must not implement a fix or redefine business behavior.

## 9. UAT closure checklist

Use this checklist for each approved remediation. Leave an item unchecked until the evidence exists. Compilation alone is not UAT.

- [ ] Finding adjudicated by ChatGPT.
- [ ] Scope and acceptance criteria approved.
- [ ] Cursor implementation complete.
- [ ] Minimal diff reviewed.
- [ ] Build PASS.
- [ ] Required authenticated UAT PASS.
- [ ] Regression paths PASS.
- [ ] Database and transaction behavior validated where applicable.
- [ ] Authorization and session behavior validated where applicable.
- [ ] Freebuff independent post-review PASS.
- [ ] ChatGPT final acceptance PASS.
- [ ] Changes merged to the target branch.
- [ ] Repository register and change history updated.

### Batch 01 checklist evidence

| Gate | N1 / R10 / F-1 record |
|---|---|
| ChatGPT adjudication | Recorded for N1 and R10 as P1. F-1 recorded as a review finding. |
| Scope and acceptance | The merged remediation matches the approved output-encoding and server-derived mode scope. |
| Cursor implementation | Present in PR #120. |
| Minimal diff reviewed | ChatGPT review PASS is recorded for the corrected F-1 commit. Freebuff independent review of that corrected commit is not recorded. |
| Build PASS | Recorded from Cursor-supplied evidence. |
| Authenticated UAT PASS | Recorded from Cursor-supplied evidence. ChatGPT did not execute it. |
| Regression paths | PDF, video, YouTube, quiz unlock, certificate, learner isolation and cleanup are recorded as tested. |
| Database / transaction | Not the defect class of N1 or R10. Disposable-data cleanup was tested. |
| Authorization / session | Learner isolation was tested. |
| Freebuff independent post-review | Not recorded for the corrected F-1 commit. Not claimed for PR #120 in this register. |
| ChatGPT final acceptance | Not recorded as CLOSED / ACCEPTED. Evidence review is recorded. |
| Merged | Yes. PR #120. Merge commit `0ecfe710ab3ae327049857e30528129aa4ef98a3`. |
| Register and change history | This register is updated here. `docs/elms/07_Change_History.md` was not in the authorized edit set. |

## 10. Production readiness dependency

Production Deployment Readiness remains DEFERRED until applicable UAT findings are closed or formally dispositioned, policy decisions are recorded, remediation is merged, documentation is current, and production-specific infrastructure and deployment controls are separately validated.

No production validation is claimed for Batch 01 or for any open finding in this register.

## 11. Coverage check

Reconstructed findings, each required once in sections 6 and 7: D3, D4, D5, D6, D7, D8, D9, D10, D11, D12, D13, R1, R2, R3, R4, R5, R6, R7, R8, R9, R10, R11, U1, U2, U3, U4, U5, U6, N1.

Count: 11 + 11 + 6 + 1 = 29.

Accepted baseline, not part of the 29: D1, D2.

Separate review finding, not part of the 29: F-1.
