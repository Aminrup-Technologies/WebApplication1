/*
    e-LMS Phase-1 tables.

    Additive only. Does not alter tbl_Employee_Mustertable or the legacy menu matrix
    tlb_EmployeePermissions. Safe to re-run: creates missing objects and inserts the
    LMS_ADMIN permission code when tlb_permissions already exists.

    Apply this script before opening the e-LMS pages. Admin (USERTYPE = Admin) can
    open the admin pages without an overlay row. Other staff need an overlay grant
    of LMS_ADMIN (authoring) or LMS_HR (assign only). My Learning is always shown
    for authenticated users in webmaster.Master. Optional Admin/HR sidebar packs
    are commented at the bottom. For UAT/LIVE enablement after deploy, also see
    scripts/enable_lms_role_visibility.sql.
*/

IF OBJECT_ID(N'dbo.tbl_lms_course', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_course
    (
        Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseName   NVARCHAR(200) NOT NULL,
        Description  NVARCHAR(1000) NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_tbl_lms_course_IsActive DEFAULT (1),
        CreatedBy    NVARCHAR(50) NOT NULL,
        CreatedOn    DATETIME NOT NULL CONSTRAINT DF_tbl_lms_course_CreatedOn DEFAULT (GETDATE()),
        ModifiedBy   NVARCHAR(50) NULL,
        ModifiedOn   DATETIME NULL
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_topic', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_topic
    (
        Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseId     INT NOT NULL,
        TopicName    NVARCHAR(200) NOT NULL,
        ContentType  NVARCHAR(10) NOT NULL,
        ContentUrl   NVARCHAR(1000) NOT NULL,
        PassPercent  INT NOT NULL CONSTRAINT DF_tbl_lms_topic_PassPercent DEFAULT (80),
        SortOrder    INT NOT NULL CONSTRAINT DF_tbl_lms_topic_SortOrder DEFAULT (1),
        IsActive     BIT NOT NULL CONSTRAINT DF_tbl_lms_topic_IsActive DEFAULT (0),
        MilestonePercent INT NOT NULL CONSTRAINT DF_tbl_lms_topic_MilestonePercent DEFAULT (90),
        MinViewSeconds   INT NOT NULL CONSTRAINT DF_tbl_lms_topic_MinViewSeconds DEFAULT (30),
        CreatedBy    NVARCHAR(50) NOT NULL,
        CreatedOn    DATETIME NOT NULL CONSTRAINT DF_tbl_lms_topic_CreatedOn DEFAULT (GETDATE()),
        ModifiedBy   NVARCHAR(50) NULL,
        ModifiedOn   DATETIME NULL,
        CONSTRAINT FK_tbl_lms_topic_Course FOREIGN KEY (CourseId) REFERENCES dbo.tbl_lms_course (Id),
        CONSTRAINT CK_tbl_lms_topic_ContentType CHECK (ContentType IN (N'PDF', N'Video', N'Image', N'Embed')),
        CONSTRAINT CK_tbl_lms_topic_PassPercent CHECK (PassPercent BETWEEN 1 AND 100)
    );
    CREATE INDEX IX_tbl_lms_topic_Course ON dbo.tbl_lms_topic (CourseId, SortOrder, Id);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_question
    (
        Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TopicId      INT NOT NULL,
        QuestionText NVARCHAR(1000) NOT NULL,
        QuestionType NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_lms_question_QuestionType DEFAULT (N'Single'),
        SortOrder    INT NOT NULL CONSTRAINT DF_tbl_lms_question_SortOrder DEFAULT (1),
        IsActive     BIT NOT NULL CONSTRAINT DF_tbl_lms_question_IsActive DEFAULT (1),
        CONSTRAINT FK_tbl_lms_question_Topic FOREIGN KEY (TopicId) REFERENCES dbo.tbl_lms_topic (Id),
        CONSTRAINT CK_tbl_lms_question_QuestionType CHECK (QuestionType IN (N'Single', N'Multi', N'TrueFalse'))
    );
    CREATE INDEX IX_tbl_lms_question_Topic ON dbo.tbl_lms_question (TopicId, SortOrder, Id);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_option', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_option
    (
        Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        QuestionId INT NOT NULL,
        OptionText NVARCHAR(500) NOT NULL,
        IsCorrect  BIT NOT NULL CONSTRAINT DF_tbl_lms_option_IsCorrect DEFAULT (0),
        SortOrder  INT NOT NULL CONSTRAINT DF_tbl_lms_option_SortOrder DEFAULT (1),
        CONSTRAINT FK_tbl_lms_option_Question FOREIGN KEY (QuestionId) REFERENCES dbo.tbl_lms_question (Id)
    );
    CREATE INDEX IX_tbl_lms_option_Question ON dbo.tbl_lms_option (QuestionId, SortOrder, Id);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_assignment_rule', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_assignment_rule
    (
        Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseId           INT NOT NULL,
        RuleName           NVARCHAR(200) NOT NULL,
        IsActive           BIT NOT NULL CONSTRAINT DF_tbl_lms_assignment_rule_IsActive DEFAULT (1),
        SkillDesignationDB NVARCHAR(100) NULL,
        SkillCategoryDB    NVARCHAR(100) NULL,
        WorkCountry        NVARCHAR(100) NULL,
        WorkState          NVARCHAR(100) NULL,
        WorkRegion         NVARCHAR(100) NULL,
        WorkCompany        NVARCHAR(100) NULL,
        Worksite_Code      NVARCHAR(100) NULL,
        CreatedBy          NVARCHAR(50) NOT NULL,
        CreatedOn          DATETIME NOT NULL CONSTRAINT DF_tbl_lms_assignment_rule_CreatedOn DEFAULT (GETDATE()),
        CONSTRAINT FK_tbl_lms_assignment_rule_Course FOREIGN KEY (CourseId) REFERENCES dbo.tbl_lms_course (Id)
    );
    CREATE INDEX IX_tbl_lms_assignment_rule_Course ON dbo.tbl_lms_assignment_rule (CourseId, IsActive);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_rule_employee', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_rule_employee
    (
        Id        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RuleId    INT NOT NULL,
        WorkmanSL NVARCHAR(50) NOT NULL,
        CONSTRAINT UQ_tbl_lms_rule_employee UNIQUE (RuleId, WorkmanSL),
        CONSTRAINT FK_tbl_lms_rule_employee_Rule FOREIGN KEY (RuleId) REFERENCES dbo.tbl_lms_assignment_rule (Id)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_assignment_exclude', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_assignment_exclude
    (
        Id        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseId  INT NOT NULL,
        WorkmanSL NVARCHAR(50) NOT NULL,
        Reason    NVARCHAR(200) NULL,
        CreatedBy NVARCHAR(50) NOT NULL,
        CreatedOn DATETIME NOT NULL CONSTRAINT DF_tbl_lms_assignment_exclude_CreatedOn DEFAULT (GETDATE()),
        CONSTRAINT UQ_tbl_lms_assignment_exclude UNIQUE (CourseId, WorkmanSL),
        CONSTRAINT FK_tbl_lms_assignment_exclude_Course FOREIGN KEY (CourseId) REFERENCES dbo.tbl_lms_course (Id)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_enrollment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_enrollment
    (
        Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseId    INT NOT NULL,
        WorkmanSL   NVARCHAR(50) NOT NULL,
        Status      NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_lms_enrollment_Status DEFAULT (N'Assigned'),
        AssignedOn  DATETIME NOT NULL CONSTRAINT DF_tbl_lms_enrollment_AssignedOn DEFAULT (GETDATE()),
        CompletedOn DATETIME NULL,
        CONSTRAINT UQ_tbl_lms_enrollment UNIQUE (CourseId, WorkmanSL),
        CONSTRAINT FK_tbl_lms_enrollment_Course FOREIGN KEY (CourseId) REFERENCES dbo.tbl_lms_course (Id),
        CONSTRAINT CK_tbl_lms_enrollment_Status CHECK (Status IN (N'Assigned', N'InProgress', N'Completed'))
    );
    CREATE INDEX IX_tbl_lms_enrollment_Workman ON dbo.tbl_lms_enrollment (WorkmanSL);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_topic_progress', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_topic_progress
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnrollmentId    INT NOT NULL,
        TopicId         INT NOT NULL,
        ContentOpenedOn DATETIME NULL,
        BestScore       INT NULL,
        PassedOn        DATETIME NULL,
        ProgressPercent INT NOT NULL CONSTRAINT DF_tbl_lms_topic_progress_Progress DEFAULT (0),
        ProgressUpdatedOn DATETIME NULL,
        ContentCompletedOn DATETIME NULL,
        Status          NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_lms_topic_progress_Status DEFAULT (N'Assigned'),
        CONSTRAINT UQ_tbl_lms_topic_progress UNIQUE (EnrollmentId, TopicId),
        CONSTRAINT FK_tbl_lms_topic_progress_Enrollment FOREIGN KEY (EnrollmentId) REFERENCES dbo.tbl_lms_enrollment (Id),
        CONSTRAINT FK_tbl_lms_topic_progress_Topic FOREIGN KEY (TopicId) REFERENCES dbo.tbl_lms_topic (Id),
        CONSTRAINT CK_tbl_lms_topic_progress_Status CHECK (Status IN (N'Assigned', N'Opened', N'Passed', N'Failed'))
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_attempt', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_attempt
    (
        Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TopicId      INT NOT NULL,
        WorkmanSL    NVARCHAR(50) NOT NULL,
        ScorePercent INT NOT NULL,
        Passed       BIT NOT NULL,
        AttemptedOn  DATETIME NOT NULL CONSTRAINT DF_tbl_lms_attempt_AttemptedOn DEFAULT (GETDATE()),
        CONSTRAINT FK_tbl_lms_attempt_Topic FOREIGN KEY (TopicId) REFERENCES dbo.tbl_lms_topic (Id)
    );
    CREATE INDEX IX_tbl_lms_attempt_Workman ON dbo.tbl_lms_attempt (WorkmanSL, TopicId, Id);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_attempt_answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_attempt_answer
    (
        Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        AttemptId  INT NOT NULL,
        QuestionId INT NOT NULL,
        OptionId   INT NULL,
        IsCorrect  BIT NOT NULL,
        CONSTRAINT FK_tbl_lms_attempt_answer_Attempt FOREIGN KEY (AttemptId) REFERENCES dbo.tbl_lms_attempt (Id)
    );
    CREATE INDEX IX_tbl_lms_attempt_answer_Attempt ON dbo.tbl_lms_attempt_answer (AttemptId);
END
GO

IF OBJECT_ID(N'dbo.tbl_lms_certificate', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_lms_certificate
    (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CertificateNo NVARCHAR(30) NOT NULL,
        Scope         NVARCHAR(10) NOT NULL,
        CourseId      INT NOT NULL,
        TopicId       INT NULL,
        WorkmanSL     NVARCHAR(50) NOT NULL,
        EmployeeName  NVARCHAR(200) NOT NULL,
        Designation   NVARCHAR(200) NULL,
        ScorePercent  INT NOT NULL,
        IssuedOn      DATETIME NOT NULL CONSTRAINT DF_tbl_lms_certificate_IssuedOn DEFAULT (GETDATE()),
        CONSTRAINT UQ_tbl_lms_certificate_No UNIQUE (CertificateNo),
        CONSTRAINT FK_tbl_lms_certificate_Course FOREIGN KEY (CourseId) REFERENCES dbo.tbl_lms_course (Id),
        CONSTRAINT CK_tbl_lms_certificate_Scope CHECK (Scope IN (N'Topic', N'Course'))
    );
    CREATE UNIQUE INDEX UX_tbl_lms_certificate_Topic
        ON dbo.tbl_lms_certificate (WorkmanSL, TopicId)
        WHERE Scope = N'Topic';
    CREATE UNIQUE INDEX UX_tbl_lms_certificate_Course
        ON dbo.tbl_lms_certificate (WorkmanSL, CourseId)
        WHERE Scope = N'Course';
END
GO

IF OBJECT_ID(N'dbo.tlb_permissions', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.tlb_permissions WHERE PermissionCode = N'LMS_ADMIN')
BEGIN
    INSERT INTO dbo.tlb_permissions (PermissionCode, Name, Module, Description, IsActive)
    VALUES (N'LMS_ADMIN', N'e-LMS Admin', N'eLMS', N'Create courses, questions, and assignment rules.', 1);
END
GO

IF OBJECT_ID(N'dbo.tlb_permissions', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.tlb_permissions WHERE PermissionCode = N'LMS_HR')
BEGIN
    INSERT INTO dbo.tlb_permissions (PermissionCode, Name, Module, Description, IsActive)
    VALUES (N'LMS_HR', N'e-LMS HR', N'eLMS', N'Assign courses and manage enrollments. No course authoring.', 1);
END
GO

IF COL_LENGTH(N'dbo.tbl_lms_topic', N'MilestonePercent') IS NULL
    ALTER TABLE dbo.tbl_lms_topic ADD MilestonePercent INT NOT NULL CONSTRAINT DF_tbl_lms_topic_MilestonePercent DEFAULT (90);
IF COL_LENGTH(N'dbo.tbl_lms_topic', N'MinViewSeconds') IS NULL
    ALTER TABLE dbo.tbl_lms_topic ADD MinViewSeconds INT NOT NULL CONSTRAINT DF_tbl_lms_topic_MinViewSeconds DEFAULT (30);
IF COL_LENGTH(N'dbo.tbl_lms_topic_progress', N'ProgressPercent') IS NULL
    ALTER TABLE dbo.tbl_lms_topic_progress ADD ProgressPercent INT NOT NULL CONSTRAINT DF_tbl_lms_topic_progress_Progress DEFAULT (0);
IF COL_LENGTH(N'dbo.tbl_lms_topic_progress', N'ProgressUpdatedOn') IS NULL
    ALTER TABLE dbo.tbl_lms_topic_progress ADD ProgressUpdatedOn DATETIME NULL;
IF COL_LENGTH(N'dbo.tbl_lms_topic_progress', N'ContentCompletedOn') IS NULL
    ALTER TABLE dbo.tbl_lms_topic_progress ADD ContentCompletedOn DATETIME NULL;
GO

IF COL_LENGTH(N'dbo.tbl_lms_question', N'QuestionType') IS NULL
    ALTER TABLE dbo.tbl_lms_question ADD QuestionType NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_lms_question_QuestionType DEFAULT (N'Single');
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_tbl_lms_question_QuestionType' AND parent_object_id = OBJECT_ID(N'dbo.tbl_lms_question'))
    ALTER TABLE dbo.tbl_lms_question DROP CONSTRAINT CK_tbl_lms_question_QuestionType;
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_tbl_lms_question_QuestionType' AND parent_object_id = OBJECT_ID(N'dbo.tbl_lms_question'))
    ALTER TABLE dbo.tbl_lms_question ADD CONSTRAINT CK_tbl_lms_question_QuestionType CHECK (QuestionType IN (N'Single', N'Multi', N'TrueFalse'));
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_tbl_lms_topic_ContentType' AND parent_object_id = OBJECT_ID(N'dbo.tbl_lms_topic'))
    ALTER TABLE dbo.tbl_lms_topic DROP CONSTRAINT CK_tbl_lms_topic_ContentType;
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_tbl_lms_topic_ContentType' AND parent_object_id = OBJECT_ID(N'dbo.tbl_lms_topic'))
    ALTER TABLE dbo.tbl_lms_topic ADD CONSTRAINT CK_tbl_lms_topic_ContentType CHECK (ContentType IN (N'PDF', N'Video', N'Image', N'Embed'));
GO

/*
    e-LMS Admin/HR sidebar packs (optional chrome).
    My Learning is always shown for authenticated users in webmaster.Master — no learner pack needed.
    Page ACL still uses overlay LMS_ADMIN / LMS_HR via CanAccess.
    Uncomment to seed packs, or change the pack names if your catalog already uses other values.

    -- eLMS-Admin: Courses + Assign (My Learning is universal)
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

    -- eLMS-HR: Assign only (My Learning is universal)
    INSERT INTO dbo.tlb_EmployeePermissions (ParentKey, ChildKey, IsVisible, Emp_PermissionValue)
    SELECT N'eLMS', N'LMS_Assign', 1, N'eLMS-HR'
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.tlb_EmployeePermissions
        WHERE ParentKey = N'eLMS' AND ChildKey = N'LMS_Assign' AND Emp_PermissionValue = N'eLMS-HR');
*/
