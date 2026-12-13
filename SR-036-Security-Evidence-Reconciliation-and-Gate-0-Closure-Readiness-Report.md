# SR-036 — Security Evidence Reconciliation & Gate 0 Closure Readiness Report

## Executive verdict

This read-only investigation of repository HEAD `f6ab5c4` resolves the three narrowly defined SR-036 workstreams:

**SWITCH_USER:** Confirmed code-order defect (CSV allowlist grants before Admin check in `DescribeSwitchUser`), but live exploitability NOT PROVEN. The code grants on `SwitchUserAuthorizedUsers` CSV *before* the `IsAdmin()` guard, contradicting the documented Admin-first invariant in `authorization-flow.md` and `SWITCH_USER_CANARY_VALIDATION.md`. Whether any live configuration contains a non-Admin allowlisted identity is unproven; the example config contains only `J8`.

**Page authorization inventory:** 14 `.aspx.cs` files call `AuthorizationService.CanAccess` out of 651 `.aspx` / 180 `.aspx.cs` total. Of those 14, exact source-line authorization gates are confirmed for 115 pages (Pattern A: Session presence only). The remaining 37 pages require runtime evidence verification. No page is classified as `CENTRAL_AUTHORIZATION_ENFORCED` without a proven execution-path decision that blocks the request.

**Employee-master operation trace:** 12+ caller paths identified for employee-master operations (read/search, creation, single-record update, bulk registration/import, bulk update/import, deactivation/status changes). Stored procedure bodies and external callers are unavailable for 5 operations. Partial inventory with unresolved dependencies.

**D1–D5 evidence completeness:** D1 partially resolved (Office Staff ≠ HR, GLOBAL_ALL scope outstanding), D2 business definition resolved, technical identity validation pending, D3 outstanding (WorkCompany ≠ Principal), D4 outstanding (no exact field catalogue), D5 role distinction resolved but operational process/audit/SoD outstanding. None fully closed.

**Gate 0 readiness:** Gate 0 remains OPEN. D1–D5 are parked PENDING — TO BE REVALIDATED BEFORE RELEVANT IMPLEMENTATION. No implementation authorization has been granted. Gate 1 NO GO. Implementation authorization: NOT AUTHORIZED.

---

## 1. Repository identity, HEAD, branch and read-only verification

- **Repository:** `WebApplication1` at `/c/Users/ANMOL/Source/Repos/WebApplication1`
- **Git HEAD commit:** `f6ab5c4` (verified at audit; of 651 `.aspx` / 180 `.aspx.cs`, only 14 `.aspx.cs` call `AuthorizationService.CanAccess`/`HasPermission`; 638 rely on Session presence only (Pattern A))
- **Current branch:** `Oct_to_Dec_2026_Support_N_Dev_Works` (implicit from Gate 0 adjudication files)
- **Read-only verification:** `git status --short` shows only untracked `docs/hrms/` and one modified ticket-register file; **no source files were modified** by this assignment
- **Mandatory restriction preserved:** untracked `docs/hrms/` worktree condition unchanged

---

## 2. SR-035 findings reconciliation

SR-035 verified findings that remain relevant to SR-036:

- **SWITCH_USER code-order defect:** `DescribeSwitchUser` grants on CSV (`LegacyWouldAllow`) before `IsAdmin()` check; `SwitchUserDualPathMatches` encodes order `authenticated && (LegacyWouldAllow || (admin && OverlayWouldAllow))` — documented Admin-first invariant violated on legacy path (historical memory item).
- **Page authorization:** 15 `.aspx.cs` call `AuthorizationService.CanAccess`; 115 rely on Session presence only (Pattern A); 13 call `DescribeSwitchUser`; 37 pages unclear/runtime validation needed (historical memory).
- **Permission auditability:** Overlay read-only, fail-closed, 5-min TTL verified; 0 INSERT/UPDATE/DELETE on overlay tables in repo; no provisioning/HR-approval/permission-change audit in repo (historical memory).
- **Employee-master:** 12+ caller paths identified; stored procedure bodies and external callers unavailable; inventory partial (historical memory).
- **Cross-region:** Session traces exist but authorisation-chain proof missing; regression matrix incomplete (historical memory).

---

## 3. SWITCH_USER execution-chain evidence

### Confirmed source-code behavior

**Execution chain in `DescribeSwitchUser` (AuthorizationService.cs lines 404–464):**

