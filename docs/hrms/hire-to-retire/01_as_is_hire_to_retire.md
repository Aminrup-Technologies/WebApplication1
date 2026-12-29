# AS-IS — HRMS Hire-to-Retire Process Architecture

**Ticket:** SR-2026Q4-029  
**Document type:** Current-state process documentation (evidence-backed)  
**Scope:** Analysis only — no application behavior change  
**Evidence baseline modules:** `v2.2.3-governance-final` / LTS docs under `docs/modules/`  
**Runtime code root:** `WebApplication1/bussiness/production/` (plus public site pages)  
**Authority for “what exists”:** Source code + verified module docs. Planning packs are **not** AS-IS.

---

## 0. How to read this document

| Label | Meaning |
| --- | --- |
| **Operational** | Pages/methods exist and perform the named business action |
| **Partial** | Related UI/fields/menu exist, but the named HRMS workflow is incomplete or stubbed |
| **Not found** | No dedicated ASPX/workflow for this lifecycle area in the repository |
| **Verified** | Confirmed in code or module doc cited below |
| **NOT VERIFIED** | Claimed elsewhere without source/runtime proof in this pass |

Do **not** treat a database column, menu label, or `#` href as a complete process.

---

## 1. Overall lifecycle overview (AS-IS)

ATS today is an **ERP workforce operations system**, not a full classic HRMS suite. The practical hire-to-retire path that exists in code is:

```text
Public careers (optional)
    → Employee registration / bulk registration (muster insert, WorkStatus=Active)
    → Login via Session builder (ApplySessionFromEmployeeRow)
    → Employee master maintain (view/update muster, gate/safety, payroll wage fields)
    → JOBID attach / IN-OUT punch / approval (attendance + OT)
    → Attendance sheets / anomaly override
    → Payroll generation / deductions / advances / statutory sheets
    → Parallel: CSM/e-LMS training; Helpdesk grievances
    → Exit = manual muster field update (DOR/DOE/DO_Relief/ExitType/WorkStatus)
         — no dedicated exit, clearance, F&F, or letter modules
```

**Employment stage machine:** Not implemented. Status is primarily `WorkStatus` on `tbl_Employee_Mustertable` (e.g. Active / Temporary / exit-related values on update UIs).

**Deployment / Principal / mobilization lifecycle:** Not implemented as a separate employment-vs-deployment model. Geo contractor cascade + Work Orders + JOBID manpower are operational for site work, but there is no principal-employer master or mobilize/demobilize employment layer as described in Q4 R2R CRs.

---

## 2. Lifecycle area status matrix (AS-IS)

| # | Lifecycle area | AS-IS status | Evidence summary |
| --- | ---: | --- | --- |
| 1 | Workforce Planning & Manpower Requisition | **Partial** | JOBID hub / attach manpower / WO usage — not HR manpower requisition ATS |
| 2 | Recruitment & Candidate Management | **Partial** | Public `career.aspx` / `apply.aspx` only |
| 3 | Interview & Selection | **Not found** | — |
| 4 | Offer Management | **Not found** | — |
| 5 | Pre-Joining & Documentation | **Partial** | Registration captures identity/bank/passes; no pre-join checklist module |
| 6 | Employee Onboarding | **Partial** | Registration creates Active muster row; no multi-step onboarding |
| 7 | Employee Master & Profile | **Operational** | Registration + view/update master pages |
| 8 | Confirmation & Probation | **Not found** | — |
| 9 | Attendance & Shift Management | **Operational** (JOB-centric) | Punch + sheets; shift = JOB minutes / OT calc; no HR shift roster admin |
| 10 | Leave Management | **Partial** (stub) | Menu `manage_lvs` → `#`; FL/NH attendance tags only |
| 11 | Holiday & Calendar Management | **Partial** | NH/FL tags on JOB/attendance; no holiday master |
| 12 | Timesheets & Overtime | **Operational** (JOB attendance) | Punch + OT calc + monthly views |
| 13 | Payroll & Salary Processing | **Operational** | Payroll dashboards, F17/F29, bank/PF/ESIC |
| 14 | Compensation & Benefits | **Partial** | Wage/category/designation masters; no CTC template engine |
| 15 | Employee Loans & Advances | **Partial** | Payroll advance/deduction pages; `manage_loans` stub |
| 16 | Performance Management & Appraisal | **Not found** | — |
| 17 | Training & Development | **Operational** | CSM SOP/global training + e-LMS |
| 18 | Employee Transfers & Internal Movement | **Not found** | `TransferDAL` = material transfer, not HR posting |
| 19 | Promotions & Designations | **Partial** | Designation as payroll/master field; no promotion workflow |
| 20 | Grievances & Disciplinary | **Partial** | Helpdesk grievances operational; disciplinary **not found** |
| 21 | HR Letters & Document Management | **Not found** | Salary slip ≠ HR letter suite |
| 22 | Employee Separation & Resignation | **Partial** | Exit fields on muster update; no resignation workflow |
| 23 | Exit Clearance & No-Dues | **Not found** | — |
| 24 | Full & Final Settlement | **Not found** | — |
| 25 | Relieving & Experience Letters | **Not found** | `DO_Relief` date field only |
| 26 | Employee History & Alumni Records | **Partial** | Muster history/fields; no alumni module; exit history can be cleared on ordinary update (**Verified** Gate 0 evidence for CR-033) |

