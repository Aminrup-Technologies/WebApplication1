# e-LMS Phase-1 blueprint

> **Historical record — superseded for current behavior.** This document is the Phase-1 blueprint / decision record. For implemented Admin/HR visibility, pages, content/question types, assignment, progress, quiz, certificates, and security controls, read **[e-lms.md](e-lms.md)**. Where statements below differ from the as-built implementation, the module reference describes the approved documentation baseline.

**Status:** Draft decision record. The pages and `LMS_ADMIN` check are implemented on `feature/e-lms-phase1`. Tables exist only after `scripts/create_lms_module.sql` is applied. See [e-lms.md](e-lms.md).  
**Branch:** `feature/e-lms-phase1`  
**Base:** `Jul_to_Sep_2026_Suport_N_Dev_Works`  
**Kind:** Blueprint. Do not treat the proposed tables or pages as reverse-documented evidence.

## Purpose

Add an e-LMS inside the existing Web Forms ERP. Admins create a course of one or more topics. Each topic is an HTTPS link to a PDF or video already on OneDrive or SharePoint, plus one multiple-choice quiz. A passing score issues a certificate. Learners are existing employees. Assignment uses attributes already stored on `tbl_Employee_Mustertable`.

Phase-1 does not upload the file, call Microsoft Graph, or assign by department.

## Users

| User | What they do |
| --- | --- |
| Admin (`USERTYPE = Admin`, or an overlay grant of `LMS_ADMIN`) | Create courses, topics, and questions. Assign courses. Exclude an employee. Refresh enrollments. |
| Employee | Open My Learning, open the content link, take the quiz, download their own certificate. |

The learner key is `WorkmanSL`, already written to Session `WORKMAN` at login (`Login.aspx.cs`, `ApplySessionFromEmployeeRow`). **Verified** in [tbl_employee_mustertable.md](../database/tbl_employee_mustertable.md).

## Workflow

```mermaid
flowchart LR
  admin[Admin course and rules]
  emp[tbl_Employee_Mustertable]
  enroll[Enrollment]
  learn[Open OneDrive link]
  quiz[MCQ scored on server]
  cert[Topic and course PDF]
  admin --> enroll
  emp --> enroll
  enroll --> learn --> quiz --> cert
```

1. Admin creates a course and one or more topics. A topic stays inactive until it has an HTTPS link and at least one question with exactly one correct option.
2. Admin saves one or more assignment rules. The page shows how many active employees match before the rule is kept.
3. Opening My Learning, or Refresh assignments, writes an enrollment for each active employee who matches a rule and is not excluded.
4. The employee opens the sharing link. The app records that the link was opened. It cannot prove the file was watched.
5. The employee submits the quiz. The server scores it. A pass issues a topic certificate. When every active topic in the course is passed, a course certificate is issued.
6. A failed attempt can be retaken. The certificate uses the latest passing score.

## Locked rules

- Content type is `PDF` or `Video`. `ContentUrl` must be `https`.
- One single-correct multiple-choice question set per topic. Default pass mark is 80, stored per topic.
- The correct option is not rendered on the quiz page. Score and pass or fail are shown after submit.
- Only `WorkStatus = 'Active'` employees are enrolled.
- Filters filled in on one rule must all match (AND). Matching any rule on the course is enough (OR). A rule with no filters is rejected.
- An exclude row for a `WorkmanSL` wins over every rule on that course.
- If an employee later stops matching, the enrollment, attempts, and certificates stay.
- New hires and transfers are enrolled the next time My Learning or Refresh assignments runs. There is no scheduled job in Phase-1.
- Topic certificate on the latest passing attempt. Course certificate when every active topic is passed. Course score is the average of each topic's best score, rounded to a whole number.
- Certificate number format: `LMS-yyyy-#####`.

## Assignment filters

Department is not a filter. It is not a column on the employee row. **Verified:** [tbl_employee_mustertable.md](../database/tbl_employee_mustertable.md) does not list a department column. Department lives on the company catalog (`tlb_workregion_compdept`) and is not copied onto the muster row.

