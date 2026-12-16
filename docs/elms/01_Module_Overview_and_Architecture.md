# 01 — eLMS Module Overview and Architecture

**Document status:** Baseline draft  
**Implementation baseline:** eLMS Phase-1 merged to `Jul_to_Sep_2026_Suport_N_Dev_Works`  
**Baseline merge commit:** `f9bf42c59aa8d56bd518d8276c92298af4d2a36e`

## 1. Purpose

The eLMS module provides course and topic administration, employee assignment, learner content access, learning progress, topic assessments and certificate records within the existing ASP.NET WebForms ERP application.

## 2. Technology and integration boundary

| Area | Current implementation |
|---|---|
| Web application | ASP.NET WebForms on the existing .NET Framework application |
| Language | C# |
| UI lifecycle | Existing WebForms page lifecycle and master-page composition |
| Data access | Static `LmsStore` class using ADO.NET / `System.Data.SqlClient` |
| Database | SQL Server; LMS tables are defined by `scripts/create_lms_module.sql` |
| Authentication context | Existing ERP session |
| Employee identity | Session `WORKMAN`; employee master is `tbl_Employee_Mustertable` |
| Authorization | Existing `AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsAdmin)` |
| Progress endpoint | `lms_progress.ashx` / `lms_progress.ashx.cs` |
| Styling | `css/lms.css` |
| Upload storage | Existing application path under `erp_images/Lms` (verify exact deployment path/configuration before operational use) |
| Certificates | Existing iTextSharp-based certificate generation in the LMS implementation |

No new repository, service layer, dependency-injection container or separate application host is introduced by the Phase-1 implementation.

## 3. Main source components

Paths are relative to the repository root.

| Component | Responsibility |
|---|---|
| `WebApplication1/bussiness/production/lms_home.aspx(.cs)` | eLMS landing page and summary counts |
| `WebApplication1/bussiness/production/lms_admin.aspx(.cs)` | Course, topic and question administration |
| `WebApplication1/bussiness/production/lms_assign.aspx(.cs)` | Assignment-rule management, preview, refresh and exclusions |
| `WebApplication1/bussiness/production/lms_mylearning.aspx(.cs)` | Learner's assigned topics and course certificates |
| `WebApplication1/bussiness/production/lms_learn.aspx(.cs)` | Topic content player, progress display and quiz submission |
| `WebApplication1/bussiness/production/lms_progress.ashx(.cs)` | HTTP progress reporting endpoint |
| `WebApplication1/bussiness/production/LmsStore.cs` | Central LMS SQL/data-access and business operations |
| `WebApplication1/bussiness/production/webmaster.Master(.cs)` | Existing ERP master page and navigation visibility |
| `WebApplication1/bussiness/production/css/lms.css` | LMS-specific presentation styles |
| `scripts/create_lms_module.sql` | Additive LMS schema and permission-code installation script |

## 4. Logical component flow

```text
Existing ERP login/session
        |
        +--> webmaster.Master navigation
        |
        +--> lms_home.aspx
                 |
                 +--> lms_admin.aspx
                 |      Course / Topic / Question setup
                 |
                 +--> lms_assign.aspx
                 |      Rules / Preview / Refresh / Exclusions
                 |
                 +--> lms_mylearning.aspx
                        Assigned learning / certificates
                              |
                              +--> lms_learn.aspx
                                      Content player
                                      Quiz submission
                                      |
                                      +--> lms_progress.ashx
                                      |
                                      +--> LmsStore
                                               |
                                               +--> SQL Server LMS tables
                                               +--> Existing employee master
```

This diagram is a logical view of the current source. It does not imply a separate API tier or background worker.

## 5. Data access and transaction boundary

`LmsStore` is a static class containing SQL operations and LMS workflow logic. The implementation uses ADO.NET connections, commands, parameters and transactions directly. The class is not a repository abstraction and must not be documented as one.

The following operations use transaction boundaries in the current implementation:

- `SaveQuestion` updates the question and replaces its option rows within a SQL transaction.
- `SaveRule` uses a transaction for parent and employee-code child changes. The accepted D2 remediation checks the parent UPDATE row count before modifying child rows.
- Other methods must be assessed individually from their current source; do not infer a transaction merely because operations are related.

## 6. Identity and authorization dependencies

- `LmsStore.EnsureLoggedIn(Page)` checks the existing ERP session values and redirects to `~/login.aspx` when required values are missing.
- `LmsStore.CurrentWorkman(Page)` reads `Session["WORKMAN"]`.
- `LmsStore.CanAdminister()` delegates to the existing `AuthorizationService`.
- The SQL script inserts the `LMS_ADMIN` permission code into `dbo.tlb_permissions` when that table exists and the code is absent.
- The script does not insert learner or admin navigation rows into `dbo.tlb_EmployeePermissions`; those examples are commented out.
- The master-page navigation currently reveals eLMS menu entries through the existing permission visibility model. Learner menu visibility remains a known delivery/configuration gap pending role mapping.

## 7. Current design constraints

Preserve the existing WebForms and ERP integration contracts:

- Page lifecycle, postback behavior, control IDs and ViewState.
- Existing ERP session identity and authorization behavior.
- Existing SQL parameter contracts, result shapes and transaction semantics.
- Existing employee master and legacy permission tables.
- Existing course/topic/attempt/certificate behavior unless an approved defect correction changes it.

Do not introduce broad modernization as part of targeted UAT remediation.

## 8. Known current-state risks requiring UAT adjudication

See [05 — UAT Findings Register](05_UAT_Findings_Register.md). The highest-priority source-audit items include learner-visible stored XSS in quiz question output (N1), client-supplied progress mode (R10), question deletion ownership/history concerns (D4/D5), quiz scoring/history concerns (R7/R8), certificate completion conditions (R11), and learner navigation access (U1). These were source-audit findings, not runtime-reproduced defects at the time of the audit.