---

## 3. Module-wise process flows

### 3.1 Hire / employee registration (Operational)

| Element | Evidence |
| --- | --- |
| Trigger | Operator opens registration |
| Role | Menu-visible operator (`RolePermissionDB` → `tlb_EmployeePermissions` chrome — **not** page ACL) |
| Pages | `emp_registration.aspx`, `emp_bulkregistration.aspx` |
| Master | `webmaster.Master` |
| Inputs | Geo cascade, names, DOB/DOJ, WorkmanSL, LoginID/password, roles, OT/hours, Safety/Gate pass, bank, UAN/ESIC |
| Validation | ASPX RequiredFieldValidators; `txt_workman_TextChanged` duplicate `WorkmanSL` COUNT |
| Processing | `btn_submit_Click` → `Insert_EmplyeeMusterData` → `SP_InsertInto_EmployeeMusterTable` |
| Approvals | **None** (direct insert) |
| DB | `tbl_Employee_Mustertable`; catalogs `tlb_work_*`, `tlb_emp_roles`, `tlb_emp_roles_permission`, `tlb_payroll_*` |
| Notifications | **NOT VERIFIED** as a registration workflow email |
| Outcome | New muster row; `@WorkStatus=Active` (**Verified** registration code path) |
| Audit | Insert stamps `Registered_ByName` / `Registered_ByWRK` |
| Security notes | Hashed password + `LoginPassword_Plain` also sent (**Verified**); no `AuthorizationService.CanAccess` on this page |

```mermaid
flowchart TD
  A[Operator: emp_registration.aspx] --> B[Bind geo + role + payroll catalogs]
  B --> C[Enter identity WorkmanSL LoginID password passes bank roles]
  C --> D{WorkmanSL unique?}
  D -->|No| E[Reject submit]
  D -->|Yes| F[SP_InsertInto_EmployeeMusterTable]
  F --> G[tbl_Employee_Mustertable WorkStatus=Active]
  G --> H[Login possible via ApplySessionFromEmployeeRow]
```

**Sibling paths:** bulk registration; later maintain via `viewupdate_empmustertabledata*.aspx`, `view_emp_mastertbldata*.aspx`, `bulk_employeeupdate.aspx`, `searchemployee.aspx`.

**Doc:** `docs/modules/employee-registration.md`

---

### 3.2 Public recruitment intake (Partial)

| Element | Evidence |
| --- | --- |
| Pages | `career.aspx` (`GetActiveJobOpenings`), `apply.aspx` (`ApplyformSp`) |
| Role | Anonymous public site |
| ERP interview/offer/BGV | **Not found** |
| Link to muster | **NOT VERIFIED** as automatic hire conversion |

---

### 3.3 Employee master maintain / gate & safety (Operational fields)

| Element | Evidence |
| --- | --- |
| Pages | `viewupdate_empmustertabledata.aspx` (+ `_v2`), `view_emp_mastertbldata.aspx` (+ `_v2`), `searchemployee.aspx` |
| Gate/Safety | Columns on muster; `ReflectNewGPData` sets `GP_UpdateApproval='Pending'` |
| Standalone gate/safety module | **Not found** (`docs/modules/gate-pass.md`, `safety-pass.md`) |
| Authz | Session master keys; **no** `HR` permission code in `AuthorizationService` (`docs/modules/hr.md`) |
| SP | `SP_Update_EmployeeMusterTable` (update page); password reset `USP_Update_Employee_Password_Reset` |

