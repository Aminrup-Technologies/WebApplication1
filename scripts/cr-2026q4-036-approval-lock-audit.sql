/*
  CR-2026Q4-036 — Exit stamp + approver non-compliance audit.

  Apply on the target ATS catalog before deploying the ERP / service build.
  Idempotent: safe to re-run.
*/

SET NOCOUNT ON;

IF COL_LENGTH('dbo.tbl_jobs', 'ExitClosedOn') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_jobs ADD ExitClosedOn datetime NULL;
END
GO

/* One-time backfill for jobs already Exit. Prefer last OUT LastModified, then CreatedDate.
   Ongoing closes write ExitClosedOn at Close & Send / Force OUT / resend. */
UPDATE j
SET j.ExitClosedOn = COALESCE(a.LastOut, j.CreatedDate)
FROM dbo.tbl_jobs j
OUTER APPLY (
    SELECT MAX(t.LastModified) AS LastOut
    FROM dbo.tbl_attendance t
    WHERE t.JOBID = j.JOBID
      AND (t.DeleteStatus = 0 OR t.DeleteStatus IS NULL)
) a
WHERE j.EntryExit = N'Exit'
  AND j.ExitClosedOn IS NULL;
GO

IF OBJECT_ID(N'dbo.tbl_job_approval_lock_audit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_job_approval_lock_audit (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        JOBID nvarchar(50) NOT NULL,
        JOB_InchargeWrk nvarchar(50) NULL,
        JOB_InchargeName nvarchar(200) NULL,
        EventType nvarchar(40) NOT NULL,
        EventOn datetime NOT NULL CONSTRAINT DF_job_approval_lock_audit_EventOn DEFAULT (GETDATE()),
        ActorWrk nvarchar(50) NULL,
        ActorName nvarchar(200) NULL,
        UnblockedUntil datetime NULL,
        Detail nvarchar(500) NULL
    );

    CREATE INDEX IX_job_approval_lock_audit_Incharge
        ON dbo.tbl_job_approval_lock_audit (JOB_InchargeWrk, EventOn);

    CREATE INDEX IX_job_approval_lock_audit_JOBID
        ON dbo.tbl_job_approval_lock_audit (JOBID, EventOn);
END
GO