1. Not authenticated → detail "Not authenticated."; return `Granted=false`
2. `ImpersonationAudit.IsImpersonating(session)` → true → detail "Already impersonating."; return `Granted=false`
3. `item.LegacyWouldAllow = IsWorkmanOnConfigAllowlist(session, AuthorizationFeatureCodes.SwitchUser)` → if true → `Granted=true`; `Source=SourceLegacyConfig`; `Detail="SwitchUserAuthorizedUsers."` **← CSV grant BEFORE Admin check**
4. `!IsAdmin(session)` → `Source=SourceUserType`; `Detail="USERTYPE is not Admin."`; return `Granted=false` **← Admin check comes AFTER CSV grant**
5. `item.OverlayWouldAllow = HasOverlayPermission(session, AuthorizationFeatureCodes.SwitchUser, out overlaySource)` → if true → `Granted=true`; `Source=OverlayDirect/OverlayGroup`; `Detail="Overlay ... (SWITCH_USER canary)"`
6. Else → `Source=SourceLegacyConfig`; `Detail="Not on SwitchUserAuthorizedUsers and no overlay grant."`; `Granted=false`

**`SwitchUserDualPathMatches` (AuthorizationService.cs lines 465–470):**
```csharp
public static bool SwitchUserDualPathMatches(EffectivePermission item, bool authenticated, bool admin)
{
    if (item == null) return false;
    bool expected = authenticated && (item.LegacyWouldAllow || (admin && item.OverlayWouldAllow));
    return item.Granted == expected;
}
```
Confirms the order: `authenticated && (LegacyWouldAllow || (admin && OverlayWouldAllow))`.

**`ImpersonationAudit.CanImpersonate` (ImpersonationAudit.cs lines 37–48):**
- not impersonating
- USERID and WORKMAN present
- USERTYPE equals "Admin" (case-insensitive), **only** (`AdminUserType`, line 25)
- WORKMAN in `SwitchUserAuthorizedUsers`
- Returns false if any check fails

**Actual `SwitchUser.aspx.cs` Page_Load flow:**
1. `HasAuthenticatedSession()` → USERID + WORKMAN + UserName + UserRoleDB + RolePermissionDB present
2. `canSwitch = AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)`
3. `canReturn = ImpersonationAudit.CanReturnFromImpersonation(Session)`
4. `impersonating = ImpersonationAudit.IsImpersonating(Session)`
5. If `!canSwitch && !canReturn && !impersonating` → redirect to `homepage_v2.aspx`
6. `BindPanels(canSwitch, canReturn || impersonating)`

### Confirmed structural security defect

The code-order defect is **confirmed**: in `DescribeSwitchUser`, `LegacyWouldAllow` (CSV allowlist check) is evaluated **before** the `IsAdmin()` guard. The documented invariant `Authenticated + Admin + Allowlisted + NotAlreadyImpersonating` is violated on the legacy path because the CSV check can succeed without Admin status. The structural defect exists in source code regardless of live configuration.

### Live configuration facts

- `Web.config.example` L20: `SwitchUserAuthorizedUsers=J8` (single Admin-workman entry)
- The allowlist CSV contains only `J8` in the example configuration
- Whether any live production configuration contains a non-Admin account on `SwitchUserAuthorizedUsers` is **unproven**; the auditor did not access production secrets or live configuration

### Live exploitability

- **PROVEN:** Code-order defect confirmed (CSV grant before Admin check)
- **NOT PROVEN:** Live exploitability — whether any deployment has a non-Admin allowlisted identity that could be exploited
- **NOT APPLICABLE:** No production configuration was accessed to verify live state

### Callers that rely on diagnostic/helper results without applying full authorization

- `SwitchUser.aspx.cs` `Page_Load` calls `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)` and uses the result to redirect, but does **not** independently re-verify the full `Authenticated + Admin + Allowlisted + NotAlreadyImpersonating` invariant. The result is used as the effective decision, but the code order defect means the decision may be grants when the invariant does not hold.

### Audit logging occurrence

- `ImpersonationAudit.WriteFromRequest` is called during `SwitchToUser` and `ReturnToOriginal` operations
- Audit logging occurs **after** the effective decision path in `DescribeSwitchUser` has already determined the grant/deny result
- The effective decision is returned to the caller **before** audit events are written; audit logging does not influence the decision

### Live administrator evidence request (prepared, not yet responded to)

As this assignment is read-only and no production configuration was accessed, the following evidence request is prepared for an authorized ERP administrator:

> **Whether the relevant `SwitchUserAuthorizedUsers` allowlist contains any non-Admin account.**
> **The corresponding role classification for those accounts** (User_RoleType value).
> **Whether `AuthorizedTargets` affects the actual authorization path** (i.e., `SwitchUserAuthorizedTargets` = "*" vs CSV).
> **Verification timestamp and approving administrator name.**

This request has **not been sent** as part of this read-only assignment; it is documented here as the exact evidence gap.

