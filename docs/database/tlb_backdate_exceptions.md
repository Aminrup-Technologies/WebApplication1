# tlb_Backdate_Exceptions (call contract)

**Baseline:** CR-FY2627Q4-010  
**CREATE TABLE body:** not in this repository. Columns below are from call sites only.

## Purpose

Per-employee grant that lets a creator pick a JOB `CreatedDate` older than the default 2-day create limit. CR-FY2627Q4-010 also uses an **active** row to widen the V2 IN-Punch and OUT-Punch inbox `CreatedDate` window when `Max_Backdate_Days` is greater than 3.

## Columns evidenced in code

From `create_jobid_v2.aspx.cs` `GetUserBackdateLimit()`:

- `Employee_Workman`
- `Max_Backdate_Days`
- `IsActive`

From `db_controller.aspx.cs` list / upsert:

- `Employee_Workman`
- `Max_Backdate_Days`
- `Remarks`
- `IsActive`
- `TimeStamp`

From `db_controller.aspx` grid: `Max_Backdate_Days`.

## Call sites

| Page | Use |
| --- | --- |
| `create_jobid_v2.aspx.cs` | Read active `Max_Backdate_Days` for the date picker min |
| `db_controller.aspx.cs` | Admin list, upsert, activate/deactivate |
| `JobInboxWindow.cs` | Read active `Max_Backdate_Days` for V2 IN/OUT inbox days |

## Related

- [jobid.md](../modules/jobid.md)
- [hr.md](../modules/hr.md)
- [EVIDENCE_GAP_REGISTER.md](../EVIDENCE_GAP_REGISTER.md) EG-016
