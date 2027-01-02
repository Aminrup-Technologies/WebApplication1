# JOBID

**Baseline:** `v2.1.0-jobid-remediation` (`a75bb1e`) operational freeze; program root `v2.2.3-governance-final`.  
**This page is a wrapper.** Canonical lifecycle evidence: [`JOBID_LIFECYCLE_FUNCTIONAL_AUDIT.md`](../JOBID_LIFECYCLE_FUNCTIONAL_AUDIT.md). Do not fork predicates here.

## Purpose

Create → IN-Punch → Permit Upload → OUT-Punch → Close & Send → Approval. V2 pages own writes. JOB360 is the admin cockpit (CR-009 closed). Supervisor wizard is presentation-only Phase A (CR-001 certified).

## Users

Supervisors (creator `WORKMAN`), Site In-Charge (approval), JOB360 Admin/Office Staff for override chrome (`CanAccess(JOB360_OVERRIDE)`).

## Navigation

| Step | Page |
| --- | --- |
| Hub | `jobs_and_manpower_v2.aspx` |
| Create | `create_jobid_v2.aspx` |
| IN | `job_inpunch_v2.aspx` |
| Permit | `job_permitupload_v2.aspx` |
| OUT / Close & Send | `job_outpunch_v2.aspx` (`btn_FinalizeShift`) |
| Approval | `view_jobsforapproval.aspx` / related |
| Admin | `job_360_view.aspx` |
| 72h unlock / scorecard | `jobapp_controller.aspx` / `job_approval_scorecard.aspx` (Admin `IsAdmin()`) |
| Wizard shell | `supervisor_wizard.aspx` |

## Workflow

Frozen path (**Verified** audit + `JobStatusConstants`):

`EntryExit` `Created` → `Entry` → `Exit`. Codes `1` (create) / `3` (IN) / `4` (closed) / `5` (approved). `JOB_Status` Close & Send = `Out-Punch Done`. Permit-before-IN is **not** a required gate (UAT-006).

```mermaid
flowchart LR
    C[Create] --> I[IN-Punch]
    I --> P[Permit]
    P --> O[OUT]
    O --> X[Close and Send]
    X --> A[Approval]
```

## Inputs / Outputs

Encoded `jobid` query string on V2 hops (`JobIdCodec` / `create_jobid_v2.EncodeJobID`). JOB360 inbound `?jobid=` stays **raw**. Base64 is not authorization.

## Database

Call contracts only (SP **bodies not in repo** — audit limitation): `SP_InsertInto_JOBSTable`, attendance punch SPs. Table `tbl_jobs` is referenced throughout JOBID docs. `ExitClosedOn` and `tbl_job_approval_lock_audit` come from `scripts/cr-2026q4-036-approval-lock-audit.sql`; they are not live-catalog claims until that script is applied.

CR-2026Q4-036: the 72-hour approval clock starts at Exit (`ExitClosedOn`). Windows service `ATS_Aminrup` locks Exit jobs whose approval is still Pending/Returned after the window, honouring `UnblockedUntil`. Admin unlock from JOB360 or `jobapp_controller.aspx` clears `IsBlocked`, sets `UnblockedUntil` +24h, and leaves `JOBID_Status='Blocked'`. Miss counts live on the Admin scorecard. Audit-trail JOBID on `job_approval_scorecard.aspx` links to `job_360_view.aspx?jobid=` with the raw JOBID. Refresh reloads the counts and trail with the current filters. The trail also shows JOBID Date (`tbl_jobs.CreatedDate`), Blocked on (latest `WINDOW_MISSED_LOCK` / `SHIELD_EXPIRED_RELOCK`), and Unblocked on (latest `ADMIN_UNLOCK`). Month navigation matches `manage_jobid_v2.aspx` and filters both grids by `YEAR/MONTH` of JOBID `CreatedDate`.

CR-FY2627Q4-003: `job_360_view.aspx` has a **Logs** tab after Admin. The lifecycle grid reads `~/Logs/Job_Workflow_Logs/{JOBID}.txt` on the current IIS host. The block/unblock grid reads `tbl_job_approval_lock_audit` for that JOBID and is visible only when `AuthorizationService.IsAdmin()` is true. The Admin tab milestone timeline is unchanged.

CR-FY2627Q4-004: after a successful JOB360 write, `job_360_view.aspx` appends `JobWorkflowLogger.LogAction` for that JOBID so the Logs lifecycle grid can show the event. Covered writes include attendance edit/add (already logged), core details, worker invalidate, permit download, Exit 72h unlock, non-Exit unblock, permit bypass, reset to created, cancel/void, delete, fix & resubmit, force OUT-punch, and approval rollback. Hop redirects and Raw Inspector stay off the lifecycle file.