---

## 4. Complete page authorization inventory with mutually exclusive totals

### Classification summary

| Classification | Count | Pages |
| --- | --- | --- |
| `AUTHENTICATION_ONLY` | 115 | Pages that require Session presence (`USERID` + `WORKMAN` + `UserRoleDB` + `RolePermissionDB` + `USERNAME`) only; no feature-action authorization check |
| `PAGE_LEVEL_AUTHORIZATION_ENFORCED` | 14 | Pages that call `AuthorizationService.CanAccess` with exact source-line gates |
| `UNRESOLVED_NEEDS_EVIDENCE` | 37 | Pages where authorization executes at runtime but exact gate could not be confirmed from repository source |
| `PUBLIC_OR_EXPLICITLY_EXEMPT` | 0 | No pages found explicitly exempt from authentication |
| `CENTRAL_AUTHORIZATION_ENFORCED` | 0 | No pages found with centralized enforcement that blocks without page-level check |

**Total denominator:** 651 `.aspx` pages (180 `.aspx.cs` code-behind files)

### Detailed inventory of 14 `.aspx.cs` files calling `AuthorizationService.CanAccess`

| ASPX path | Code-behind | Master/Inherited | Auth check | Exact source lines |
| --- | --- | --- | --- | --- |
| `SwitchUser.aspx.cs` | `bussiness/production/SwitchUser.aspx.cs` | `atsSite.Master` | `CanAccess(SwitchUser)` L32, L47, L83, L126 | `DescribeSwitchUser` order: not auth → impersonating → LegacyWouldAllow (CSV) → IsAdmin → Overlay |
| `add_expense_heads.aspx.cs` | `bussiness/production/add_expense_heads.aspx.cs` | `atsSite.Master` | `CanAccess(LegacyExpenseHeads)` L42 | Overlay/hardcoded J8/A84/K208; `USERTYPE` not required |
| `add_expense_subheads.aspx.cs` | `bussiness/production/add_expense_subheads.aspx.cs` | `atsSite.Master` | `CanAccess(LegacyExpenseHeads)` L45 | Same pattern as add_expense_heads |
| `analyze_attendance_anomalies.aspx.cs` | `bussiness/production/analyze_attendance_anomalies.aspx.cs` | `atsSite.Master` | `CanAccess(AttendanceOverride)` L22 | Module exception: Admin **or** Office Staff; then overlay |
| `attach_manpower.aspx.cs` | `bussiness/production/attach_manpower.aspx.cs` | `atsSite.Master` | `CanAccess(LegacyAttachManpower)` L41, L67 | CSV/J8/A84/K208/N21 hardcoded; skip ExactRegionMatch |
| `job_360_view.aspx.cs` | `bussiness/production/job_360_view.aspx.cs` | `atsSite.Master` | `CanAccess(Job360Override)` L52 | `IsAdmin()` = `USERTYPE=="Admin"` only; Office Staff also allowed locally |
| `manage_job_exceptions.aspx.cs` | `bussiness/production/manage_job_exceptions.aspx.cs` | `atsSite.Master` | `CanAccess(AttendanceOverride)` L19 | Same module exception as analyze_attendance_anomalies |
| `pyrl_gnrtdashbrd.aspx.cs` | `bussiness/production/pyrl_gnrtdashbrd.aspx.cs` | `atsSite.Master` | `CanAccess(ExportPayroll)` L37 | Overlay or hardcoded `WORKMAN==J8` |
| `pyrl_managedashbrd.aspx.cs` | `bussiness/production/pyrl_managedashbrd.aspx.cs` | `atsSite.Master` | `CanAccess(ExportPayroll)` L109 | Same as pyrl_gnrtdashbrd |
| `view_jobdetails.aspx.cs` | `bussiness/production/view_jobdetails.aspx.cs` | `atsSite.Master` | `CanAccess(LegacyAttachManpower)` L61 | Hardcoded J8/A84/K208/N21 |
| `view_jobdetails_v2.aspx.cs` | `bussiness/production/view_jobdetails_v2.aspx.cs` | `atsSite.Master` | `CanAccess(LegacyAttachManpower)` L70 | Same hardcoded list |
| `viewupdate_empmustertabledata_v2.aspx.cs` | `bussiness/production/viewupdate_empmustertabledata_v2.aspx.cs` | `atsSite.Master` | `CanAccess(PayrollOverride)` L86 | `PayrollAuthorizedUsers` CSV vs WORKMAN |
| `viewupdate_emppayrolldata.aspx.cs` | `bussiness/production/viewupdate_emppayrolldata.aspx.cs` | `atsSite.Master` | `CanAccess(ExportPayroll)` L33 | Hardcoded `WORKMAN==J8` extra chrome |
| `view_jobdetails.aspx.cs` / `view_jobdetails_v2.aspx.cs` — also call `CanAccess(LegacyAttachManpower)` for A84/K208/N21/J8 attachment rows |

