# e-LMS tables

**Evidence caveat:** Structures below are defined by repository SQL scripts ([create_lms_module.sql](../../scripts/create_lms_module.sql), role enablement [enable_lms_role_visibility.sql](../../scripts/enable_lms_role_visibility.sql)). The live database catalog has **not** been queried or independently verified. Do not treat this list as production state until the scripts have been applied and checked on that database.

**Module behavior:** [e-lms.md](../modules/e-lms.md). Call sites use `LmsStore` with parameterized text SQL. There are no LMS stored procedures in the create script.

## Objects the create script defines

### `tbl_lms_course`

| Column | Type / notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CourseName` | NVARCHAR(200) NOT NULL |
| `Description` | NVARCHAR(1000) NULL |
| `IsActive` | BIT NOT NULL default 1 |
| `CreatedBy`, `ModifiedBy` | NVARCHAR(50); `WorkmanSL` |
| `CreatedOn`, `ModifiedOn` | DATETIME |

### `tbl_lms_topic`

| Column | Type / notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CourseId` | INT NOT NULL FK → `tbl_lms_course` |
| `TopicName` | NVARCHAR(200) NOT NULL |
| `ContentType` | NVARCHAR(10); CHECK `PDF`, `Video`, `Image`, `Embed` |
| `ContentUrl` | NVARCHAR(1000) NOT NULL |
| `PassPercent` | INT NOT NULL default 80; CHECK 1–100 |
| `SortOrder` | INT NOT NULL default 1 |
| `IsActive` | BIT NOT NULL default **0** (draft until valid) |
| `MilestonePercent` | INT NOT NULL default 90 |
| `MinViewSeconds` | INT NOT NULL default 30 |
| Audit | `CreatedBy`/`On`, `ModifiedBy`/`On` |

Index: `IX_tbl_lms_topic_Course (CourseId, SortOrder, Id)`.

### `tbl_lms_question`

| Column | Type / notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `TopicId` | INT NOT NULL FK → `tbl_lms_topic` |
| `QuestionText` | NVARCHAR(1000) NOT NULL |
| `QuestionType` | NVARCHAR(20) NOT NULL default `Single`; CHECK `Single`, `Multi`, `TrueFalse` |
| `SortOrder` | INT NOT NULL default 1 |
| `IsActive` | BIT NOT NULL default 1 |

Index: `IX_tbl_lms_question_Topic (TopicId, SortOrder, Id)`.

### `tbl_lms_option`

| Column | Type / notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `QuestionId` | INT NOT NULL FK → `tbl_lms_question` |
| `OptionText` | NVARCHAR(500) NOT NULL |
| `IsCorrect` | BIT NOT NULL default 0 |
| `SortOrder` | INT NOT NULL default 1 |

No `IsActive`. Index: `IX_tbl_lms_option_Question (QuestionId, SortOrder, Id)`.

### `tbl_lms_assignment_rule`

| Column | Type / notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CourseId` | INT NOT NULL FK → course |
| `RuleName` | NVARCHAR(200) NOT NULL |
| `IsActive` | BIT NOT NULL default 1 |
| Org filters (nullable) | `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, `Worksite_Code` (each NVARCHAR(100)) |
| `CreatedBy`, `CreatedOn` | NVARCHAR(50), DATETIME |

Index: `IX_tbl_lms_assignment_rule_Course (CourseId, IsActive)`. “At least one filter or employee code” is enforced in the app, not SQL.

### `tbl_lms_rule_employee`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `RuleId` | INT NOT NULL FK → rule |
| `WorkmanSL` | NVARCHAR(50) NOT NULL; unique with `RuleId` (`UQ_tbl_lms_rule_employee`) |

No FK to the employee muster table.

### `tbl_lms_assignment_exclude`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CourseId` | INT NOT NULL FK → course |
| `WorkmanSL` | NVARCHAR(50) NOT NULL; unique with `CourseId` |
| `Reason` | NVARCHAR(200) NULL |
| `CreatedBy`, `CreatedOn` | NVARCHAR(50), DATETIME |

No FK on `WorkmanSL`.

