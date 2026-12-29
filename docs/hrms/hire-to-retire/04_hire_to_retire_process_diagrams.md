# Hire-to-Retire Process Diagrams (Mermaid)

**Ticket:** SR-2026Q4-029  
**Legend (visual classifications)**

| Style cue in node text | Meaning |
| --- | --- |
| plain label | Existing AS-IS process |
| `[NEW]` | New CR-driven process |
| `[MOD]` | Modified by frozen CR |
| `[HOLD]` | Frozen HOLD / not approved operational step |
| `[OPEN]` | Clarification required / disposition D |
| `[PARK]` | Optional / parked |
| `[REMOVED]` | Removed (none identified in this freeze) |

---

## 1. Overall Hire-to-Retire AS-IS lifecycle

```mermaid
flowchart LR
  Pub[Public career/apply] --> Reg[emp_registration Active muster]
  Reg --> Login[Session ApplySessionFromEmployeeRow]
  Login --> Master[Master view/update + Gate/Safety fields]
  Master --> Job[JOBID IN/OUT + approval]
  Job --> Att[Attendance sheets / OT]
  Att --> Pay[Payroll / advances / statutory]
  Master --> Train[CSM / e-LMS]
  Master --> HD[Helpdesk grievances]
  Master --> ExitFields[Manual DOR/DOE/DO_Relief/ExitType]
  ExitFields -.-> Gap1[No clearance]
  ExitFields -.-> Gap2[No FandF]
  ExitFields -.-> Gap3[No relieving letters]
  Reg -.-> Miss1[No offer/probation/leave modules]
```

---

## 2. Overall Hire-to-Retire TO-BE lifecycle

```mermaid
flowchart LR
  subgraph Emp [Employment layer]
    Pre[CR018 Pre-hire OPEN] --> Temp[CR008 Temp candidate]
    Temp --> Auth[CR014 Temp Session login]
    Auth --> Hire[CR009 Offer / CR012 Finalize / CR011 CTC]
    Hire --> Perm[CR002 Permanent code]
    Link[CR015 Identity Link] --> Mig[CR003 HR/Admin Migrate]
    Mig --> Pend[CR007 Pending Requisites]
    Pend --> Perm
    Perm --> Active[Active]
    Active --> Ord[CR033 Preserve exit history MOD]
    Active --> Resign[CR006 Resign/Exit]
    Active --> Retire[CR016 Retirement]
    Resign --> Fnf[CR013 FandF HOLD]
    Retire --> Fnf
  end
  subgraph Dep [Deployment layer]
    Active --> Prin[CR019 Principal]
    Prin --> Hist[CR022 History]
    Hist --> Mob[CR021 Mobilize]
    Mob --> OnSite[On site]
    OnSite --> Demob[Demobilize]
  end
  subgraph Tracks [Tracks]
    A[Track A Core]
    B[Track B Migrate]
    C[CR027 Track C Shutdown]
  end
```

---

## 3. Recruitment and onboarding

### 3.1 AS-IS

```mermaid
flowchart TD
  subgraph Public [Public site]
    C[career.aspx GetActiveJobOpenings] --> A[apply.aspx ApplyformSp]
  end
  subgraph ERP [ERP registration]
    Op[Operator] --> R[emp_registration.aspx]
    R --> V{WorkmanSL unique?}
    V -->|No| X[Reject]
    V -->|Yes| SP[SP_InsertInto_EmployeeMusterTable]
    SP --> M[tbl_Employee_Mustertable WorkStatus=Active]
  end
  A -.->|NOT VERIFIED auto-convert| R
  M --> L[Login Session]
```

### 3.2 TO-BE (materially changed)

```mermaid
flowchart TD
  subgraph PreHire [NEW CR-018 OPEN]
    Req[Requisition] --> Int[Interview]
    Int --> BGV[BGV]
  end
  BGV --> Temp[NEW CR-008 Temporary candidate code]
  Temp --> Login[NEW CR-014 ApplySessionFromEmployeeRow]
  Login --> Prof[Profile]
  Prof --> Addr[CR-005 Address OPEN]
  Prof -.-> Aadhaar[HOLD CR-004 Not approved]
  Prof --> CTC[NEW CR-011 CTC OPEN]
  CTC --> Offer[NEW CR-009 Offer generate/accept]
  Prof --> Fin[NEW CR-012 Finalize Dept+WO]
  Offer --> Gate{Permanent code approved?}
  Fin --> Gate
  Gate -->|no| Prof
  Gate -->|yes| Perm[NEW CR-002 Permanent org code]
  Perm --> Active[Employment Active]
  Prof -.-> Assets[PARK CR-010 Assets]
  Note1[Order Offer vs Finalize configurable — not frozen]
```