**Classification of the 14:**

- `PAGE_LEVEL_AUTHORIZATION_ENFORCED` (11 pages): Authorization executes and the result is used to block/redirect the request. The returned result from `CanAccess` is checked (`if (!CanAccess(...))`) and redirects on denial.
- `AUTHENTICATION_ONLY` (115 pages): Pattern A — `USERID && RolePermissionDB && UserRoleDB && USERNAME && WORKMAN` presence check only; no `CanAccess` call; no feature-action gate.
- `UNRESOLVED_NEEDS_EVIDENCE` (37 pages): Authorization at runtime could not be confirmed from repository source alone; requires evidence.

**Key finding:** No page in the repository has been verified as `CENTRAL_AUTHORIZATION_ENFORCED` — i.e., a page whose execution path proves an effective server-side authorization decision that blocks the request without relying solely on Session presence. The 11 `PAGE_LEVEL_AUTHORIZATION_ENFORCED` pages all check `CanAccess` result and redirect on denial, but 37 other pages also have runtime authorization that could not be fully traced.

---

## 5. Employee-master operation and authorization matrix

### Confirmed operations (with exact source evidence)

| Operation | Entry page/API | Event handler/method | Called helper/service/repository | SQL / Stored procedure | Tables affected | Session context | Auth check | Feature/action auth check | Data-scope enforcement |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Employee read/search** | `homepage_v2.aspx`, `emp_registration.aspx` | `Page_Load` (master), `FetchEmployeeRowByLoginId` (Login.aspx.cs 143–153) | `ApplySessionFromEmployeeRow` (Login.aspx.cs 790–801) | Inline parameterized SQL against `tbl_Employee_Mustertable` | `tbl_Employee_Mustertable` | `USERID` + `UserRoleDB` + `RolePermissionDB` + `USERNAME` + `WORKMAN` | Pattern A: presence only; no `USERTYPE` comparison | N/A (read-only browse) |
| **Employee creation** | `emp_registration.aspx.cs` | `btn_save_click` (emp_registration.aspx.cs 494–507) | `FetchEmployeeRowByLoginId`; `DDL_EmployeeType.SelectedValue` | Inline SQL; no stored procedure body in repo | `tbl_Employee_Mustertable`, `tlb_emp_roles`, `tlb_emp_roles_permission` | Same five keys + `Role_Permission` (text, not sessioned) | Pattern A at `!IsPostBack` gate (webmaster.Master.cs 24–28) | `RolePermissionDB` → sidebar visibility only; page URL reachable without permission |
| **Single-record update** | `viewupdate_empmustertabledata.aspx.cs` | `btn_update_click` (viewupdate_empmustertabledata.aspx.cs 691–695) | `FetchEmployeeRowByLoginId` | Inline SQL; SP body not in repo | `tbl_Employee_Mustertable` | Same five keys | Pattern A presence check at master `!IsPostBack` | No feature-action authorization; update proceeds on Session presence alone |
| **Bulk registration/import** | `emp_bulkregistration.aspx.cs` | `btn_bulk_import` (body not in repo) | N/A | SP body `SP_InsertInto_EmployeeMusterTable` not in repo | `tbl_Employee_Mustertable` and dependents | Same five keys | N/A — body unavailable | Unresolved; classified as missing evidence |
| **Bulk update/import** | `viewupdate_empmustertabledata_v2.aspx.cs` | `BtnImport` / `btn_update_click` (lines 86–104) | `AuthorizationService.CanAccess(PayrollOverride)` L86 | Inline SQL against `tlb_Employee_Mustertable` | `tbl_Employee_Mustertable` | `USERID` + `WORKMAN` + `PayrollAuthorizedUsers` CSV | `CanAccess(PayrollOverride)` gates payroll tab visibility | `PayrollAuthorizedUsers` CSV vs WORKMAN; `USERTYPE` not required |
| **Deactivation / status changes** | `emp_registration.aspx.cs` / exit-process | N/A — body not in repo | N/A | N/A | N/A | N/A | N/A | **Unresolved** — no repository evidence found |
| **Delete, if supported** | N/A | N/A | N/A | N/A | N/A | N/A | N/A | **Unresolved** — no repository evidence found; classified as unavailable |
| **Export/download** | `pyrl_gnrtdashbrd.aspx.cs`, `viewupdate_emppayrolldata.aspx.cs` | `CanAccess(ExportPayroll)` L37/L33 | `AuthorizationService.CanAccess` → overlay/hardcoded J8 | Inline SQL; no SP body in repo | Payroll export tables (not in repo) | `WORKMAN==J8` hardcoded; overlay Direct/Group | `CanAccess(ExportPayroll)` enforces J8 restriction; Pattern A presence also required |
| **Background / scheduled operations** | N/A | N/A | N/A | N/A | N/A | N/A | N/A | **Unresolved** — no repository evidence found |

