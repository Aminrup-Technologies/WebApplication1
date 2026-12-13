# IR-2026Q4-004 — K119 December approval batch

**Type:** IR  
**Branch:** `ir/004-k119-december-approval`  
**Reported:** K119 AJAY YADAV cannot view or approve a handwritten December JOBID list.

## Verdict

The approval inbox predicates are unchanged. These jobs are missing because Close & Send never finished, or because the 72-hour lock closed the approval window after the earlier close.

| JOBID | LIVE state on 2026-12-13 | Action |
| --- | --- | --- |
| JOB261201849, JOB261202767, JOB261204117, JOB261205394, JOB261206087, JOB261207984, JOB261208709 | All manpower Exit. Still Permit Uploaded / Entry / code 3 / Active. Creator K104. Permit final upload Yes. Older than 72 hours. | Close to match Close & Send, and set the 24-hour shield |
| JOB261202130 | Closed by IR-2026Q4-001. `IsBlocked` set 2026-12-11 17:32. Still Pending. | Clear the block and set the 24-hour shield. Leave status Blocked |
| JOB261211045 | Out-Punch Done / Exit / Blocked, `IsBlocked` off, about 42 hours old | None — K119 can approve it now |

`JOBID_Status` stays **Blocked**. The approval list disables the JOBID button while status is Active, so the HR unblock that flips status to Active would hide the job again. `IsBlocked = 0` plus `UnblockedUntil` 24 hours ahead is what the approval page treats as an open window.

## Fix

Apply `scripts/ir-2026q4-004-k119-december-approval.sql` on **LIVE** (`ats_erp`). The script rolls back unless it closes exactly 7 jobs and shields exactly `JOB261202130`.

K119 should open **Jobs for Approval → December 2026** the same day and approve the eight shielded jobs plus `JOB261211045`. The shield lasts 24 hours from the script run.

## Apply result (2026-12-13)

Script committed on LIVE. Eight jobs are `Out-Punch Done` / `Exit` / code `4` / `Blocked` / `Pending` / `IsBlocked` off, with `UnblockedUntil` **2026-12-14 08:22:03**. `JOB261211045` was left unchanged (`UnblockedUntil` null, still inside the 72-hour window).

iTop **R-000333** (id 328) resolved (`bug fixed`) after PR #130 merged. Left at resolved.

## Documentation impact

N/A for module, architecture, and database schema. Operational script and this note only.
