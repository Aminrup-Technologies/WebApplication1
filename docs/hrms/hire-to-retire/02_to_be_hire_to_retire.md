# TO-BE — HRMS Hire-to-Retire Process Architecture

**Ticket:** SR-2026Q4-029  
**Document type:** Proposed-state process documentation from **verified frozen CRs only**  
**Freeze authority:** [ATS-CR-FREEZE-2026Q4-001](../../operations/cr-2026q4-definition-freeze-2026-12-13.md) — freeze date **2026-12-13**  
**Supporting Gate 0 record:** [gate-0-cr-adjudication-2026-q4.md](../../operations/gate-0-cr-adjudication-2026-q4.md) — **2026-12-13**  
**Planning catalogue:** [cr-2026q4-r2r-hrms-planning-pack.md](../../operations/cr-2026q4-r2r-hrms-planning-pack.md) — established **2026-12-12**, reconciled into freeze **2026-12-13**  
**Implementation authorization:** **NOT GRANTED** by the freeze  
**Scope rule:** New company (R2R on) only; legacy company undisturbed

---

## 0. Freeze verification method

A CR is treated as **verified frozen** only when it appears in the controlled baseline freeze register (ATS-CR-FREEZE-2026Q4-001 §4) and/or Gate 0 adjudication with explicit freeze/approval evidence dated **12–13 Dec 2026**.

| Source date | What it establishes |
| --- | --- |
| 2026-12-12 | R2R planning pack CR-001…028 catalogue committed (SR-2026Q4-025) — Proposed status in pack |
| 2026-12-13 | Gate 0 adjudication for CR-030…035 |
| 2026-12-13 | Controlled CR Definition Baseline Freeze (user-approved) covering catalogue 001–028 + Gate 0 items |

**Excluded from TO-BE baseline**

| ID | Reason |
| --- | --- |
| CR-2026Q4-029 | Explicitly excluded — not a formal CR (expense rollup unregistered) |
| Older JOBID docs named `CR-001` / `CR-009` / `CR-010` under `docs/CR-*` | Different programme; freeze warns not to treat Supervisor Wizard CR-001 as R2R SoR |
| Unregistered expense-rollup target (pack F4) | No formal CR |

**Disposition legend (from freeze)**

| Code | Meaning for TO-BE drawing |
| --- | --- |
| **G** | Approved definition — may draw TO-BE step with that definition; still implementation-blocked |
| **B** | Boundary freeze — draw boundary requirement; detail marked OPEN |
| **D** | Decision required — **CLARIFICATION REQUIRED** on TO-BE step |
| **H** | Hold / non-approval boundary — **not** drawn as approved operational TO-BE |
| **P** | Optional / parked — shown as optional, not in active sequence |

---

## 1. Proposed lifecycle overview (TO-BE)

TO-BE introduces **two layers** and **three tracks** for the **new company** only.

### 1.1 Layers

1. **Employment lifecycle** — identity, hire, finalize/migrate, active, resign/retire/exit, F&F dependency  
2. **Deployment lifecycle** — principal → company → dept → WO; mobilize / on-site / demobilize / replacement (rules OPEN)

### 1.2 Tracks (planning pack F5 / freeze invariants)

| Track | Entry | Identity | Exit |
| --- | --- | --- | --- |
| **A Core** | Requisition/interview/BGV → temporary candidate | Temp code → permanent after finalize + approval | Resign / retire / F&F path |
| **B Migrate** | HR/Admin click migrate | Identity link + pending requisites → permanent after criteria | Same as A |
| **C Shutdown** | Shutdown/on-demand WO | Shutdown temp code (≠ permanent sequence) | Window end demob **or** convert into A finalize |

### 1.3 Programme invariants (must not be violated by any TO-BE design)

From freeze §5 / planning pack hard rules:

1. Employment ≠ Deployment  
2. Principal master ≠ geo `WorkCompany`  
3. Geo remains Country → State → Region → contractor Company → Dept → Location/Worksite  
4. Deployment path Principal → Company → Department → Work Order  
5. Permanent code only after approved finalization or migration  
6. Temp candidate + shutdown codes off permanent sequence  
7. Reuse `ApplySessionFromEmployeeRow` only — no second login / Forms Auth  
8. Preserve JOBID — no silent rewrite  
9. Legacy company undisturbed  
10. Shared modules integrate incrementally  
11. WO validity enforcement blocked until CR-034 + separate business rule  
12. Expense rollup not part of CR-028 / not a formal CR  

---

## 2. TO-BE module-wise process flows (CR-driven)

Unaffected AS-IS processes (leave stubs, appraisal absence, helpdesk grievances, CSM/e-LMS training, JOB attendance core, payroll generation chrome) remain as AS-IS unless a frozen CR explicitly changes them.

### 2.1 Pre-hire → temporary candidate → finalize (Track A)

| Step | AS-IS counterpart | Frozen CR | TO-BE change | Disposition | Notes |
| --- | --- | --- | --- | --- | --- |
| Requisition / interview / BGV into temp profile | Public apply only | **CR-018** | NEW intake into temporary profile | **D** | Intake states OPEN → **CLARIFICATION REQUIRED** |
| Temporary candidate + temp login code | Direct Active muster insert | **CR-008** | Separate temp identity | **B** | Lifecycle/login contract OPEN |
| Temp login via Session builder | Permanent muster login | **CR-014** | Extend existing Session builder | **B** | No second pipeline |
| Aadhaar mandatory | Optional/unspecified | **CR-004** | — | **H** | **Not an approved control** — excluded from approved TO-BE |
| Complete address | Partial registration fields | **CR-005** | Capture complete address | **D** | Field catalogue OPEN |
| CTC templates | Wage masters only | **CR-011** | Template engine by org/region/skill | **D** | Calculation rules OPEN |
| Offer generate + accept | Not found | **CR-009** | NEW offer process | **B** | Order vs CR-012 **configurable / not frozen** |
| Finalize via Dept + WO | Not found | **CR-012** | NEW finalize gate | **B** | Exact criteria OPEN |
| Permanent org-wide code | `WorkmanSL` as practical key | **CR-002** | Single permanent sequence | **B** | Issuance after 012 or migrate criteria |
| Optional assets | Not found | **CR-010** | Optional onboarding | **P** | Parked / not mandatory |

```mermaid
flowchart TD
  subgraph PreHire [CR-018 — Clarification required]
    R[Requisition Interview BGV]
  end
  R --> T[CR-008 Temporary candidate code]
  T --> L[CR-014 Temp login via ApplySessionFromEmployeeRow]
  L --> P[Profile]
  P --> Addr[CR-005 Address — Clarification required]
  P -.-> Aadhaar[CR-004 Aadhaar — HOLD not approved]
  P --> CTC[CR-011 CTC templates — Clarification required]
  CTC --> Offer[CR-009 Offer generate/accept]
  P --> Fin[CR-012 Finalize Dept + WO]
  Offer --> Ready{Permanent code approved?}
  Fin --> Ready
  Ready -->|no| P
  Ready -->|yes| Perm[CR-002 Permanent org code]
  Perm --> Active[Employment Active]
  P -.-> Assets[CR-010 Optional assets — Parked]
```

### 2.2 Migration track (Track B)

| Step | CR | Disposition | TO-BE |
| --- | --- | --- | --- |
| Identity link old↔new | **CR-015** | B | Preserve continuity before migrate execution |
| Manual HR/Admin company migration | **CR-003** | B | Click-to-migrate; mapping/audit rules OPEN |
| Pending requisites | **CR-007** | D | Catalogue OPEN → **CLARIFICATION REQUIRED** |
| Permanent code issuance | **CR-002** | B | Only after approved migration criteria |

### 2.3 Active employment administration