| Filter | Employee column | Catalog for the dropdown |
| --- | --- | --- |
| Employee code, one or many | `WorkmanSL` | Search `tbl_Employee_Mustertable` |
| Designation | `SkillDesignationDB` | `tlb_payroll_designation` (`Designation_Type` is the label) |
| Skill category | `SkillCategoryDB` | `tlb_payroll_category` |
| Country | `WorkCountry` | `tlb_work_country` |
| State | `WorkState` | `tlb_work_state` |
| Work region | `WorkRegion` | `tlb_work_state_region` (`Work_Region_Code`) |
| Work company | `WorkCompany` | `tlb_workregion_company` (`Company_Code`) |
| Worksite | `Worksite_Code` | `tlb_atsworksites` |

Dropdowns follow the same country → state → region → company cascade already used on employee registration. **Verified** in [geo-masters.md](geo-masters.md) and [employee-registration.md](employee-registration.md).

## Proposed database objects

Script to add when implementation starts: `scripts/create_lms_module.sql`. Idempotent `IF OBJECT_ID` guards, same style as `scripts/create_permission_overlay.sql`. No `ALTER` of `tbl_Employee_Mustertable`. No new stored procedures. Pages use parameterized text SQL through `DB_Utility_OH4Y`.

These tables are **Proposed**. They are not in the database documentation inventory until the script exists and a page calls them.

### `tbl_lms_course`

| Column | Notes |
| --- | --- |
| `Id` | Identity, primary key |
| `CourseName` | Required, nvarchar(200) |
| `Description` | nvarchar(1000), null |
| `IsActive` | bit, default 1 |
| `CreatedBy`, `ModifiedBy` | `WorkmanSL` |
| `CreatedOn`, `ModifiedOn` | datetime |

### `tbl_lms_topic`

| Column | Notes |
| --- | --- |
| `Id` | Identity, primary key |
| `CourseId` | Required FK |
| `TopicName` | Required, nvarchar(200) |
| `ContentType` | `PDF` or `Video` |
| `ContentUrl` | Required HTTPS, nvarchar(1000) |
| `PassPercent` | int, default 80 |
| `SortOrder` | int |
| `IsActive` | bit, default 0 until link and quiz are valid |
| Audit columns | Same as the course |

### `tbl_lms_question` and `tbl_lms_option`

| Table | Columns |
| --- | --- |
| `tbl_lms_question` | `Id`, `TopicId`, `QuestionText` nvarchar(1000), `SortOrder`, `IsActive` |
| `tbl_lms_option` | `Id`, `QuestionId`, `OptionText` nvarchar(500), `IsCorrect` bit, `SortOrder` |

Two to five options per question. Exactly one `IsCorrect = 1`.

### Assignment

