# e-LMS

- **Status:** As-built module reference for baseline `feature/elms-admin-hr-visibility` @ `552d62ed95cff5187761a5dacc6cf0380e224523`.
- **Implementation:** ASP.NET WebForms under `WebApplication1/bussiness/production/`, master `webmaster.Master`, data access `LmsStore.cs`, authorization via `AuthorizationService` / `LmsStore.CanAdminister` / `LmsStore.CanAssign`.
- **Schema scripts:** [create_lms_module.sql](../../scripts/create_lms_module.sql), [enable_lms_role_visibility.sql](../../scripts/enable_lms_role_visibility.sql). Tables exist only after the create script is applied. This page describes source behavior; it is not a live-database catalog.
- **Historical decisions:** [e-LMS Phase-1 blueprint](e-lms-phase1-blueprint.md) (superseded for current behavior by this page).
- **Auth overview:** [authorization-flow.md](../architecture/authorization-flow.md).

## Purpose

Courses contain topics. Each topic has content (`PDF`, `Video`, `Image`, or `Embed`) and one or more quiz questions (`Single`, `Multi`, or `TrueFalse`). Learners complete a content milestone, then take the quiz. A pass issues a topic certificate; when every active topic in the course is passed, a course certificate is issued. Learners are `tbl_Employee_Mustertable` rows keyed by `WorkmanSL` (Session `WORKMAN`).

## Pages

| Page / handler | Role |
| --- | --- |
| `lms_home.aspx` | Landing page. My Learning for every authenticated employee; Assign tile when `CanAssign()`; Courses tile when `CanAdminister()`. Shows open-topic badge and, for admins, course count. |
| `lms_mylearning.aspx` | Current employee's topics and course certificates. Calls `MyTopics`, which refreshes enrollments first (see Assignment). |
| `lms_learn.aspx` | Learner player: server-derived content mode, progress POSTs, quiz after content completion. Own `WorkmanSL` + enrollment only. |
| `lms_progress.ashx` | POST progress endpoint. Session identity, progress token, referrer-host, then `RecordMilestone`. |
| `lms_certificate.aspx` | Streams an iTextSharp PDF for a certificate id owned by the current `WorkmanSL`, or any id when `CanAdminister()`. |
| `lms_admin.aspx` | Course, topic, question, option, and content administration. `CanAdminister()` only. |
| `lms_assign.aspx` | Assignment rules, preview, exclusions, enrollment refresh. `CanAssign()`. |

There is no MVC, SPA, or API-first surface. Pages are WebForms postbacks plus one `.ashx` handler.

## Authorization and visibility

| Capability | Code / check | Who |
| --- | --- | --- |
| My Learning / Home | Master sidebar for authenticated users; LMS pages still call `EnsureLoggedIn` | Authenticated employees who also satisfy the LMS session contract |
| Courses (authoring) | `LmsStore.CanAdminister()` → `CanAccess(LMS_ADMIN)` | `USERTYPE = Admin` **or** overlay `LMS_ADMIN` |
| Assign | `LmsStore.CanAssign()` → `CanAdminister() \|\| CanAccess(LMS_HR)` | Admin / `LMS_ADMIN`, or overlay `LMS_HR` |
| Any certificate PDF | `CanAdminister()` on certificate lookup | Same as Courses |
| Own certificate / own topics | Session `WORKMAN` filter | Learner |

- **`LMS_ADMIN`:** `AuthorizationService.CanAccess` returns true when `USERTYPE` is Admin (short-circuit), otherwise when the permission overlay grants the code. Used for authoring, assign (via `CanAdminister`), and any-certificate access.
- **`LMS_HR`:** Overlay only. No Admin USERTYPE short-circuit on `CanAccess(LMS_HR)`. HR does **not** get course authoring; assign-only via `CanAssign()`.
- **Sidebar (`webmaster.Master`):** After `ApplyPermissions`, code forces `eLMS`, Home, and My Learning visible for authenticated users according to the master's existing session/permission logic. Courses + Assign when `CanAdminister()`; Assign only when `CanAssign()` without administer. Hiding a menu item does not block a direct URL; page ACL still applies.
- **Page-level session guard:** LMS pages call `LmsStore.EnsureLoggedIn`, which requires six session keys (`USERID`, `RolePermissionDB`, `UserRoleDB`, `USERNAME`, `WORKMAN`, and `REGION`). That check is not identical to the master sidebar visibility path. Sidebar visibility therefore does not guarantee page access when the LMS session requirements are incomplete. This is an existing ERP session-contract distinction, not a new defect.
- **Page ACL:** `lms_admin` re-checks `CanAdminister()` on load and actions. `lms_assign` re-checks `CanAssign()`. Learner queries filter on Session `WorkmanSL`.

