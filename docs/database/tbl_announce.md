# Announcement and survey tables

**Status:** Defined by [scripts/create_announce_module.sql](../../scripts/create_announce_module.sql). Not observed in a live database from this repository. Do not treat this list as a production catalog until that script has been applied and checked.

## Objects the script creates

| Table | Role |
| --- | --- |
| `tbl_announce_campaign` | Type, title, HTML body, status, priority, required response, schedule, `CreatedBy` = `WorkmanSL` |
| `tbl_announce_target_rule` | Active / Online plus optional WorkState, WorkRegion, WorkCompany, WorkSite, WorksiteCode, UserRoleType, SkillCategory, SkillDesignation, include/exclude CSV |
| `tbl_announce_question` | Survey question text, type (`TextLine`, `Multiline`, `Single`, `Multi`, `YesNo`; legacy `Text` still accepted), sort, required flag |
| `tbl_announce_option` | Option text for Single / Multi questions |
| `tbl_announce_receipt` | One row per campaign + `WorkmanSL`: last action, seen, on-duty, remind, acknowledged, survey submitted |
| `tbl_announce_receipt_log` | Action trail; `OriginalAdmin` when Switch User is active |
| `tbl_announce_answer` | Survey answers per campaign, question, and `WorkmanSL` |
| `tbl_announce_audit` | Admin create / update / status actions |

The script also inserts `ANNOUNCEMENT_ADMIN` into `tlb_permissions` when that table already exists. It does not change `tbl_Employee_Mustertable` or insert `tlb_EmployeePermissions` rows.

Call sites are the pages listed in [announcements.md](../modules/announcements.md), through `AnnounceStore` and parameterized text SQL. There is no stored procedure. Audience matching reads `tbl_Employee_Mustertable` presence and hierarchy columns already documented in [tbl_employee_mustertable.md](tbl_employee_mustertable.md).