| Table | Columns |
| --- | --- |
| `tbl_lms_assignment_rule` | `Id`, `CourseId`, `RuleName`, `IsActive`, nullable `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, `Worksite_Code`, `CreatedBy`, `CreatedOn` |
| `tbl_lms_rule_employee` | `Id`, `RuleId`, `WorkmanSL`. Unique (`RuleId`, `WorkmanSL`) |
| `tbl_lms_assignment_exclude` | `Id`, `CourseId`, `WorkmanSL`, `Reason` nvarchar(200) null, `CreatedBy`, `CreatedOn`. Unique (`CourseId`, `WorkmanSL`) |

A rule is valid when at least one org column is set, or at least one `tbl_lms_rule_employee` row exists. Employee-code rows are an extra AND: if any exist, the employee must be in that list and must match the filled org columns.

### Progress and certificate

| Table | Columns |
| --- | --- |
| `tbl_lms_enrollment` | `Id`, `CourseId`, `WorkmanSL`, `Status` (`Assigned`, `InProgress`, `Completed`), `AssignedOn`, `CompletedOn` null. Unique (`CourseId`, `WorkmanSL`) |
| `tbl_lms_topic_progress` | `Id`, `EnrollmentId`, `TopicId`, `ContentOpenedOn` null, `BestScore` null, `PassedOn` null, `Status`. Unique (`EnrollmentId`, `TopicId`) |
| `tbl_lms_attempt` | `Id`, `TopicId`, `WorkmanSL`, `ScorePercent`, `Passed` bit, `AttemptedOn` |
| `tbl_lms_attempt_answer` | `Id`, `AttemptId`, `QuestionId`, `OptionId`, `IsCorrect` |
| `tbl_lms_certificate` | `Id`, `CertificateNo` unique, `Scope` (`Topic` or `Course`), `CourseId`, `TopicId` null for a course certificate, `WorkmanSL`, `EmployeeName`, `Designation`, `ScorePercent`, `IssuedOn` |

`EmployeeName` and `Designation` are copied from `FullName` and `SkillDesignation` at issue time.

## Proposed pages

All pages use `webmaster.Master`, the existing session gate (`USERID`, `RolePermissionDB`, `UserRoleDB`, `USERNAME`, `WORKMAN`, `REGION`), and the Gentelella `x_panel` layout. New `.aspx.cs` and `.designer.cs` files are `Compile` items in `WebApplication1.csproj`. Namespace `WebApplication1.bussiness.production`.

| Page | Role |
| --- | --- |
| `bussiness/production/lms_admin.aspx` | Courses, topics, and questions |
| `bussiness/production/lms_assign.aspx` | Rules, match preview, exclude list, refresh |
| `bussiness/production/lms_mylearning.aspx` | Courses and topic progress for the logged-in `WorkmanSL` |
| `bussiness/production/lms_learn.aspx` | Open the link, then submit the quiz |
| `bussiness/production/lms_certificate.aspx` | Stream the PDF |

The PDF uses iTextSharp, the same library already referenced by `rpts/salaryslip.aspx.cs`. Fields: certificate number, employee name, `WorkmanSL`, designation, course name, topic name when the scope is Topic, score, issue date.

## Menu and access

Add parent `eLMS` in `bussiness/production/webmaster.Master`, `visible="false"`, and a `case "eLMS"` in `ApplyPermissions` in `webmaster.Master.cs`. Child controls:

| ChildKey | Page |
| --- | --- |
| `LMS_MyLearning` | `lms_mylearning.aspx` |
| `LMS_Admin` | `lms_admin.aspx` |
| `LMS_Assign` | `lms_assign.aspx` |

`ApplyPermissions` only shows a parent that is listed in its `switch`. **Verified** in `webmaster.Master.cs`.

`scripts/create_lms_module.sql` seeds permission code `LMS_ADMIN` into `tlb_permissions` when that table already exists. Admin pages call `AuthorizationService.CanAccess`. `CanAccess` returns true for `LMS_ADMIN` when `USERTYPE` is Admin. That Admin short-circuit is only for this code. Other staff need an overlay grant. The script does not invent `tlb_emp_roles` rows. Sidebar rows in `tlb_EmployeePermissions` (`ParentKey = eLMS`, `Emp_PermissionValue` = the role's `RolePermissionDB`) stay commented examples. Hiding a menu item does not block the URL. **Verified** in [role-catalog-and-menus.md](../database/role-catalog-and-menus.md). Learner queries always filter by Session `WORKMAN`. Admin URLs are refused without `LMS_ADMIN`.

## Phase-1 acceptance

- An admin can create a course, add a PDF or video link, add questions, and activate the topic only when the link and a valid quiz exist.
- An admin can assign by the filters in the table above, preview who matches, exclude someone, and refresh enrollments.
- An enrolled employee sees only their courses, opens the link, submits the quiz, and downloads a topic certificate after a pass. A course certificate appears after every active topic is passed.
- A failed attempt can be retaken. Another employee cannot open someone else's quiz or certificate by changing the query string.
- A blank assignment rule saves nothing.

## Deferred after Phase-1

- Microsoft Graph, watch-time, or copying the OneDrive file into `erp_images`
- Department assignment
- Email or WhatsApp on assignment (`DB_Utility_OH4Y.SendEmail` and `tbl_Notification_Triggers` stay unused by this module)
- Excel question-bank import
- A manager dashboard beyond the match preview and enrollment list on `lms_assign.aspx`

## Evidence used for the reuse points

| Claim | Where |
| --- | --- |
| Employee code, geo, designation, and skill category columns | [tbl_employee_mustertable.md](../database/tbl_employee_mustertable.md) |
| Org cascade and designation catalogs | [geo-masters.md](geo-masters.md), `emp_payroll_designation.aspx` |
| Menu visibility vs URL blocking | [role-catalog-and-menus.md](../database/role-catalog-and-menus.md), `webmaster.Master.cs` |
| `CanAccess` and Admin bypass | `App_Code/AuthorizationService.cs` |
| iTextSharp PDF | `rpts/salaryslip.aspx.cs` |
| SQL script style | `scripts/create_permission_overlay.sql` |

## Docs to update when the module is built

Replace this Draft with an Active module page `docs/modules/e-lms.md` once the pages exist, and add a database note that lists only columns the script actually creates. Keep this blueprint as the Phase-1 decision record.
