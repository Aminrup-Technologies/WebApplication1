/*
  IR-2026Q4-004 — Put K119 AJAY YADAV's December jobs back on the approval inbox
  and open a 24-hour approval shield.

  LIVE measured 2026-12-13:
  - Seven jobs: all manpower Exit, permit FinalUpldStatus=Yes, still
    Permit Uploaded / Entry / MasterStatusCode 3 / Active.
    Close & Send never ran (same miss as IR-2026Q4-001).
  - JOB261202130: closed by IR-2026Q4-001, then IsBlocked=1 at 2026-12-11 17:32.
    Inbox can open it; Approve is locked because the 72-hour window has passed.
  - JOB261211045: already Out-Punch Done / Exit / Blocked, IsBlocked=0, inside 72 hours.
    No change.

  Close writes match job_outpunch_v2 UpdateJOBTable1 when the permit is uploaded:
    JOBID_Status=Blocked, JOB_Status=Out-Punch Done, MasterStatusCode=4, EntryExit=Exit.
  Shield matches the approval page (UnblockedUntil in the future and IsBlocked=0)
  while leaving JOBID_Status=Blocked so the JOBID button stays enabled.
  Incharge_Approval stays Pending.

  Apply on LIVE (ats_erp) only. Do not run against atserp_uat.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRAN;

DECLARE @Close TABLE (JOBID varchar(50) NOT NULL PRIMARY KEY);
INSERT INTO @Close (JOBID) VALUES
    (N'JOB261201849'),
    (N'JOB261202767'),
    (N'JOB261204117'),
    (N'JOB261205394'),
    (N'JOB261206087'),
    (N'JOB261207984'),
    (N'JOB261208709');

IF EXISTS (
    SELECT 1
    FROM tbl_attendance a
    INNER JOIN @Close c ON c.JOBID = a.JOBID
    WHERE a.AttendanceStatus = N'Entry'
)
BEGIN
    ROLLBACK TRAN;
    RAISERROR(N'IR-2026Q4-004: an Entry punch is still open. Rolled back.', 16, 1);
    RETURN;
END

UPDATE j
SET j.JOBID_Status = N'Blocked',
    j.JOB_Status = N'Out-Punch Done',
    j.MasterStatusCode = N'4',
    j.EntryExit = N'Exit',
    j.IsBlocked = 0,
    j.BlockedTimestamp = NULL,
    j.UnblockedUntil = DATEADD(HOUR, 24, GETDATE())
FROM tbl_jobs j
INNER JOIN @Close c ON c.JOBID = j.JOBID
WHERE j.JOB_InchargeWrk = N'K119'
  AND j.JOB_Status = N'Permit Uploaded'
  AND j.EntryExit = N'Entry'
  AND j.MasterStatusCode = N'3'
  AND j.JOBID_Status = N'Active'
  AND j.Incharge_Approval = N'Pending'
  AND j.FinalUpldStatus = N'Yes'
  AND ISNULL(j.IsBlocked, 0) = 0;

IF @@ROWCOUNT <> 7
BEGIN
    ROLLBACK TRAN;
    RAISERROR(N'IR-2026Q4-004: expected 7 closes. Rolled back.', 16, 1);
    RETURN;
END

UPDATE tbl_jobs
SET IsBlocked = 0,
    BlockedTimestamp = NULL,
    UnblockedUntil = DATEADD(HOUR, 24, GETDATE())
WHERE JOBID = N'JOB261202130'
  AND JOB_InchargeWrk = N'K119'
  AND JOB_Status = N'Out-Punch Done'
  AND EntryExit = N'Exit'
  AND MasterStatusCode = N'4'
  AND JOBID_Status = N'Blocked'
  AND Incharge_Approval = N'Pending'
  AND IsBlocked = 1
  AND UnblockedUntil IS NULL;

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK TRAN;
    RAISERROR(N'IR-2026Q4-004: expected 1 shield row for JOB261202130. Rolled back.', 16, 1);
    RETURN;
END

SELECT JOBID, JOB_InchargeWrk, JOB_Status, EntryExit, MasterStatusCode, JOBID_Status,
       Incharge_Approval, IsBlocked, UnblockedUntil, FinalUpldStatus
FROM tbl_jobs
WHERE JOBID IN (
    N'JOB261201849', N'JOB261202767', N'JOB261204117', N'JOB261205394',
    N'JOB261206087', N'JOB261207984', N'JOB261208709', N'JOB261202130',
    N'JOB261211045'
)
ORDER BY JOBID;

COMMIT TRAN;