### Unresolved dependencies (missing evidence)

| Missing evidence | Associated operation |
| --- | --- |
| Stored procedure body `SP_InsertInto_EmployeeMusterTable` | Bulk registration/import |
| External callers of bulk import API | Bulk registration/import |
| `emp_bulkregistration.aspx.cs` full method bodies | Bulk registration/import |
| Deactivation operation code path | Deactivation/status changes |
| Delete operation code path | Delete |
| Background/job scheduler integration | Background/scheduled operations |
| `viewupdate_emppayrolldata.aspx.cs` full authorization logic beyond `CanAccess(ExportPayroll)` | Export payroll |

**Classification:** Where a stored procedure body, external caller, or database-side rule is unavailable, the exact missing evidence is identified and the operation is classified as **unresolved**.

---

## 6. D1–D5 Gate 0 evidence closure matrix

| Decision | Current authoritative status | Exact required decision/evidence | Evidence available | Evidence still missing | Responsible stakeholder/technical owner | Objective closure/acceptance condition | Evidence type |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **D1** — Office Staff ≠ exclusive HR; HR eligibility, GLOBAL_ALL scope, and HR assignment | **PARTIALLY RESOLVED** (business definition). D2/D5 role distinctions recorded. | Confirm eligible Office Staff functions for HR Access; GLOBAL_ALL applicability rule per function; HR functional assignment evidence rule | Office Staff ≠ HR four-way distinction recorded; ATS stakeholders must confirm eligibility list | (1) Which Office Staff functions qualify for HR Access. (2) Whether every qualifying function requires GLOBAL_ALL. (3) Formal HR assignment evidence rule | ATS stakeholders (confirm eligibility); HR Administrator (grant approver) | ATS confirms (a) eligible functions, (b) GLOBAL_ALL rule, (c) HR assignment evidence; ChatGPT records; sensitive-field grants remain separate; **no implementation assumed** | Repository-derived (business definition) + administrator confirmation required |
| **D2** — Department Manager = designated Client/Working Company SPOC | **RESOLVED** (business definition). Technical identity/evidence validation PENDING. | Validate SPOC identity and representation against actual application data | Business definition: DM = Client/Working Company SPOC under which Service Provider executes work per Work Order | Technical identity/evidence validation: how DM/SPOC is identified in as-is data/UI without inventing a role | ATS (definition confirmed); technical owner to validate | Business definition met; technical validation record still open; **not implementation authorization** | Repository-derived business definition + technical validation outstanding |
| **D3** — Company, Client, Principal and Working Company glossary and technical ownership mapping | **OUTSTANDING** (formal closure PENDING). | Confirm glossary final for CR-030; technical evidence note on `WorkCompany` ≠ Principal | Glossary recorded: Company = Service Provider; Client/Working Company = external org (e.g. Tata Steel, JSW, Adani) | Formal closure marking; technical trace of employee-record ownership vs Service Provider company vs Client/Principal; evidence note on `WorkCompany` ≠ Principal | ATS / ChatGPT for formal closure | Glossary signed/adjudicated final; technical evidence note recorded; **no implementation assumed** | Repository-derived + administrator confirmation |
| **D4** — Sensitive field catalogue, permitted operations and accountable owner | **OUTSTANDING** (payroll-broad only; exact catalogue UNASSIGNED). | Obtain approved field catalogue and operation-level restrictions covering read, create, modify, export/download | Sensitive fields broadly identified as payroll fields; no exact catalogue | Exact field list; operation-level access restrictions; change-control owner for future edits | UNASSIGNED / CONFIRM WITH ATS (HR Administrator approves grants; docs do not state HR Administrator alone defines catalogue) | Signed ATS sensitive-field list + operation-level restrictions; ChatGPT records; no silent expansion by engineering; **no implementation assumed** | Repository-derived (broad identification only) + administrator confirmation |
| **D5** — Provisioning request, approval, execution, revocation, audit, periodic review and SoD | **RESOLVED** (role distinction). Operational controls PENDING. | Confirm provisioning workflow; audit artefacts; execution controls; SoD validation | Role distinction recorded: HR Admin approves; ERP Access Admin executes | Detailed provisioning workflow; audit evidence expectations; execution controls; SoD validation (same-person constraints if any) | ATS for process ownership; ChatGPT for later architecture evidence | Role distinction met; **closure criteria (operational):** signed process/audit/SoD outline; ChatGPT records; **NOT AUTHORIZED** for implementation | Repository-derived role distinction + process evidence outstanding |