---

## 4. Employee lifecycle and administration

### 4.1 AS-IS

```mermaid
flowchart TD
  subgraph Roles [Access signals]
    Side[Sidebar RolePermissionDB chrome]
    Sess[Session five keys]
    Over[AuthorizationService overlay codes]
  end
  Sess --> View[view_emp_mastertbldata*]
  Sess --> Upd[viewupdate_empmustertabledata*]
  Side --> Menu[webmaster.Master menus]
  Over --> Tools[Payroll export / Attendance override / LMS admin]
  Upd --> Muster[UPDATE tbl_Employee_Mustertable]
  Muster --> Risk[Exit fields may be cleared on ordinary update]
  Note[No HR permission code in AuthorizationService]
```

### 4.2 TO-BE (CR-030 / CR-033)

```mermaid
flowchart TD
  subgraph Authz [MOD CR-030 Approved definition — impl gated]
    HR[Authorized HR GLOBAL_ALL]
    DM[Department Manager employee-master R/W NONE]
    Sens[Sensitive fields separately authorized HR]
    HRA[HR Administrator approves grants + exceptional non-HR cross-region]
    ERPAdmin[ERP Access Administrator executes approved grants]
  end
  Sess[Session presence alone insufficient] --> Enforce[Server-side operation-boundary enforcement]
  Enforce --> MasterWrite[Employee master write]
  HR --> MasterWrite
  DM -->|denied| MasterWrite
  subgraph ExitPreserve [MOD CR-033]
    Ord[Ordinary update] --> Keep{Preserve DOR DOE DO_Relief ExitType ExitInitiatedByWrk}
    Keep -->|yes| OK[History retained]
    PermExit[Explicit Permanent exit] --> Persist[Persist intended exit details]
  end
  Open[OPEN D1-D5 eligibility catalogue SoD — Clarification required]
```

---

## 5. Attendance, leave and payroll

### 5.1 AS-IS

```mermaid
flowchart TD
  subgraph Att [Attendance / timesheet — Operational]
    IN[job_inpunch*] --> OUT[job_outpunch*]
    OUT --> OT[DB_Utility_OH4Y CalculateOvertime]
    OUT --> Appr{Incharge Approve/Reject}
    Appr -->|Approve| AttRow[Attendance finalized]
    Appr -->|Reject| Rework[Rework]
    Sheets[Monthly sheets / calendars]
    Tags[FL / NH tags — not leave module]
    StubL[manage_lvs href hash — stub]
  end
  subgraph Pay [Payroll — Operational]
    Hub[payroll dashboards] --> Gen[PF ESIC Bank F17 F29]
    Ded[pyrl_deductions / advances]
    Auth{CanAccess EXPORT_PAYROLL?}
  end
  AttRow --> Hub
  GP[GatePassNo on muster] --> IN
```

### 5.2 TO-BE deltas only

```mermaid
flowchart TD
  ASIS[AS-IS JOB attendance + payroll unchanged core] --> GatePass
  GatePass[Employee-level Gate/Safety AS-IS] --> DepPass[NEW CR-024 Deployment gate/safety OPEN]
  ASIS --> Fnf
  Fnf[NEW CR-013 FandF HOLD] --> Valid[CR-034 Investigation only]
  Valid --> Enforce[HOLD CR-017 Payroll enforce — not approved]
  Leave[Leave / holiday modules] --> Unchanged[UNCHANGED — not in freeze]
```

---

## 6. Performance and employee development

### 6.1 AS-IS

```mermaid
flowchart TD
  subgraph Train [Training — Operational]
    CSM[csm_soptraining / csm_globaltraining] --> SOPAppr[Safety Supv then Safety Officer]
    LMS[lms_admin / assign / mylearning / learn / certificate]
  end
  subgraph Missing [Not found]
    App[Appraisal / KPI]
    Prob[Probation / confirmation]
    Promo[Promotion workflow]
  end
```

### 6.2 TO-BE

```mermaid
flowchart TD
  Train[CSM + e-LMS] --> Unchanged[UNCHANGED — outside R2R CR catalogue]
  App[Appraisal] --> Gap[UNCHANGED gap — no frozen CR]
  Prob[Probation] --> Gap
  Promo[Promotion] --> Gap
  Comp[NEW CR-011 CTC templates OPEN] --> HireOnly[Affects hire compensation — not appraisal]
```

---

## 7. Employee movement and organizational changes

### 7.1 AS-IS

```mermaid
flowchart TD
  Geo[Geo Country-State-Region-Company-Dept-Site] --> Muster[Employee geo fields]
  WO[Work Orders] --> JOB[JOBID manpower]
  Mat[TransferDAL material transfer] -.-> NotHR[Not employee posting]
  Migrate[Company migration workflow] --> None[Not found]
  Principal[Principal employer master] --> None2[Not found]
```