| Step | CR | Disposition | TO-BE vs AS-IS |
| --- | --- | --- | --- |
| Programme SoR / stage machine | **CR-001** | D | Architecture freeze **NO GO**; stages OPEN |
| Employee write authorization / record-level access | **CR-030** | **G** | NEW/MODIFIED authz model: GLOBAL_ALL for authorized HR; Dept Manager employee-master R/W **NONE**; sensitive fields separately authorized; HR Administrator approves grants / exceptional non-HR cross-region |
| Preserve exit history on ordinary updates | **CR-033** | **G** | MODIFIED: ordinary updates must not clear `DOR`/`DOE`/`DO_Relief`/`ExitType`/`ExitInitiatedByWrk` |
| Registration DB plaintext contract | **CR-031** | H | HOLD — investigation; not TO-BE process step |
| LoginID uniqueness protection | **CR-032** | H | HOLD — not TO-BE process step |
| Machine-key verification | **CR-035** | **G** | Verification planning only — not an HR process step |

**CR-030 business policy (approved definition — implementation gated):**  
Source: `docs/operations/cr-030-business-policy-adjudication-2026-q4.md` (+ 2026-12-13 amendment).  
Outstanding operational eligibility items D1–D5 parked for revalidation (`cr-030-business-decision-closure-register-2026-q4.md`) → several provisioning details remain **CLARIFICATION REQUIRED** for architecture, without reopening A1–A8 policy.

### 2.4 Principal deployment layer (new)

| Step | CR | Disposition | TO-BE |
| --- | --- | --- | --- |
| Principal employer/client master | **CR-019** | B | Separate master — not geo WorkCompany |
| Multi-deployment history | **CR-022** | B | One org code, many deployments; precedes mobilize |
| Compliance packs / pending gates | **CR-020** | D | Rules OPEN |
| Gate/safety per deployment | **CR-024** | D | As-is is employee-level only; deployment rules OPEN |
| Blacklist / do-not-deploy | **CR-025** | D | Per principal vs global OPEN |
| Mobilize / demobilize | **CR-021** | B | Depends on 022 + compliance/restriction defs |
| Client rate card / billing | **CR-023** | P | Optional commercial stream |
| Replacement on active WO | **CR-026** | D | Distinct from demob; rules OPEN; no schema |
| Tagging L1/L2/L3 | **CR-028** | H | Tagging only; assignment semantics OPEN; expense rollup excluded |

```mermaid
flowchart TD
  Active[Employment Active] --> Prin[CR-019 Principal master]
  Prin --> Hist[CR-022 Deployment history]
  Hist --> Avail{WO available?}
  Avail -->|no| Bench[Wait / Bench]
  Avail -->|yes| Valid[CR-034 WO validity — Investigation only]
  Valid --> Comp[CR-020 / CR-024 — Clarification required]
  Comp --> Allow{CR-025 Deploy allowed?}
  Allow -->|no| Block[Do not deploy]
  Allow -->|yes| Mob[CR-021 Mobilize]
  Mob --> OnSite[On site]
  OnSite --> Leave{Leave site}
  Leave -->|ordinary demob| Demob[Demobilize → redeploy same employment]
  Leave -->|replacement| Repl[CR-026 — Clarification required]
```

### 2.5 Exit, retirement, F&F

| Step | CR | Disposition | TO-BE |
| --- | --- | --- | --- |
| Date of Resignation + Date of Exit | **CR-006** | B | Explicit resign/exit date semantics; align with CR-033 |
| Retirement stage | **CR-016** | B | Distinct from resignation; transition criteria OPEN |
| F&F bound to tagged WO validity | **CR-013** | H | **Not approved** until CR-034 establishes contract |
| Payroll/FNF enforce WO validity | **CR-017** | H | **Not approved** until CR-034 + separate rule |
| WO validity investigation | **CR-034** | H | Investigation only — evidence gathering |

