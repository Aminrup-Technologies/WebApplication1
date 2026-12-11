# IR-2026Q4-001 — K119 approval inbox remediation

**Type:** IR  
**Branch:** `ir/001-k119-approval-inbox`  
**Reported:** K119 AJAY YADAV (In-Charge TSK) cannot see JOB261201113 / JOB261202130 for approval.

## Verdict

Approval inbox code predicates are correct. Issue is job state on LIVE, not `view_jobsforapproval` filters.

| JOBID | LIVE state | Action |
| --- | --- | --- |
| JOB261201113 | Already `Approved by Approver` / Exit / MSC 5 / Approved | **None** — correctly off the pending list |
| JOB261202130 | OUT complete; job **not** Closed & Sent (`Permit Uploaded` / Entry / MSC 3) | **Close job** to match Close & Send |

## Fix (this ticket)

1. Apply `scripts/ir-2026q4-001-close-job261202130.sql` on **LIVE** (DBA/ops).
2. Ask K119 to open Jobs for Approval for **December 2026** and confirm `JOB261202130` appears.
3. Prefer UI Close & Send on OUT page if still possible; use the script only when UI cannot complete the close.

## Apply result (2026-12-11)

Script ran successfully on LIVE. Measured after-state:

| Field | Value |
| --- | --- |
| JOB_Status | Out-Punch Done |
| EntryExit | Exit |
| MasterStatusCode | 4 |
| JOBID_Status | Blocked |
| Incharge_Approval | Pending |

Inbox predicate row for K119 + JOB261202130 returned as expected.

## Follow-up (separate ticket)

**IR-2026Q4-002** — Root cause: why Close & Send did not complete after last OUT on JOB261202130 (modal dismissed, failure, legacy page, etc.). Do not mix that investigation into this remediation PR.