Optional sidebar pack inserts (`eLMS-Admin` / `eLMS-HR`) remain commented in the SQL scripts; page ACL does not depend on them.

### Enable on a database

1. Deploy the web app.
2. Apply [create_lms_module.sql](../../scripts/create_lms_module.sql) (creates tables; seeds `LMS_ADMIN` / `LMS_HR` into `tlb_permissions` only if that table already exists).
3. Run [enable_lms_role_visibility.sql](../../scripts/enable_lms_role_visibility.sql) dry-run (`@ApplyChanges = 0`), then apply (`= 1`) after setting `@HrWorkmen` / `@AdminWorkmen`. The script defaults `@HrWorkmen` to sample codes — clear or edit before apply.
4. Wait up to **5 minutes** for overlay cache TTL (`PermissionRepository.CacheTtlMinutes`), or recycle the app pool.
5. Smoke: any user → e-LMS → My Learning; Admin or overlay `LMS_ADMIN` → Courses + Assign; overlay `LMS_HR` → Assign only.

Platform Admins do not need an overlay row for `LMS_ADMIN`. Non-Admin authors need `LMS_ADMIN`. HR assigners need `LMS_HR`.

## Content and questions

**Topic content types:** `PDF`, `Video`, `Image`, `Embed`.

- Content is an absolute **https** URL (YouTube hosts get a native player) or a stored upload path under `/erp_images/Lms/`.
- Uploads (admin only): max **200 MB** by `ContentLength`; extensions allowlisted — `.pdf`; video `.mp4`, `.webm`, `.ogg`, `.m4v`; image `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`. Stored as `yyyyMMddHHmmss_` + first 8 hex chars of a GUID + extension in `~/erp_images/Lms`. Upload overrides link and sets `ContentType` from extension.
- Player mode is derived server-side (`PlayerKind`): youtube, video, image, pdf, or embed. Client-supplied mode is replaced with the persisted mode on progress recording (R10).

**Question types:** `Single` (default), `Multi`, `TrueFalse`.

| Type | App rules |
| --- | --- |
| `Single` | 2–5 options, exactly one correct |
| `Multi` | 2–5 options, at least one correct |
| `TrueFalse` | Exactly two options (True/False), exactly one correct |

A topic stays inactive until content is valid and every active question is valid for its type. Question save/delete and rule save use SQL transactions. Question delete (D4) locks the question by `Id` + `TopicId` + `IsActive`, deletes options and the question with count checks, then may deactivate the topic if it becomes invalid.

## Assignment and enrollment