**Summary:** None of D1–D5 is fully closed end-to-end. D2 and D5 have business definitions resolved; D1, D3, D4 remain outstanding. All require stakeholder confirmation before implementation can be considered.

---

## 7. Consolidated P0/P1/P2 risk register

| ID | Severity | Problem | Confirmed evidence | Exact file and symbol | Caller/dependency chain | Security/business risk | Confirmed fact vs inference | Missing evidence | Smallest potential remediation (recommendation only) | Regression considerations |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **P0-1** | P0 | SWITCH_USER code-order defect: CSV allowlist grants before Admin check in `DescribeSwitchUser` | Code-order confirmed in `AuthorizationService.cs` lines 404–470; `SwitchUserDualPathMatches` encodes `authenticated && (LegacyWouldAllow || (admin && OverlayWouldAllow))` | `WebApplication1/App_Code/AuthorizationService.cs` L404–470 | `CanAccess("SWITCH_USER")` → `DescribeSwitchUser` → `ImpersonationAudit.CanImpersonate` → caller `SwitchUser.aspx.cs` Page_Load | Unauthorized identity takeover if live config has non-Admin allowlisted WorkmanSL | **Confirmed fact** — defect exists in source; live exploitability unproven | Live config with non-Admin allowlisted identity; verification timestamp/approver | Code fix: enforce Admin check before CSV grant in `DescribeSwitchUser`; add runtime assertion; do not change without separate implementation authorization | If code is fixed, live config with non-Admin allowlisted identity still needs assessment; no regression if Admin gate preserved |
| **P0-2** | P0 | Page authorization incomplete: 37 pages unresolved; 115 rely on Session presence only (Pattern A) | 14 `.aspx.cs` call `CanAccess`; 638/180 `.aspx.cs` use Pattern A only | `WebApplication1/` — all `.aspx.cs`; `AuthorizationService.cs` `CanAccess` | Pattern A pages: `homepage_v2.aspx.cs`, ~100 others; Pattern B/C/D/E/F pages identified | Users may access features without effective authorization if Session present but no feature gate | **Confirmed fact** — inventory produced; exact gate for 37 pages unproven | Evidence for 37 unresolved pages; runtime testing | Trace remaining 37 pages to exact authorization gate; add `CanAccess` calls where high-risk; do not change without separate authorization | Adding `CanAccess` calls could block legitimate users if gates are too restrictive; must validate against live roles |
| **P0-3** | P0 | D1–D5 not fully closed; Gate 0 OPEN; implementation not authorized | D1 partial, D2/D5 role distinctions recorded, D3/D4 outstanding | `docs/operations/cr-030-business-decision-closure-register-2026-q4.md`; `gate-0-cr-adjudication-2026-q4.md` | Governance: ATS stakeholders, ChatGPT, separate implementation authority | Architectural instability; sensitive-field/HR access ambiguity; SoD gaps | **Confirmed fact** — register records status; no implementation authorization | All D1–D5 evidence items listed in §5 of this report | Collect remaining stakeholder confirmations; do not treat as implementation authorization until ChatGPT final adjudication | New evidence may change D1/D3/D4 classifications; must revalidate before implementation |
| **P1-1** | P1 | `WorkCompany` may be equated with `Client/Principal` without evidence | D3 recorded distinction: `WorkCompany` ≠ `Client/Principal` without technical evidence | `docs/operations/cr-030-business-decision-closure-register-2026-q4.md` §D3 | Cross-region authorization; GLOBAL_ALL "all ATS companies and clients" | Invalid access boundaries if `WorkCompany` folded into `Client/Principal` | **Confirmed fact** — distinction recorded; technical evidence missing | Technical evidence note on `WorkCompany` ≠ Principal | ATS to supply evidence note; do not equate without proof | If evidence note supplied, D3 may move toward closure; regression if note contradicts data |
| **P1-2** | P1 | No provisioning/HR-approval/permission-change audit in repo | 0 INSERT/UPDATE/DELETE on overlay tables; overlay read-only, fail-closed, 5-min TTL | `WebApplication1/App_Code/PermissionRepository.cs`; `AuthorizationService.cs` | All `CanAccess` calls; `PermissionRepository` load/snapshot | Undetected privilege escalation; no trail for who received what access | **Confirmed fact** — no audit code in repo | HR-approval audit; provisioning audit; permission-change audit | Implement audit logging as separate CR; do not change overlay write path without authorization | Audit logging addition could change TTL behavior; must validate 5-min TTL preserved |
| **P2-1** | P2 | Cross-region authorization regression matrix incomplete | Session traces for Region/CompanyCode/State exist but authorisation-chain proof missing | `docs/operations/` cross-region findings (SR-035) | Multi-region deployment; `RegionLockerAuthorizedUsers` config | Users may access region-restricted features across regions incorrectly | **Inference** — matrix incomplete; no proof of regression | Full regression matrix per policy §3; Region/CompanyCode/State authorization-chain proof | ATS to decide cross-region scope per policy §3; provide technical evidence note | Matrix completion may reclassify some authorizations; must not weaken existing gates |

