# IR-2026Q4-002 — Close & Send not completed after OUT

**Type:** IR  
**Branch:** `ir/002-close-send-after-out`  
**Trigger:** IR-2026Q4-001 — JOB261202130 had all OUTs done but stayed `Permit Uploaded` / `Entry` / MSC `3`, so K119 never saw it for approval.

## Root cause

V2 OUT (`job_outpunch_v2`) required an explicit **Close & Send** after the last OUT (UAT-029 confirm modal). Legacy `job_outpunch` auto-ran `UpdateJOBTable1` when pending OUT hit zero.

If the supervisor finished OUTs and left without Close & Send (Review Again, dismiss, navigate away), the job stayed open. Approval inbox correctly requires `JOB_Status='Out-Punch Done' AND EntryExit='Exit'`.

### Evidence (LIVE, 2026-12-11)

| Fact | Value |
| --- | --- |
| JOB261202130 creator | K104 SUSHANTA MANDAL |
| In-charge | K119 AJAY YADAV |
| Attendance before IR-001 fix | 1 row, `AttendanceStatus=Exit` (0 Entry) |
| Job before IR-001 fix | `Permit Uploaded` / Entry / MSC 3 / Pending |
| Pattern | Many other Active MSC3/Entry jobs with **no** Entry attendance (same orphan class; several also K104→K119) |

Inbox predicates were not the bug; **close never ran**.

## Resolution (code)

In `job_outpunch_v2.aspx.cs`:

1. When `CheckforPendingOUT == 0`, call **`TryCloseShiftForApproval`** (same writes as Close & Send / legacy: Out-Punch Done / MSC 4 / Exit / Blocked|Active).
2. Keep Close & Send as **retry** if auto-close cannot run.
3. Clearer modal/banner copy: Review Again does **not** send for approval.
4. Defer confirm-modal script slightly so it is not lost on the same postback as PNotify.

Selecting a stuck job on the OUT page (still MSC 3 / Entry, all OUTs done) will also auto-close on bind via `CheckPendingOUT`.

## Ops note

Existing orphans can be closed by re-opening each JOBID on OUT V2 (auto-close) or with a guarded SQL close (same pattern as `scripts/ir-2026q4-001-close-job261202130.sql`). Do not bulk-update without ops sign-off.

## Related

- IR-2026Q4-001 remediation for JOB261202130
- `docs/JOBID_LIFECYCLE_FUNCTIONAL_AUDIT.md` — approval after Close & Send