CR-FY2627Q4-005: other transactional pages that write `tbl_jobs`, `tbl_attendance`, or `tbl_jobspermit` also append `JobWorkflowLogger.LogAction` after a successful write, so those events can appear on the same JOB360 Logs lifecycle grid. This includes V1 create/permit/IN/OUT, attach manpower, V1 job details, remaining approval-page writes, swap date, HR 72h unlock, approval-list delete/status swap, supply memo, CSM TBT/SOP link, legacy manage/delete, monthly attendance edit, and TBT-approval attendance wipe. `ATS_Aminrup` lock/relock remains on the block/unblock audit grid.

CR-FY2627Q4-006: legacy JOB create and lifecycle URLs redirect to the `_v2.aspx` twins. `create_jobid.aspx`, `job_permitupload.aspx`, `job_inpunch.aspx`, `job_outpunch.aspx`, `jobs_and_manpower.aspx`, `manage_jobid.aspx`, and `view_jobdetails.aspx` no longer run the V1 workflow. Punch/permit redirects encode a raw `JOB…` id for the V2 Base64 contract. V2 “Switch to OLD Version” buttons are removed. Approval, JOB360, scorecard, and `swap_jobdate.aspx` stay.

CR-FY2627Q4-010: V2 IN-Punch and OUT-Punch inbox `CreatedDate` windows stay 3 days by default. If the creator has an active `tlb_Backdate_Exceptions` row, the window becomes `Max_Backdate_Days` when that value is greater than 3. Creator and `JOBID_Status='Active'` stay. Permit inbox stays 3 days. Hub KPI 3-day meanings stay. JOB360 **Add Manpower** remains available to `JOB360_OVERRIDE` after the 3-day hop lockout, including backdated jobs that are not on the default IN-Punch inbox.

IR-FY2627Q4-005: JOB360 Lookup keeps the Add Manpower modal open after the postback. The page defines `showPNotify` so the lookup notice can run, then `$('#modalAddManpower').modal('show')` reopens the modal with the looked-up worker.

## Security

- Session presence on pages; JOB360 chrome via `AuthorizationService.CanAccess(JOB360_OVERRIDE)` (Admin **or** Office Staff).
- `create_jobid.aspx.cs` / `_v2` still compare `USERTYPE` Site Staff / Office Staff for WO/region — **Verified** baseline scan; do not add more.
- Overlay does not replace inbox SQL.

## Dependencies

`JobIdCodec`, `JobStatusConstants`, `NotificationHelper` (CR-010). Security Foundation does not change JOB writes.

## Known issues

See audit UAT IDs (006, 021, 029, 040, 035, …). Cancel codes `'6'` / `'0'` declared on constants; Cancel SQL stays literal.

## Change history

| Ref | What |
| --- | --- |
| #59–#65 | Remediation; tag `v2.1.0-jobid-remediation` |
| CR-009 | JOB360 cockpit |
| CR-010 | Shared helpers |
| CR-001 Phase A | Wizard shell `238bd2f` |
| CR-2026Q4-036 | Exit stamp, 72h service lock, Admin unlock, approval-window audit |
| SR-FY2627Q4-030 | Scorecard Refresh reloads counts and trail with current filters |
| CR-FY2627Q4-001 | Scorecard trail shows JOBID Date, Blocked on, and Unblocked on |
| CR-FY2627Q4-002 | Scorecard month navigation filters by JOBID `CreatedDate` |
| CR-FY2627Q4-003 | JOB360 Logs tab: lifecycle file grid and Admin-only block/unblock audit grid |
| CR-FY2627Q4-004 | JOB360 Admin writes append lifecycle log rows for the Logs tab |
| CR-FY2627Q4-005 | Other JOB-table writers append lifecycle log rows for the Logs tab |
| CR-FY2627Q4-006 | Legacy JOB create/lifecycle URLs redirect to `_v2.aspx` |
| CR-FY2627Q4-010 | HR backdate exception widens V2 IN/OUT inbox `CreatedDate`; JOB360 Add Manpower stays after 3-day lockout |
| IR-FY2627Q4-005 | JOB360 Add Manpower Lookup keeps the modal open after the worker notice |
| Roadmap | `JOBID_V2.2_ROADMAP.md` (label `jobid-v2.2`, not Security Foundation v2.2) |
