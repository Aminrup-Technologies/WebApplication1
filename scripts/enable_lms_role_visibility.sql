-- When: 2026-12-03
-- Why: Enable e-LMS Admin/HR visibility after source ships LMS_HR + universal My Learning.
-- What: Idempotent catalog ensure for LMS_HR; optional overlay grants; optional sidebar packs.
--
-- Prerequisite: scripts/create_lms_module.sql already applied (LMS tables + LMS_ADMIN).
-- My Learning is always shown in webmaster.Master for authenticated users — no learner pack.
--
-- Default is dry-run (@ApplyChanges = 0). Set @ApplyChanges = 1 to insert.
-- Edit @HrWorkmen / @AdminWorkmen before applying grants.
-- Does not CREATE LMS tables. No DROP. No DELETE. No muster updates.

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @ApplyChanges BIT = 0; -- 0 = report only; 1 = insert missing rows

-- Comma-separated WorkmanSL lists (empty = skip that grant set).
-- UAT smoke targets: J1 (Office Staff, already has LMS_ADMIN), J8 (Admin short-circuit).
DECLARE @HrWorkmen    NVARCHAR(4000) = N'J1,J8';
DECLARE @AdminWorkmen NVARCHAR(4000) = N''; -- non-Admin staff who need LMS_ADMIN overlay

IF OBJECT_ID(N'dbo.tlb_permissions', N'U') IS NULL
   OR OBJECT_ID(N'dbo.tlb_employee_permissions', N'U') IS NULL
BEGIN
    RAISERROR(N'Overlay tables missing. Run scripts/create_permission_overlay.sql first.', 16, 1);
    RETURN;
END

IF OBJECT_ID(N'dbo.tbl_lms_course', N'U') IS NULL
BEGIN
    RAISERROR(N'e-LMS tables missing. Run scripts/create_lms_module.sql first.', 16, 1);
    RETURN;
END

/* ---- 1) Catalog: LMS_ADMIN (ensure) + LMS_HR (new) ---- */
IF NOT EXISTS (SELECT 1 FROM dbo.tlb_permissions WHERE PermissionCode = N'LMS_ADMIN')
BEGIN
    IF @ApplyChanges = 1
    BEGIN
        INSERT INTO dbo.tlb_permissions (PermissionCode, Name, Module, Description, IsActive)
        VALUES (N'LMS_ADMIN', N'e-LMS Admin', N'eLMS', N'Create courses, questions, and assignment rules.', 1);
        SELECT N'LMS_ADMIN' AS PermissionCode, N'INSERTED' AS Action;
    END
    ELSE
        SELECT N'LMS_ADMIN' AS PermissionCode, N'PLANNED_INSERT' AS Action;
END
ELSE
    SELECT N'LMS_ADMIN' AS PermissionCode, N'EXISTS' AS Action;

IF NOT EXISTS (SELECT 1 FROM dbo.tlb_permissions WHERE PermissionCode = N'LMS_HR')
BEGIN
    IF @ApplyChanges = 1
    BEGIN
        INSERT INTO dbo.tlb_permissions (PermissionCode, Name, Module, Description, IsActive)
        VALUES (N'LMS_HR', N'e-LMS HR', N'eLMS', N'Assign courses and manage enrollments. No course authoring.', 1);
        SELECT N'LMS_HR' AS PermissionCode, N'INSERTED' AS Action;
    END
    ELSE
        SELECT N'LMS_HR' AS PermissionCode, N'PLANNED_INSERT' AS Action;
END
ELSE
    SELECT N'LMS_HR' AS PermissionCode, N'EXISTS' AS Action;

SELECT PermissionCode, Name, Module, IsActive, Id
FROM dbo.tlb_permissions
WHERE PermissionCode IN (N'LMS_ADMIN', N'LMS_HR')
ORDER BY PermissionCode;

/* ---- 2) Optional direct overlay grants ---- */
;WITH Split AS
(
    SELECT LTRIM(RTRIM(value)) AS WorkmanSL, N'LMS_HR' AS PermissionCode
    FROM STRING_SPLIT(@HrWorkmen, N',')
    WHERE LTRIM(RTRIM(value)) <> N''
    UNION ALL
    SELECT LTRIM(RTRIM(value)), N'LMS_ADMIN'
    FROM STRING_SPLIT(@AdminWorkmen, N',')
    WHERE LTRIM(RTRIM(value)) <> N''
),
Planned AS
(
    SELECT s.WorkmanSL, s.PermissionCode, p.Id AS PermissionId
    FROM Split s
    INNER JOIN dbo.tlb_permissions p ON p.PermissionCode = s.PermissionCode AND p.IsActive = 1
)
SELECT
    pl.WorkmanSL,
    e.LoginID,
    e.FullName,
    e.User_RoleType,
    pl.PermissionCode,
    CASE
        WHEN ep.WorkmanSL IS NOT NULL THEN N'SKIP_EXISTS'
        WHEN @ApplyChanges = 1 THEN N'INSERTED'
        ELSE N'PLANNED_INSERT'
    END AS Action
