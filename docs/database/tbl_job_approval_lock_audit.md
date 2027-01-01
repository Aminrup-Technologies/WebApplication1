# tbl_job_approval_lock_audit (script contract)

**Status:** Defined by [scripts/cr-2026q4-036-approval-lock-audit.sql](../../scripts/cr-2026q4-036-approval-lock-audit.sql). LIVE `ats_erp` apply on 2027-01-01: `OBJECT_ID` 477960779 (prompter SSMS). Column list below is the script contract.

**Ticket:** CR-2026Q4-036

## Purpose

Durable miss ledger for the 72-hour approval window. Text workflow logs are not the system of record for in-charge counts.

## Columns the script creates

| Column | Role |
| --- | --- |
| `Id` | Identity primary key |
| `JOBID` | Job that missed or was unlocked |
| `JOB_InchargeWrk` | Approver workman snapshot |
| `JOB_InchargeName` | Approver name snapshot |
| `EventType` | `WINDOW_MISSED_LOCK`, `ADMIN_UNLOCK`, `SHIELD_EXPIRED_RELOCK`, `LATE_APPROVAL` |
| `EventOn` | Event time |
| `ActorWrk` / `ActorName` | `SERVICE` or the Admin operator |
| `UnblockedUntil` | Shield timestamp copied from `tbl_jobs` at write time |
| `Detail` | Short event note |

Indexes: `(JOB_InchargeWrk, EventOn)` and `(JOBID, EventOn)`.

## Call sites

- `ATS_Aminrup` `JOBID_Blocker.BlockElapsedJobs` inserts `WINDOW_MISSED_LOCK` or `SHIELD_EXPIRED_RELOCK`
- `JobApprovalLock.WriteAuditForJob` from JOB360 unlock, HR Blocked JOBID unlock, approval page late decision, and miss-at-unlock
- `job_approval_scorecard.aspx.cs` reads counts and the trail (`AuthorizationService.IsAdmin()` only). Trail JOBID Date comes from `tbl_jobs.CreatedDate`. Blocked on is the latest lock/relock `EventOn`. Unblocked on is the latest `ADMIN_UNLOCK` `EventOn`. Month navigation keeps rows whose JOBID `CreatedDate` falls in the selected year and month.
- `job_360_view.aspx.cs` reads the same table for one JOBID on the Logs tab (`AuthorizationService.IsAdmin()` only)

No stored procedure.
