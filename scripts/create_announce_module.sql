/*
    Announcement and Survey module tables.

    Additive only. Does not alter tbl_Employee_Mustertable or tlb_EmployeePermissions.
    Safe to re-run: creates missing objects and inserts ANNOUNCEMENT_ADMIN when
    tlb_permissions already exists.

    Apply this script before opening the announcement pages.
*/

IF OBJECT_ID(N'dbo.tbl_announce_campaign', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_campaign
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignType    NVARCHAR(20) NOT NULL,
        Title           NVARCHAR(200) NOT NULL,
        BodyHtml        NVARCHAR(MAX) NULL,
        Status          NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_announce_campaign_Status DEFAULT (N'Draft'),
        Priority        NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_announce_campaign_Priority DEFAULT (N'General'),
        ResponseMode    NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_announce_campaign_ResponseMode DEFAULT (N'AcknowledgeOnly'),
        AllowRemind     BIT NOT NULL CONSTRAINT DF_tbl_announce_campaign_AllowRemind DEFAULT (1),
        IsBlocking      BIT NOT NULL CONSTRAINT DF_tbl_announce_campaign_IsBlocking DEFAULT (0),
        StartOn         DATETIME NULL,
        CloseOn         DATETIME NULL,
        CreatedBy       NVARCHAR(50) NOT NULL,
        CreatedOn       DATETIME NOT NULL CONSTRAINT DF_tbl_announce_campaign_CreatedOn DEFAULT (GETDATE()),
        ModifiedBy      NVARCHAR(50) NULL,
        ModifiedOn      DATETIME NULL
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_target_rule', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_target_rule
    (
        Id                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId          INT NOT NULL,
        RequireActive       BIT NOT NULL CONSTRAINT DF_tbl_announce_target_rule_RequireActive DEFAULT (1),
        RequireOnline       BIT NOT NULL CONSTRAINT DF_tbl_announce_target_rule_RequireOnline DEFAULT (0),
        WorkState           NVARCHAR(100) NULL,
        WorkRegion          NVARCHAR(100) NULL,
        WorkCompany         NVARCHAR(100) NULL,
        WorkSite            NVARCHAR(100) NULL,
        WorksiteCode        NVARCHAR(50) NULL,
        UserRoleType        NVARCHAR(50) NULL,
        SkillCategory       NVARCHAR(100) NULL,
        SkillDesignation    NVARCHAR(100) NULL,
        IncludeWorkmanCsv   NVARCHAR(MAX) NULL,
        ExcludeWorkmanCsv   NVARCHAR(MAX) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_question
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId      INT NOT NULL,
        QuestionText    NVARCHAR(500) NOT NULL,
        QuestionType    NVARCHAR(20) NOT NULL,
        SortOrder       INT NOT NULL CONSTRAINT DF_tbl_announce_question_SortOrder DEFAULT (1),
        IsRequired      BIT NOT NULL CONSTRAINT DF_tbl_announce_question_IsRequired DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_option', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_option
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        QuestionId      INT NOT NULL,
        OptionText      NVARCHAR(300) NOT NULL,
        SortOrder       INT NOT NULL CONSTRAINT DF_tbl_announce_option_SortOrder DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_receipt', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_receipt
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId      INT NOT NULL,
        WorkmanSL       NVARCHAR(50) NOT NULL,
        LastAction      NVARCHAR(30) NULL,
        FirstSeenOn     DATETIME NULL,
        OnDutyOn        DATETIME NULL,
        RemindUntil     DATETIME NULL,
        AcknowledgedOn  DATETIME NULL,
        SurveySubmitted BIT NOT NULL CONSTRAINT DF_tbl_announce_receipt_SurveySubmitted DEFAULT (0),
        CONSTRAINT UQ_tbl_announce_receipt UNIQUE (CampaignId, WorkmanSL)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_receipt_log', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_receipt_log
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId      INT NOT NULL,
        WorkmanSL       NVARCHAR(50) NOT NULL,
        ActionName      NVARCHAR(30) NOT NULL,
        ActionOn        DATETIME NOT NULL CONSTRAINT DF_tbl_announce_receipt_log_ActionOn DEFAULT (GETDATE()),
        OriginalAdmin   NVARCHAR(50) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_answer
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId      INT NOT NULL,
        QuestionId      INT NOT NULL,
        WorkmanSL       NVARCHAR(50) NOT NULL,
        AnswerText      NVARCHAR(MAX) NULL,
        SubmittedOn     DATETIME NOT NULL CONSTRAINT DF_tbl_announce_answer_SubmittedOn DEFAULT (GETDATE())
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_announce_audit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_announce_audit
    (
        Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CampaignId      INT NULL,
        ActionName      NVARCHAR(40) NOT NULL,
        ActionBy        NVARCHAR(50) NOT NULL,
        ActionOn        DATETIME NOT NULL CONSTRAINT DF_tbl_announce_audit_ActionOn DEFAULT (GETDATE()),
        Detail          NVARCHAR(500) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.tlb_permissions', N'U') IS NOT NULL
AND NOT EXISTS (SELECT 1 FROM dbo.tlb_permissions WHERE PermissionCode = N'ANNOUNCEMENT_ADMIN')
BEGIN
    INSERT INTO dbo.tlb_permissions (PermissionCode, Name, Module, Description, IsActive)
    VALUES (N'ANNOUNCEMENT_ADMIN', N'Announcement Admin', N'Announcements', N'Create and manage announcements and surveys.', 1);
END
GO