### 7.2 TO-BE

```mermaid
flowchart TD
  subgraph MigrateTrack [Track B]
    Link[NEW CR-015 Identity link] --> Mig[NEW CR-003 HR/Admin migrate]
    Mig --> Pend[NEW CR-007 Pending requisites OPEN]
    Pend --> Ok{Migration criteria approved?}
    Ok -->|yes| Perm[CR-002 Permanent code]
    Ok -->|no| Pend
  end
  subgraph Deploy [Deployment]
    Prin[NEW CR-019 Principal master] --> Hist[NEW CR-022 Multi-deployment history]
    Hist --> Avail{WO available?}
    Avail -->|yes| Comp[CR-020 / CR-024 OPEN]
    Comp --> BL{CR-025 Deploy allowed? OPEN}
    BL -->|yes| Mob[NEW CR-021 Mobilize]
    BL -->|no| Block[Do not deploy]
    Mob --> OnSite[On site]
    OnSite --> Leave{Leave}
    Leave -->|ordinary| Demob[Demobilize then redeploy]
    Leave -->|replacement| Repl[CR-026 OPEN]
  end
  subgraph Tag [CR-028 HOLD tagging only]
    L3[Principal to Company to Dept to WO]
    Exp[Expense rollup EXCLUDED]
  end
  subgraph Shutdown [Track C]
    SD[NEW CR-027 Shutdown temp code] --> EndWin[Window end demob or convert to finalize]
  end
```

---

## 8. Separation, clearance and full & final settlement

### 8.1 AS-IS

```mermaid
flowchart TD
  Op[Operator opens master update v2] --> Fields[Set DOR DOE DO_Relief ExitType WorkStatus]
  Fields --> Upd[UPDATE muster]
  Upd --> LoginGate{WorkStatus Active?}
  LoginGate -->|No| BlockLogin[Login / Switch User blocked]
  Upd --> ClearRisk[Ordinary update may clear exit history]
  Clearance[Exit clearance] --> NF1[Not found]
  FNF[Full and Final] --> NF2[Not found]
  Letters[Relieving / experience letters] --> NF3[Not found]
```

### 8.2 TO-BE

```mermaid
flowchart TD
  Active[Employment Active] --> Ord[MOD CR-033 Ordinary update preserves exit history]
  Active --> Resign[MOD CR-006 Date of Resignation and Date of Exit]
  Active --> Retire[NEW CR-016 Retirement stage boundary]
  Resign --> Explicit[Explicit Permanent exit persists details]
  Retire --> Explicit
  Explicit --> Fnf[HOLD CR-013 FandF bound to WO validity]
  Fnf --> Inv[CR-034 WO validity investigation]
  Inv --> PayHold[HOLD CR-017 Payroll/FNF enforce — not approved]
  Clearance[Exit clearance / no-dues] --> Gap[UNCHANGED — not covered by freeze]
  Letters[Relieving / experience letters] --> Gap2[UNCHANGED — not covered]
```

---

## 9. Cross-cutting Gate 0 / programme gate diagram

```mermaid
flowchart TD
  G0[Gate 0 OPEN] --> D030[CR-030 G P0 definition approved — impl gated]
  G0 --> D033[CR-033 G P1 prep only]
  G0 --> D035[CR-035 G P1 verification planning]
  G0 --> H031[CR-031 HOLD]
  G0 --> H032[CR-032 HOLD]
  G0 --> I034[CR-034 Investigation only]
  G0 --> ExitList{Gate 0 exit list met?}
  ExitList -->|no| NOGO[Gate 1 / CR-001 architecture freeze NO GO]
  ExitList -->|yes| G1[Gate 1 may open — still needs separate impl auth]
```

---

## 10. Diagram consistency notes

- No `[REMOVED]` nodes: freeze does not delete AS-IS operational modules; new-company path **supersedes registration-only** without removing legacy behavior.
- Leave, appraisal, probation, promotions, clearance, relieving letters appear as **UNCHANGED gaps**.
- F&F and payroll WO-validity appear as **HOLD**, not approved TO-BE enforcement.
- Mermaid uses `flowchart TD` / `flowchart LR` and `subgraph` per mandatory deliverable rules.

---

**Companion:** [01_as_is_hire_to_retire.md](01_as_is_hire_to_retire.md) · [02_to_be_hire_to_retire.md](02_to_be_hire_to_retire.md) · [03_as_is_vs_to_be_comparison.md](03_as_is_vs_to_be_comparison.md) · [05_cr_traceability_matrix.md](05_cr_traceability_matrix.md)