- **Within one rule:** filled org filters and (if present) explicit employee codes are ANDed. Null filter columns are wildcards. A rule with no filters and no employee codes is rejected.
- **Across rules on a course:** matching any active rule enrolls the employee (OR via `DISTINCT` insert).
- **Filters:** `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, `Worksite_Code`, plus optional `WorkmanSL` codes on `tbl_lms_rule_employee`. Department is not a filter.
- **Active employees only:** `WorkStatus = 'Active'`. Inactive or unknown codes are rejected on save/preview.
- **Exclusions:** `tbl_lms_assignment_exclude` blocks **future** enrollment inserts. Existing enrollments, attempts, and certificates are not removed.
- **Additive refresh:** `RefreshEnrollments` inserts missing enrollments only (and ensures topic progress rows). It does not un-enroll. No scheduler is implemented.
- **Preview:** `MatchEmployees` uses `SELECT TOP 200`. The displayed match count is therefore capped at 200.
- **My Learning side effect:** `MyTopics(workman)` calls `RefreshEnrollments(0, workman)` first. Opening My Learning can therefore **write** enrollment and progress rows for the current employee across matching active courses.

## Progress and learning

1. Opening a topic marks content opened and moves enrollment toward InProgress when applicable.
2. The browser POSTs progress to `lms_progress.ashx` with topic id, reported percent, mode, and the session progress token.
3. **Video / YouTube:** if reported percent advances, next progress is `min(reported, stored + 10)` per accepted call. No server watch-time attestation; increments are event/call based.
4. **PDF / image / embed:** server ignores client percent; after a **4-second** throttle on `ProgressUpdatedOn`, progress steps by about `round(100 * 5 / MinViewSeconds)` (minimum 1), capped at 100.
5. When progress reaches `MilestonePercent` (default 90), `ContentCompletedOn` is set. The quiz panel unlocks only after that.

## Quiz and scoring

- Quiz is available only after content completion.
- Posted option ids are filtered to valid options for each question. A question is correct only on **exact option-set equality** with the correct set (no partial credit for Multi).
- Score = rounded `100 * right / scoredQuestionCount` (half away from zero). Pass when score ≥ topic `PassPercent` (default 80).
- Attempt, answers, progress update, certificates, and enrollment status run in one transaction. Unanswered scored questions store `OptionId` NULL.
- **`BestScore`** on topic progress is the maximum score ever recorded (never decreases). `PassedOn` / Passed status stick once earned.
- Retakes are allowed. Correct options are not rendered on the quiz page.

## Certificates

- **Topic certificate:** on pass, upsert by learner + topic. `ScorePercent` is the **latest passing attempt** score (not `BestScore`).
- **Course certificate:** issued when every active topic has `PassedOn`. `ScorePercent` is the rounded average of **`BestScore`** over those passed active topics.
- Number format `LMS-yyyy-#####` under lock. PDF built with **iTextSharp** in `lms_certificate.aspx.cs`.
- Ownership: `WorkmanSL` match, or `CanAdminister()` bypass. Unauthorized requests look like “not found.”

## Security controls (confirmed in source)

| Control | Where |
| --- | --- |
| Page-level Admin/HR checks | `lms_admin` / `lms_assign` |
| Learner data scoped to Session `WORKMAN` | `MyTopics`, `LearnerTopic`, certificate owner filter |
| Certificate ownership + Admin bypass | `LmsStore.Certificate` |
| Parameterized SQL | `LmsStore` |
| Transactions | Question save/delete, rule save, attempt submit |
| D4 question delete ownership / lock / counts | `DeleteQuestion` |
| N1 `msg` HTML encoding | `lms_admin`, `lms_assign` query-string messages; quiz question text via `<%#:` |
| R10 persisted content-mode derivation | `RecordMilestone` overrides client mode |
| D10 `ViewStateUserKey` | `lms_admin`, `lms_assign`, `lms_learn` set to `Session.SessionID` |
| D10 progress token | 32-byte cryptographically secure token in Session `LMS_PROGRESS_TOKEN`; submitted on progress POST; constant-time compare before recording |
| Progress handler gates | POST only; referrer host must match request host; session identity; persisted-mode check |

### Verification limitations (not confirmed)

Do not treat these as proven safe or as confirmed defects:

- `RadioButtonList` / `CheckBoxList` option-text HTML encoding has not been verified.
- Static-file reachability of `/erp_images/Lms/*` has not been verified (do not claim direct access is blocked).
- D10 does **not** implement Origin validation, per-request token rotation, or explicit SameSite cookie settings in this module.
- No runtime, browser, or UAT verification is claimed here.
- Live database catalog has not been queried from this documentation pass.

## Operational dependencies and limitations

**Dependencies / prerequisites**

- Upload directory `erp_images/Lms` must exist or be creatable; the app pool needs write permission.
- iTextSharp for certificate PDFs.
- ASP.NET / IIS request-size limits must allow large uploads for the 200 MB app check to be reachable; this documentation does not assert a deployed host limit.
- Overlay grants cache for 5 minutes unless the app pool is recycled.

**Known limitations (not implemented)**

- No enrollment scheduler.
- No email / WhatsApp assignment notifications.
- No department targeting, Microsoft Graph / OneDrive integration, or Excel question import.
- No verified watch-time attestation or continuous playback monitoring.
- Assignment preview capped at 200 employees.
- Embed hosts may refuse iframe embedding.
- Stopping a rule match does not remove existing enrollments, attempts, or certificates.