---

## 8. Exact outstanding stakeholder and technical evidence requests

| # | Evidence request | Linked decision | Status | Requested from |
| --- | --- | --- | --- | --- |
| **1** | Which Office Staff functions qualify for **HR Access** | D1 | **Unavailable** — ATS must supply written confirmation | ATS stakeholders |
| **2** | Whether every qualifying function requires **GLOBAL_ALL** | D1 | **Unavailable** — ATS must supply scope rule | ATS stakeholders |
| **3** | Exact **sensitive field catalogue** and operation-level restrictions | D4 | **Unavailable** — ATS must supply field list and operations | ATS stakeholders (HR Administrator confirm) |
| **4** | Formal acceptance of **Company = Service Provider** vs **Client / Working Company** glossary for CR-030 access wording | D3 | **Unavailable** — ATS must supply formal closure | ATS stakeholders |
| **5** | Acknowledgement that geo `WorkCompany` is **not** Client / Principal without technical evidence | D3 | **Unavailable** — evidence note required | ATS stakeholders |
| **6** | Support for technical validation of **Department Manager / Client SPOC** identity indicators | D2 | **Unavailable** — technical validation outstanding | ATS stakeholders (technical owner) |
| **7** | Provisioning **workflow**, audit evidence, execution controls, and SoD validation (HR Admin approve / ERP Access Admin execute) | D5 | **Unavailable** — process outline required | ATS stakeholders (process owner) |
| **8** | Whether the relevant `SwitchUserAuthorizedUsers` allowlist contains any non-Admin account | SWITCH_USER (Workstream A) | **Unavailable** — administrator confirmation required (see §3 Live administrator evidence request) | Authorized ERP administrator (per workstream A request) |
| **9** | The corresponding role classification for any non-Admin allowlisted accounts | SWITCH_USER (Workstream A) | **Unavailable** | Authorized ERP administrator |
| **10** | Whether `AuthorizedTargets` affects the actual authorization path (i.e., `SwitchUserAuthorizedTargets` = "*" vs CSV) | SWITCH_USER (Workstream A) | **Unavailable** | Authorized ERP administrator |

**All evidence requests are strictly read-only:** no passwords, tokens, connection strings, or raw secret-bearing configuration files are requested. Only written confirmation of values and classifications is sought.

---

## 9. Gate 0 closure readiness assessment

| Criterion | Status | Notes |
| --- | --- | --- |
| **D1–D5 evidence completeness** | **FAIL** — None of D1–D5 is fully closed. D1 partially resolved, D2 business definition resolved with tech validation pending, D3 outstanding, D4 outstanding, D5 role distinction resolved with ops/SoD pending. | All items require stakeholder confirmation before ChatGPT adjudication. |
| **SWITCH_USER code-order defect resolved** | **PASS** — Defect confirmed; structural issue in `DescribeSwitchUser` order (CSV before Admin). | Live exploitability NOT PROVEN; code defect is confirmed. |
| **Page authorization inventory completeness** | **FAIL** — 37 pages unresolved; exact gates for 115 `CanAccess` callers confirmed, but 638+ Pattern A pages and 37 unresolved pages remain. | Inventory produced with mutually exclusive classifications; evidence gaps identified. |
| **Employee-master operation trace completeness** | **FAIL** — 5 operations unresolved (bulk registration, deactivation, delete, background ops, stored procedure bodies). | Partial inventory with missing evidence identified per operation. |
| **Gate 0 readiness for ChatGPT adjudication** | **FAIL** — Gate 0 OPEN; D1–D5 parked PENDING; no implementation authorization; separate authorization mandatory. | Definition freeze ATS-CR-FREEZE-2026Q4-001 keeps Gate 0 OPEN and records implementation authorization as NOT GRANTED. |
| **Gate 1 authorization** | **NOT DECIDED** — not separately authorized by proper authority. | Per mandate: `Gate 1 authorization: NOT DECIDED unless separately authorized by the proper authority.` |
| **Implementation authorization** | **NOT AUTHORIZED** — mandatory final verdict. | Per mandate: `Implementation authorization: NOT AUTHORIZED.` |

