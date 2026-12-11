/*
  IR-2026Q4-001 — Remediate JOB261202130 so it appears in Site In-Charge approval inbox.

  Context (LIVE measured 2026-12-11):
  - JOB_InchargeWrk = K119 (AJAY YADAV)
  - Attendance: no Entry rows left (OUT complete); SiteIncharge_Approval still Pending
  - Job still open: JOB_Status='Permit Uploaded', EntryExit='Entry', MasterStatusCode='3'
  - FinalUpldStatus='Yes' → Close & Send would set JOBID_Status='Blocked'
    (same rule as job_outpunch_v2.aspx.cs btn_FinalizeShift_Click)

  This script mirrors UpdateJOBTable1 close writes only:
    JOBID_Status, JOB_Status='Out-Punch Done', MasterStatusCode='4', EntryExit='Exit'
  Does NOT change Incharge_Approval (stays Pending for K119 approval).

  JOB261201113 is already Approved by Approver — no remediation in this script.

  Apply on LIVE only with DBA/ops approval. Reader MCP cannot run this UPDATE.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRAN;

-- Before
SELECT JOBID, JOB_InchargeWrk, JOB_Status, EntryExit, MasterStatusCode, JOBID_Status, Incharge_Approval, FinalUpldStatus, PermitUpload
FROM tbl_jobs
WHERE JOBID = N'JOB261202130';

-- Guarded close (same predicates as V2 UpdateJOBTable1)
UPDATE tbl_jobs
SET JOBID_Status = N'Blocked',
    JOB_Status = N'Out-Punch Done',
    MasterStatusCode = N'4',
    EntryExit = N'Exit'
WHERE JOBID = N'JOB261202130'
  AND MasterStatusCode = N'3'
  AND EntryExit = N'Entry'
  AND JOB_InchargeWrk = N'K119'
  AND Incharge_Approval = N'Pending';

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK TRAN;
    RAISERROR(N'IR-2026Q4-001: expected exactly 1 row closed for JOB261202130; rolled back.', 16, 1);
    RETURN;
END

-- After
SELECT JOBID, JOB_InchargeWrk, JOB_Status, EntryExit, MasterStatusCode, JOBID_Status, Incharge_Approval, FinalUpldStatus, PermitUpload
FROM tbl_jobs
WHERE JOBID = N'JOB261202130';

-- Inbox predicate check for K119 (should include this JOBID)
SELECT JOBID, JOB_Status, EntryExit, MasterStatusCode, Incharge_Approval
FROM tbl_jobs
WHERE JOB_InchargeWrk = N'K119'
  AND JOB_Status = N'Out-Punch Done'
  AND EntryExit = N'Exit'
  AND JOBID = N'JOB261202130';

COMMIT TRAN;
-- If reviewing first: change COMMIT to ROLLBACK and re-run after sign-off.