**IN-Punch consume:** `job_inpunch_v2.aspx.cs` copies `GatePassNo` onto attendance via `SP_InsertInto_AttendanceTable`.

---

### 3.4 Attendance, timesheet tags, overtime (Operational — JOB-centric)

| Element | Evidence |
| --- | --- |
| Trigger | Supervisor JOB IN/OUT |
| Pages | `job_inpunch(_v2).aspx`, `job_outpunch(_v2).aspx`, `jobapprovalpage.aspx`, `job_360_view.aspx`, `attach_manpower.aspx` |
| Sheets | `view_empmonthlyatt.aspx`, `generate_*atdncsheet.aspx`, `vw_emp_attencal*.aspx` |
| Override | `analyze_attendance_anomalies.aspx`, `manage_job_exceptions.aspx` — `ATTENDANCE_OVERRIDE` |
| OT | `DB_Utility_OH4Y.CalculateOvertime` / `CalculateOvertimeRev` |
| Holiday/Leave tags | FL / NH list items on JOB/attendance UIs — **not** leave apply/approve |
| SPs | `SP_InsertInto_AttendanceTable`, `SP_Insert_EmployeeAttendance`, `SP_Update_AttendancePunchOUT` |

```mermaid
flowchart TD
  S[Session] --> J[JOBID attach / IN punch]
  J --> O[OUT punch + OT calc]
  O --> A{Incharge approval}
  A -->|Approve| P[Attendance finalized for payroll consumers]
  A -->|Reject/Return| R[Rework path on job/attendance]
  S --> M[Monthly sheets / calendars]
  S --> X{CanAccess ATTENDANCE_OVERRIDE?}
  X -->|Yes| Y[Anomalies / exceptions]
  X -->|No| Deny[Redirect / deny]
```

**Doc:** `docs/modules/attendance.md`, `docs/modules/jobid.md`

---

### 3.5 Payroll, advances, deductions (Operational / Partial loans)

| Element | Evidence |
| --- | --- |
| Hub | `payroll_controller.aspx`, `pyrl_managedashbrd.aspx`, `pyrl_gnrtdashbrd.aspx` |
| Deductions/advances | `pyrl_deductions.aspx`, `pyrl_upldadvc.aspx`, `pyrl_deductionlist.aspx`, `pyrl_approvedeductions.aspx` |
| Statutory | `generate_pfsheets.aspx`, `generate_esicsheets.aspx`, `generate_banksheets.aspx`, `generate_f29sheet.aspx`, F17 generators |
| Authz chrome | `EXPORT_PAYROLL`, `PAYROLL_OVERRIDE`, `LEGACY_PAYROLL_DASHBOARD` |
| Muster advance fields | `Advance`, `Rem_Advance`, `Cur_Advance` |
| SP | `sp_UpdateEmployeeDeductions` |
| Loan application workflow | **Not found** (`manage_loans` → `#`) |
| WO validity gate on payroll | **Not found** in repository consumers (**Verified** CR-034 investigation notes) |

**Doc:** `docs/modules/payroll.md`

---

### 3.6 Training (Operational — CSM + e-LMS)

| Stream | Pages / SPs | Notes |
| --- | --- | --- |
| CSM HSE | `csm_soptraining.aspx`, `csm_globaltraining.aspx`, approvals `vw_sopapproval.aspx` | `SP_InsertInto_tbl_soptraining`, `SP_InsertInto_tbl_trainingrecords` |
| e-LMS | `lms_admin.aspx`, `lms_assign.aspx`, `lms_mylearning.aspx`, `lms_learn.aspx`, `lms_certificate.aspx` | `LMS_ADMIN`; tables via `scripts/create_lms_module.sql` |

Classic L&D competency/appraisal linkage: **Not found**.

---

### 3.7 Grievances (Operational — Helpdesk)

| Element | Evidence |
| --- | --- |
| Pages | `add_nwhelpdsk.aspx`, `helpdesk_ticketdetails.aspx`, `GrievanceReq_View.aspx` |
| Table / SP | `tbl_helpdesktickets`, `usp_InsertHelpDeskTicket` (`HelpdeskCalls.cs`) |
| Disciplinary case module | **Not found** |

**Doc:** `docs/modules/helpdesk.md`

---

### 3.8 Separation / exit (Partial — fields only)