```mermaid
flowchart TD
  Active[Employment Active] --> Keep[CR-033 Ordinary update preserves exit history]
  Active --> Resign[CR-006 Resignation / Exit dates]
  Active --> Retire[CR-016 Retirement — boundary]
  Resign --> Explicit[Explicit Permanent exit persists details]
  Retire --> Explicit
  Explicit --> Fnf[CR-013 F&F — HOLD blocked on CR-034]
  Fnf --> Pay[CR-017 Payroll enforce — HOLD]
```

### 2.6 Shutdown track (Track C)

| Step | CR | Disposition | TO-BE |
| --- | --- | --- | --- |
| Shutdown / on-demand temporary employment | **CR-027** | B | Separate shutdown code; convert joins A finalize only if approved |

---

## 3. Changed approval matrices (TO-BE — only where frozen)

| Area | AS-IS | TO-BE (frozen) | CR | Open items |
| --- | --- | --- | --- | --- |
| Employee master write | Session presence; no HR code | Authorized HR GLOBAL_ALL; DM R/W NONE; server-side enforcement | **030 G** | Who qualifies as HR (D1); sensitive field catalogue (D4); provisioning SoD (D5) |
| Sensitive payroll fields | Not separately modeled as HR-only authz | Restricted to specifically authorized HR | **030 G** | Exact field catalogue OPEN |
| Exceptional non-HR cross-region | Not defined | HR Administrator approves; does **not** grant sensitive-field rights | **030 G** + amendment | — |
| Access grant execution | Not separated | ERP Access Administrator executes approved grants | **030** closure register C-D5 | Workflow/audit evidence OPEN |
| Offer acceptance | N/A | Offer generate + accept exists as requirement | **009 B** | Approvers/templates OPEN |
| Finalize permanent | N/A | Dept + WO conditions required | **012 B** | Exact approval criteria OPEN |
| Migration | N/A | HR/Admin migrate with criteria | **003 B** | Mapping/audit OPEN |
| Mobilize | N/A | Compliance + blacklist gates before mobilize | **021 B** + 020/024/025 D | Compliance/blacklist rules OPEN |
| F&F / payroll WO validity | N/A | **Not approved** | **013/017 H** | CR-034 |

---

## 4. New and modified business rules (frozen)

| Rule | Source | Status |
| --- | --- | --- |
| Permanent code ≠ temp ≠ shutdown sequences | Freeze invariants / CR-002/008/027 | Boundary frozen |
| No Forms Auth / no second login | CR-014 + invariant | Boundary frozen |
| Principal not in geo WorkCompany | CR-019 + invariant | Boundary frozen |
| Ordinary updates preserve exit history | CR-033 G | Approved definition |
| Explicit Permanent exit still persists exit details | CR-033 G | Approved definition |
| HR access GLOBAL_ALL; DM employee-master NONE | CR-030 G | Approved definition |
| Session alone ≠ employee-master authorization | CR-030 G | Approved definition |
| Aadhaar mandatory | CR-004 H | **Not approved** |
| WO detail dates as payroll/F&F gate | CR-013/017 H | **Not approved** |
| Expense rollup under CR-028 | Freeze / pack | **Excluded** |
| Offer before vs after finalize | CR-009 vs CR-012 | Configurable — **not frozen** |

---

## 5. New and modified system dependencies (TO-BE target)

```mermaid
flowchart LR
  TempID[Temp candidate identity] --> Session[ApplySessionFromEmployeeRow]
  PermID[Permanent org code] --> Session
  Link[CR-015 identity link] --> Migrate[CR-003 migration]
  Principal[CR-019 Principal master] --> Deploy[CR-021 mobilize]
  Deploy --> WO[Work Order]
  WO -.-> Valid[CR-034 validity contract OPEN]
  Authz[CR-030 AuthorizationService extension] --> Master[Employee master write]
  ExitFields[Exit fields] --> Preserve[CR-033 preserve on ordinary update]
```

Shared AS-IS modules (JOBID, attendance, payroll, gate/safety fields, Session) remain; integrate — do not big-bang rewrite.

---

## 6. Lifecycle areas newly proposed / modified / untouched by frozen CRs

