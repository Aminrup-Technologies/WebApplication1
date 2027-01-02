# HR operations

**Baseline:** `v2.2.3-governance-final` (`495fc68`)  
**Status:** Verified hub. There is **no** `HR_MODULE.md` and **no** `HR` permission code in `AuthorizationService`.

## Purpose

Cross-cutting HR work already documented per module. This page is a map, not a second workflow.

## Map

| Area | Doc | Runtime keys (if any) |
| --- | --- | --- |
| Hire / master | [employee-registration.md](employee-registration.md) | Session + sidebar |
| Gate / safety fields | [gate-pass.md](gate-pass.md), [safety-pass.md](safety-pass.md) | Session |
| Attendance sheets / exceptions | [attendance.md](attendance.md) | `ATTENDANCE_OVERRIDE` on anomaly/exception pages |
| Payroll | [payroll.md](payroll.md) | `EXPORT_PAYROLL`, `PAYROLL_OVERRIDE`, `LEGACY_PAYROLL_DASHBOARD` |
| Role catalog UI | [role-menus.md](role-menus.md) | Session; catalog is not `IsAdmin()` |
| Exit | [exit-process.md](exit-process.md) | No dedicated pages |

## Access control (Verified)

Sidebar: `RolePermissionDB` → `tlb_EmployeePermissions`. Page tools: overlay / CSV / hardcoded lists inside `AuthorizationService`. `User_RoleType` `Admin` is **not** required for every HR page.

UAT Admin **J8** can have `UserRoleDB=ATS-OS` / `RolePermissionDB=OS-HR` while `User_RoleType=Admin`.

## JOB manpower after a backdated create (CR-FY2627Q4-010)

HR creators with an active `tlb_Backdate_Exceptions` grant can create a JOBID older than 3 days. V2 IN-Punch and OUT-Punch then list that creator’s Active jobs for `Max_Backdate_Days` instead of 3. JOB360 Manpower **Add Manpower** is the Admin / Office Staff path when the job is outside the default 3-day inbox, including cross-region creates. Supervisors without a backdate exception keep the 3-day inbox.

## Related

- [role-catalog-and-menus.md](../database/role-catalog-and-menus.md)
- [authorization-flow](../architecture/authorization-flow.md)
- [R2R / HRMS planning pack (CR-2026Q4-001…028)](../operations/cr-2026q4-r2r-hrms-planning-pack.md) — proposed hire-to-retire under iTop R-000146 (planning only)