| Element | Evidence |
| --- | --- |
| Dedicated exit pages | **Not found** (`docs/modules/exit-process.md`) |
| Fields | `DOR`, `DOE`, `DO_Relief`, `ExitType`, `ExitInitiatedByWrk`, `WorkStatus` on master update UIs |
| Pages (update) | `viewupdate_empmustertabledata_v2.aspx(.cs)`, `view_emp_mastertbldata_v2.aspx(.cs)` |
| Pages (read-only DOR display) | `view_emp_mastertbldata.aspx.cs` — SELECT includes `DOR` (line 55); not an exit-field write path |
| Approvals | **None** as a multi-level exit workflow |
| Clearance / F&F / letters | **Not found** |
| Risk | Ordinary updates can clear exit history (**Verified** Gate 0 CR-033 evidence) |

```mermaid
flowchart TD
  HR[HR/operator opens master update] --> E[Enter DOR DOE DO_Relief ExitType WorkStatus]
  E --> U[UPDATE tbl_Employee_Mustertable]
  U --> L{Login / Switch User}
  L -->|WorkStatus Active required| OK[Session allowed]
  L -->|Not Active| Block[Access blocked for login paths]
  U -.-> Danger[Ordinary update may clear exit fields — AS-IS gap]
```

---

### 3.9 Geo / company / WO context (Operational supporting masters)

| Area | Evidence |
| --- | --- |
| Geo cascade | Country → State → Region → Company → Dept/Sites (`docs/modules/geo-masters.md`) |
| Principal employer master | **Not found** as separate from geo `WorkCompany` |
| Work Orders | Header/detail tables used by JOB/expense; detail validity fields exist per CR-034 notes — **not** proven payroll consumers |

---

## 4. Role and responsibility mapping (AS-IS, evidence-limited)

| Role signal in system | How it appears | Typical HRMS lifecycle use (AS-IS) |
| --- | --- | --- |
| Session `USERTYPE` / `User_RoleType` | Login Session from muster | Admin vs non-Admin gates on some overlays |
| `UserRoleDB` / `RolePermissionDB` | Muster + sidebar chrome | Menu visibility — **not** page AuthorizationService ACL |
| Overlay `tlb_employee_permissions` | `AuthorizationService.CanAccess` | Attendance override, payroll export, LMS admin, etc. |
| JOB In-charge | `JOB_InchargeWrk` on jobs | Punch approval |
| “HR” as permission code | **Does not exist** | No `HR` feature code (**Verified** `docs/modules/hr.md`) |
| Department Manager | Not a dedicated employee-master ACL | No formal DM employee-master R/W model in AS-IS authz |
| Finance / Management | Payroll operators via Session + overlay | Payroll sheets; not F&F workflow |

**Do not invent** Reporting Manager / Dept Head / Finance approval chains for processes that have no such code path.

---

## 5. Approval matrices (AS-IS)

| Process | Approval | Evidence |
| --- | --- | --- |
| Employee registration | None | Direct SP insert |
| Master update / exit fields | None (direct update) | Update pages |
| Gate pass renew | `GP_UpdateApproval='Pending'` stamp | Field workflow; supervisor consume at punch |
| JOB OUT / attendance | In-charge Approve/Reject | `jobapprovalpage.aspx.cs` transactional path |
| Attendance anomalies | Overlay `ATTENDANCE_OVERRIDE` | Module docs |
| Payroll export chrome | `EXPORT_PAYROLL` / override | Module docs |
| CSM SOP training | Safety Supv → Safety Officer | `tbl_soptraining` approval columns |
| Helpdesk grievance | Helpdesk ticket states | Helpdesk module |
| Leave / Offer / F&F / Promotion | **N/A — process not found** | — |

---

## 6. Existing business rules (selected, verified)

1. Duplicate `WorkmanSL` blocked at registration UI before insert.
2. Password stored hashed; plaintext copy also persisted on insert path.
3. Login / Switch User require Active work status (exit doc + auth architecture).
4. Session identity built only via `ApplySessionFromEmployeeRow` (architecture invariant).
5. Page authorization for sensitive tools must use `AuthorizationService` where migrated; many HR master pages are Session-presence only.
6. Attendance punches are JOB-scoped; monthly sheets are views/reports.
7. FL/NH are attendance **tags**, not leave balances.
8. No dedicated exit pipeline — exit is muster field mutation.
9. e-LMS certificates keyed by `WorkmanSL`.
10. Material `TransferDAL` is not employee transfer.