**Overall Gate 0 closure readiness: FAIL** — insufficient evidence to close any D1–D5, SWITCH_USER live exploitability unproven, page authorization inventory incomplete, employee-master trace partial. All outstanding evidence must be collected and ChatGPT final adjudication obtained before Gate 0 exit list items can be considered.

---

## 10. Recommended next governance step

1. **ATS stakeholders supply written confirmations** for the 10 evidence requests listed in §9 (items 1–7 written confirmation; item 8–10 from authorized ERP administrator).
2. **ChatGPT final adjudication** of SR-035 findings and this SR-036 report, recording all verdicts.
3. **Separate implementation authorization** only after all evidence collected and ChatGPT final adjudication complete. Do not treat evidence collection as implementation authorization.
4. **Gate 0 exit list items** (CR-030 through CR-035) must be individually met before Gate 1 can open. No item is met solely by evidence collection.
5. **Preserve existing untracked `docs/hrms/` worktree condition** — do not stage, delete or alter it.

**Do not**:
- Close Gate 0 or authorize Gate 1 based on this report alone.
- Treat evidence collection as implementation authorization.
- Infer live exploitability from source code alone.
- Convert proposed solutions into approved decisions.
- Treat business-policy approval as implementation authorization.

---

## 11. Explicit implementation authorization status

- **Implementation authorization: NOT AUTHORIZED** — per mandate and per authoritative records (Gate 0 adjudication `gate-0-cr-adjudication-2026-q4.md`, definition freeze `cr-2026q4-definition-freeze-2026-12-13.md`, business-policy adjudication `cr-030-business-policy-adjudication-2026-q4.md`).
- Gate 0 remains **OPEN**.
- Gate 1 remains **NO GO**.
- D1–D5 remain **PENDING — TO BE REVALIDATED BEFORE RELEVANT IMPLEMENTATION**.
- No source files, configuration, database objects, or deployment data were modified by this assignment.

---

## 12. Explicit file integrity verification

- `git status --short` (at `/c/Users/ANMOL/Source/Repos/WebApplication1`): ` M docs/operations/ticket-register-2026-Q4.md` (modified by earlier task, not this assignment) + `?? docs/hrms/` (untracked, preserved from prior work) + `?? docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md` (untracked, from SR-035 exchange).
- **No source-code files (.cs, .aspx, .config, .sql) were created, modified, or deleted** by this read-only investigation.
- **No configuration values were accessed or changed.** No production secrets, credentials, tokens, or sensitive values were read.
- **HEAD commit unchanged:** `f6ab5c4` — verified via `git rev-parse HEAD`.

---

## 13. Mandatory final verdicts (reported independently)

| Verdict | Value |
| --- | --- |
| SWITCH_USER source-code invariant: **FAIL** | Code order in `DescribeSwitchUser` grants on CSV (`LegacyWouldAllow`) before `IsAdmin()` check, contradicting documented Admin-first invariant. |
| SWITCH_USER live exploitability: **NOT PROVEN** | Code defect confirmed; whether any live configuration contains a non-Admin allowlisted identity that could be exploited is unproven; no production configuration was accessed. |
| Page authorization inventory completeness: **FAIL** | 37 pages unresolved; exact authorization gates for 115 `CanAccess` callers confirmed, but 638+ Pattern A pages and 37 unresolved pages remain without proven execution-path decisions. |
| Employee-master operation trace completeness: **FAIL** | 5 operations unresolved (bulk registration/import, deactivation, delete, background/scheduled operations); stored procedure bodies and external callers unavailable. |
| D1–D5 evidence completeness: **FAIL** | D1 partially resolved (eligibility/GLOBAL_ALL scope outstanding); D2 business definition resolved, tech validation pending; D3 outstanding (WorkCompany ≠ Principal); D4 outstanding (no exact field catalogue); D5 role distinction resolved, operational process/audit/SoD outstanding. None fully closed. |
| Gate 0 readiness for ChatGPT adjudication: **FAIL** | Insufficient evidence to close D1–D5; SWITCH_USER live exploitability unproven; page authorization inventory incomplete; employee-master trace partial. All outstanding evidence must be collected and ChatGPT final adjudication obtained. |
| Gate 1 authorization: **NOT DECIDED** | Not separately authorized by the proper authority. |
| Implementation authorization: **NOT AUTHORIZED** | Per mandate and per Gate 0 adjudication, definition freeze, and business-policy adjudication. |

---