| Lifecycle area | TO-BE effect from verified freeze |
| --- | --- |
| Workforce Planning & Requisition | **NEW** via CR-018 (detail OPEN) |
| Recruitment & Candidate Mgmt | **NEW/MODIFIED** CR-008/018/014 |
| Interview & Selection | **NEW** via CR-018 (OPEN) |
| Offer Management | **NEW** CR-009 (order vs 012 OPEN) |
| Pre-Joining & Documentation | **MODIFIED** CR-005; CR-004 HOLD; CR-010 optional |
| Onboarding | **NEW** finalize/assets path CR-012/010 |
| Employee Master & Profile | **MODIFIED** CR-030 (+ HOLDs 031/032) |
| Confirmation & Probation | **Not covered** by frozen CRs |
| Attendance & Shift | **MODIFIED** only if CR-024 deployment passes defined (OPEN) |
| Leave / Holiday | **Not covered** |
| Timesheets & OT | **UNCHANGED** (no frozen CR) |
| Payroll | **HOLD** on WO-validity enforcement (013/017/034); otherwise unchanged |
| Compensation & Benefits | **NEW** CTC templates CR-011 (OPEN) |
| Loans & Advances | **UNCHANGED** |
| Performance / Appraisal | **Not covered** |
| Training | **UNCHANGED** (outside R2R CR catalogue) |
| Transfers | **NEW** company migration CR-003 (not classic posting) |
| Promotions | **Not covered** |
| Grievances | **UNCHANGED**; Disciplinary **not covered** |
| HR Letters | **NEW** offer only (CR-009); relieving/experience **not covered** |
| Separation | **MODIFIED** CR-006 + CR-033 |
| Exit Clearance | **Not covered** as dedicated clearance module |
| F&F | **HOLD** CR-013/017 |
| Relieving letters | **Not covered** (dates via CR-006 boundary only) |
| History / Alumni | **MODIFIED** CR-015/016/033 |

---

## 7. Conflicts and unresolved items (do not silently resolve)

1. **CR-028 title conflict:** Freeze/pack = tagging only; Q4 ticket register title still says tagging **plus** expense rollup. Freeze does not rewrite the register. Expense rollup remains unregistered.  
2. **CR-009 vs CR-012 order:** Configurable — not frozen.  
3. **CR-001 priority:** Planning pack shows `—`; historical P0 characterization **UNRESOLVED** (freeze §9). Architecture freeze **NO GO**.  
4. **CR-004:** In catalogue but **H — not an approved control**.  
5. **CR-013/017 vs CR-034:** Enforcement proposed in catalogue but HOLD until investigation + separate rule.  
6. **CR-026:** Replacement ≠ ordinary demob; rules OPEN; no schema.  
7. **CR-030 D1–D5:** Policy A1–A8 final; operational eligibility/catalogues still pending revalidation.  
8. **Gate 0 OPEN / Gate 1 NO GO:** TO-BE is requirements baseline, not implementation baseline.

---

## 8. CR references for every proposed change

See [05_cr_traceability_matrix.md](05_cr_traceability_matrix.md) for full mapping. Primary sources:

- `docs/operations/cr-2026q4-definition-freeze-2026-12-13.md`
- `docs/operations/gate-0-cr-adjudication-2026-q4.md`
- `docs/operations/cr-2026q4-r2r-hrms-planning-pack.md`
- `docs/operations/cr-030-business-policy-adjudication-2026-q4.md`
- `docs/operations/cr-030-business-decision-closure-register-2026-q4.md`

---

**End of TO-BE document**  
**Companion:** [01_as_is_hire_to_retire.md](01_as_is_hire_to_retire.md) · [03_as_is_vs_to_be_comparison.md](03_as_is_vs_to_be_comparison.md) · [04_hire_to_retire_process_diagrams.md](04_hire_to_retire_process_diagrams.md) · [05_cr_traceability_matrix.md](05_cr_traceability_matrix.md)