---

## 7. System dependencies (AS-IS)

```mermaid
flowchart LR
  Muster[tbl_Employee_Mustertable] --> Login[Login Session builder]
  Muster --> Job[JOBID / Attendance]
  Muster --> Pay[Payroll sheets]
  Muster --> Gate[Gate/Safety fields at IN-Punch]
  Muster --> LMS[e-LMS enrollments]
  Job --> Pay
  Roles[tlb_emp_roles / permission profiles] --> Muster
  Overlay[tlb_employee_permissions] --> Authz[AuthorizationService]
  Sidebar[tlb_EmployeePermissions] --> Menu[webmaster.Master chrome]
```

---

## 8. Source-code and documentation references (inspected)

### Module / architecture docs
- `docs/modules/hr.md`
- `docs/modules/employee-registration.md`
- `docs/modules/exit-process.md`
- `docs/modules/attendance.md`
- `docs/modules/payroll.md`
- `docs/modules/gate-pass.md`
- `docs/modules/safety-pass.md`
- `docs/modules/geo-masters.md`
- `docs/modules/jobid.md`
- `docs/modules/helpdesk.md`
- `docs/modules/e-lms.md`
- `docs/modules/csm-hse.md`
- `docs/modules/role-menus.md`
- `docs/architecture/authentication-flow.md` (referenced by freeze/planning)
- `docs/architecture/authorization-flow.md` (referenced by freeze/planning)

### Representative runtime files
- `WebApplication1/bussiness/production/emp_registration.aspx(.cs)`
- `emp_bulkregistration.aspx(.cs)`
- `viewupdate_empmustertabledata.aspx(.cs)`, `viewupdate_empmustertabledata_v2.aspx(.cs)`
- `view_emp_mastertbldata.aspx(.cs)`, `view_emp_mastertbldata_v2.aspx(.cs)`
- `job_inpunch(_v2).aspx(.cs)`, `job_outpunch(_v2).aspx(.cs)`, `jobapprovalpage.aspx(.cs)`, `job_360_view.aspx`
- `DB_Utility_OH4Y.cs` (OT)
- Payroll `pyrl_*.aspx`, `generate_*sheet.aspx`
- `csm_soptraining.aspx(.cs)`, `csm_globaltraining.aspx(.cs)`
- `lms_*.aspx`
- `add_nwhelpdsk.aspx(.cs)`, `GrievanceReq_View.aspx`
- `webmaster.Master(.cs)` (menu stubs `manage_lvs`, `manage_loans`)
- `WebApplication1/career.aspx`, `apply.aspx`
- `WebApplication1/Login.aspx(.cs)`

### Stored procedures referenced (bodies **not** in repo)
- `SP_InsertInto_EmployeeMusterTable`, `SP_Update_EmployeeMusterTable`
- `USP_Update_Employee_Password_Reset`
- `SP_InsertInto_AttendanceTable`, `SP_Insert_EmployeeAttendance`, `SP_Update_AttendancePunchOUT`
- `sp_UpdateEmployeeDeductions`
- `SP_InsertInto_tbl_soptraining`, `SP_InsertInto_tbl_trainingrecords`
- `usp_InsertHelpDeskTicket`
- `GetActiveJobOpenings`, `ApplyformSp`

---

## 9. Explicit AS-IS gaps (management summary)

The following classic Hire-to-Retire capabilities are **not operational modules** in this repository:

- ERP recruitment ATS (interview, selection, BGV orchestration)
- Offer letter generate/accept
- Probation / confirmation
- Leave apply/approve/balance
- Holiday calendar master
- Employee transfer / promotion workflows
- Disciplinary case management
- HR letter suite (appointment / relieving / experience)
- Exit clearance / no-dues
- Full & Final settlement
- Dedicated retirement stage machine
- Principal employer / mobilize–demobilize employment layer

Menu stubs and attendance tags must not be reported as complete processes.

---

**End of AS-IS document**  
**Companion:** [02_to_be_hire_to_retire.md](02_to_be_hire_to_retire.md) · [03_as_is_vs_to_be_comparison.md](03_as_is_vs_to_be_comparison.md) · [04_hire_to_retire_process_diagrams.md](04_hire_to_retire_process_diagrams.md) · [05_cr_traceability_matrix.md](05_cr_traceability_matrix.md)
