# CR-2026Q4-036 — 72h approval lock, admin unlock, and approver non-compliance audit

**Status:** Implementation authorized 2026-12-31. Code on `cr/036-72h-approval-lock-audit`. LIVE `ats_erp` schema apply verified 2027-01-01 (234744/234744 Exit jobs stamped). UAT apply and ERP/service deploy still pending.  
**Type:** CR  
**Opened:** 2026-12-31  
**Related diagnosis:** IR-2026Q4-007  
**Baseline:** JOBID V2 freeze; approval today is `JOB_Status='Out-Punch Done'` AND `EntryExit='Exit'`.

## Objective

1. The Windows service `ATS_Aminrup` is the locker for JOBIDs that pass the 72-hour approval window **after** the supervisor has marked the job Exit.
2. Admin can unlock from JOB360 and from the HR **Blocked JOBID** page (`jobapp_controller.aspx`).
3. Unlock keeps a durable history of which in-charge missed the window, how many times, and the later unlock / re-lock / late-approval trail.
4. Only Admin can see the scorecard.

## Confirmed decisions (2026-12-31)

| Topic | Decision |
| --- | --- |
| Clock start | 72 hours start when the supervisor marks **Exit**, not `CreatedDate` |
| Unlock owner | **Both** JOB360 and HR Blocked JOBID page |
| Unlock write | `IsBlocked=0`, `UnblockedUntil = +24 hours`, leave `JOBID_Status='Blocked'` so the approver can open the job |
| Non-compliance count | Count **all**: first lock after a missed window; each re-lock after a 24-hour shield expires; late approval after unlock still counts as a miss |
| Audit store | New SQL table is **necessary** for counts by in-charge. Text files are not enough |
| Scorecard | **Admin only** (`AuthorizationService.IsAdmin()`, `USERTYPE == Admin`) |

## Target runtime

```text
Close & Send (Exit)
  → 72h approval window starts at Exit stamp
  → if still Pending/Returned and window elapsed: service sets IsBlocked=1
  → Admin unlock (JOB360 or HR page): IsBlocked=0, UnblockedUntil=+24h, JOBID_Status stays Blocked
  → in-charge may approve/reject during the shield
  → if shield expires still unapproved: service re-locks; another miss is counted
  → late approval after unlock remains a recorded miss
```

## Implementation artifacts

| Artifact | Role |
| --- | --- |
| `scripts/cr-2026q4-036-approval-lock-audit.sql` | Adds `tbl_jobs.ExitClosedOn`, backfills existing Exit rows, creates `tbl_job_approval_lock_audit` |
| `WebApplication1/App_Code/JobApprovalLock.cs` | Clock, shield, unlock write, audit insert |
| Close & Send / Force OUT / resend | Stamp `ExitClosedOn` |
| `jobapprovalpage.aspx.cs` | 72h test uses Exit stamp + shield; late decision writes `LATE_APPROVAL` |
| JOB360 / `jobapp_controller.aspx` | Admin unlock leaves `JOBID_Status='Blocked'` and writes `ADMIN_UNLOCK` |
| `job_approval_scorecard.aspx` | Admin-only counts and trail |
| Sibling `ATS_Aminrup` `JOBID_Blocker.cs` | Valid Exit-based lock SQL; audit inserts |

Apply the SQL script on the target catalog **before** deploying the ERP or service build. LIVE `ats_erp` apply was verified on 2027-01-01.

Historical backfill uses last OUT `LastModified`, then `CreatedDate`. Ongoing closes write `ExitClosedOn` at Close & Send. `MAX(tbl_attendance.LastModified)` is last OUT, not Close & Send.

## Out of scope until a later decision

- Office Staff seeing the scorecard
- Changing Create → IN → Permit → OUT → Close → Approval order
- Using text logs as the compliance system of record

## Authorization remaining

- SQL apply on UAT
- ERP and service binary deploy

iTop UserRequest is not required for this CR (prompter, 2027-01-01).
