# e-LMS tables

**Status:** Defined by [scripts/create_lms_module.sql](../../scripts/create_lms_module.sql). Not observed in a live database from this repository. Do not treat this list as a production catalog until that script has been applied and checked.

## Objects the script creates

| Table | Role |
| --- | --- |
| `tbl_lms_course` | Course name, description, active flag, `CreatedBy` = `WorkmanSL` |
| `tbl_lms_topic` | `ContentType` `PDF` or `Video`, https `ContentUrl`, `PassPercent` default 80, inactive until a valid quiz exists |
| `tbl_lms_question` | Question text for one topic |
| `tbl_lms_option` | Option text and `IsCorrect` |
| `tbl_lms_assignment_rule` | Optional `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, `Worksite_Code` |
| `tbl_lms_rule_employee` | Employee codes on a rule |
| `tbl_lms_assignment_exclude` | Course + `WorkmanSL` exclusion |
| `tbl_lms_enrollment` | Course + `WorkmanSL`, status `Assigned`, `InProgress`, or `Completed` |
| `tbl_lms_topic_progress` | Content opened, best score, passed on |
| `tbl_lms_attempt` | Score and pass flag |
| `tbl_lms_attempt_answer` | Posted option and whether it was correct |
| `tbl_lms_certificate` | `CertificateNo`, scope `Topic` or `Course`, name snapshot |

The script also inserts `LMS_ADMIN` into `tlb_permissions` when that table already exists. It does not change `tbl_Employee_Mustertable` or insert `tlb_EmployeePermissions` rows.

Call sites are the pages listed in [e-lms.md](../modules/e-lms.md), through `LmsStore` and parameterized text SQL. There is no stored procedure.