### `tbl_lms_enrollment`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CourseId` | INT NOT NULL FK → course |
| `WorkmanSL` | NVARCHAR(50) NOT NULL; unique with `CourseId` |
| `Status` | NVARCHAR(20); CHECK `Assigned`, `InProgress`, `Completed`; default `Assigned` |
| `AssignedOn`, `CompletedOn` | DATETIME; `CompletedOn` NULL |

Index: `IX_tbl_lms_enrollment_Workman (WorkmanSL)`. No FK on `WorkmanSL`.

### `tbl_lms_topic_progress`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `EnrollmentId` | INT NOT NULL FK → enrollment |
| `TopicId` | INT NOT NULL FK → topic; unique with `EnrollmentId` |
| `ContentOpenedOn` | DATETIME NULL |
| `BestScore` | INT NULL |
| `PassedOn` | DATETIME NULL |
| `ProgressPercent` | INT NOT NULL default 0 |
| `ProgressUpdatedOn` | DATETIME NULL |
| `ContentCompletedOn` | DATETIME NULL |
| `Status` | CHECK `Assigned`, `Opened`, `Passed`, `Failed`; default `Assigned` |

### `tbl_lms_attempt`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `TopicId` | INT NOT NULL FK → topic |
| `WorkmanSL` | NVARCHAR(50) NOT NULL; **no FK** |
| `ScorePercent` | INT NOT NULL |
| `Passed` | BIT NOT NULL |
| `AttemptedOn` | DATETIME NOT NULL default GETDATE() |

Index: `IX_tbl_lms_attempt_Workman (WorkmanSL, TopicId, Id)`.

### `tbl_lms_attempt_answer`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `AttemptId` | INT NOT NULL FK → attempt |
| `QuestionId` | INT NOT NULL; **no FK** |
| `OptionId` | INT NULL; **no FK** |
| `IsCorrect` | BIT NOT NULL |

Index: `IX_tbl_lms_attempt_answer_Attempt (AttemptId)`.

### `tbl_lms_certificate`

| Column | Notes |
| --- | --- |
| `Id` | INT IDENTITY PK |
| `CertificateNo` | NVARCHAR(30) NOT NULL unique |
| `Scope` | CHECK `Topic`, `Course` |
| `CourseId` | INT NOT NULL FK → course |
| `TopicId` | INT NULL; **no FK** |
| `WorkmanSL` | NVARCHAR(50) NOT NULL; no FK |
| `EmployeeName`, `Designation` | Snapshot at issue |
| `ScorePercent`, `IssuedOn` | INT; DATETIME |

**Filtered unique indexes:**

- `UX_tbl_lms_certificate_Topic ON (WorkmanSL, TopicId) WHERE Scope = N'Topic'`
- `UX_tbl_lms_certificate_Course ON (WorkmanSL, CourseId) WHERE Scope = N'Course'`

## Soft-deactivation and historical retention

- Soft `IsActive` on course, topic, question, and assignment rule. Options have no soft flag (rebuilt on question save).
- Script design omits FKs on `tbl_lms_attempt.WorkmanSL`, `tbl_lms_attempt_answer.QuestionId`, `tbl_lms_attempt_answer.OptionId`, and `tbl_lms_certificate.TopicId` so historical attempt/answer/certificate rows can remain after employee or question/option/topic changes. Certificate also has no FK on `WorkmanSL`.
- Enrollment / rule-employee / exclude `WorkmanSL` columns likewise have no muster FK.

## Permission seeds

When `tlb_permissions` already exists, `create_lms_module.sql` inserts:

| Code | Name | Module |
| --- | --- | --- |
| `LMS_ADMIN` | e-LMS Admin | eLMS |
| `LMS_HR` | e-LMS HR | eLMS |

`enable_lms_role_visibility.sql` re-ensures those catalog rows and can grant direct overlay rows for listed workmen. Optional sidebar pack inserts remain commented. The create script does not alter `tbl_Employee_Mustertable` or insert legacy `tlb_EmployeePermissions` rows by default.

## Idempotent patches in the create script

After the CREATE blocks, the script adds missing columns when needed (`MilestonePercent`, `MinViewSeconds`, `ProgressPercent`, `ProgressUpdatedOn`, `ContentCompletedOn`, `QuestionType`) and recreates the `ContentType` / `QuestionType` CHECK constraints so older Phase-1 databases can widen to `Image`/`Embed` and `Multi`/`TrueFalse`.