FROM Planned pl
LEFT JOIN dbo.tbl_Employee_Mustertable e ON e.WorkmanSL = pl.WorkmanSL
LEFT JOIN dbo.tlb_employee_permissions ep
    ON ep.WorkmanSL = pl.WorkmanSL AND ep.PermissionId = pl.PermissionId
ORDER BY pl.PermissionCode, pl.WorkmanSL;

IF @ApplyChanges = 1
BEGIN
    ;WITH Split AS
    (
        SELECT LTRIM(RTRIM(value)) AS WorkmanSL, N'LMS_HR' AS PermissionCode
        FROM STRING_SPLIT(@HrWorkmen, N',')
        WHERE LTRIM(RTRIM(value)) <> N''
        UNION ALL
        SELECT LTRIM(RTRIM(value)), N'LMS_ADMIN'
        FROM STRING_SPLIT(@AdminWorkmen, N',')
        WHERE LTRIM(RTRIM(value)) <> N''
    )
    INSERT INTO dbo.tlb_employee_permissions (WorkmanSL, PermissionId)
    SELECT s.WorkmanSL, p.Id
    FROM Split s
    INNER JOIN dbo.tlb_permissions p ON p.PermissionCode = s.PermissionCode AND p.IsActive = 1
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.tlb_employee_permissions ep
        WHERE ep.WorkmanSL = s.WorkmanSL AND ep.PermissionId = p.Id
    );
END

/* ---- 3) Optional sidebar packs (chrome only; My Learning is universal) ----
   Uncomment and set @ApplySidebar = 1 if you want RolePermissionDB packs
   eLMS-Admin / eLMS-HR in tlb_EmployeePermissions. Overlay still gates URLs.

DECLARE @ApplySidebar BIT = 0;
IF @ApplySidebar = 1 AND OBJECT_ID(N'dbo.tlb_EmployeePermissions', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.tlb_EmployeePermissions (ParentKey, ChildKey, IsVisible, Emp_PermissionValue)
    SELECT N'eLMS', N'LMS_Admin', 1, N'eLMS-Admin'
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.tlb_EmployeePermissions
        WHERE ParentKey = N'eLMS' AND ChildKey = N'LMS_Admin' AND Emp_PermissionValue = N'eLMS-Admin');
    INSERT INTO dbo.tlb_EmployeePermissions (ParentKey, ChildKey, IsVisible, Emp_PermissionValue)
    SELECT N'eLMS', N'LMS_Assign', 1, N'eLMS-Admin'
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.tlb_EmployeePermissions
        WHERE ParentKey = N'eLMS' AND ChildKey = N'LMS_Assign' AND Emp_PermissionValue = N'eLMS-Admin');
    INSERT INTO dbo.tlb_EmployeePermissions (ParentKey, ChildKey, IsVisible, Emp_PermissionValue)
    SELECT N'eLMS', N'LMS_Assign', 1, N'eLMS-HR'
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.tlb_EmployeePermissions
        WHERE ParentKey = N'eLMS' AND ChildKey = N'LMS_Assign' AND Emp_PermissionValue = N'eLMS-HR');
END
*/

/* ---- 4) Current LMS overlay grants (verify) ---- */
SELECT
    ep.WorkmanSL,
    e.LoginID,
    e.FullName,
    e.User_RoleType,
    p.PermissionCode
FROM dbo.tlb_employee_permissions ep
INNER JOIN dbo.tlb_permissions p ON p.Id = ep.PermissionId
LEFT JOIN dbo.tbl_Employee_Mustertable e ON e.WorkmanSL = ep.WorkmanSL
WHERE p.PermissionCode IN (N'LMS_ADMIN', N'LMS_HR')
ORDER BY p.PermissionCode, ep.WorkmanSL;

SELECT CASE WHEN @ApplyChanges = 1 THEN N'APPLIED' ELSE N'DRY_RUN' END AS ExecutionMode;
GO
