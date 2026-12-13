# CR-2026Q4 — R2R / HRMS planning pack (under iTop R-000146)

**Ticket (docs):** SR-2026Q4-025 for the original pack. This Gate 0 reconciliation does not add a ticket row.  
**Parent iTop:** [R-000146](https://support.aminruptechnologies.co.in/pages/UI.php?operation=details&class=UserRequest&id=146) Employee MDM  
**Status:** Proposed / planning. [Gate 0 adjudication](gate-0-cr-adjudication-2026-q4.md) records approved definitions for CR-030, CR-033, and CR-035. Implementation is not approved. CR-031 and CR-032 are HOLD. CR-034 is investigation only. Gate 1 / CR-001 architecture freeze is **NO GO**. No schema or runtime code from this pack. Controlled requirements baseline freeze: [cr-2026q4-definition-freeze-2026-12-13.md](cr-2026q4-definition-freeze-2026-12-13.md) (ATS-CR-FREEZE-2026Q4-001) — freeze approval is **not** implementation authorization.  
**Audience:** Cursor agents and engineers continuing hire-to-retire work  
**Related as-is:** [hr.md](../modules/hr.md), [employee-registration.md](../modules/employee-registration.md), [exit-process.md](../modules/exit-process.md), [geo-masters.md](../modules/geo-masters.md), [geo-catalog.md](../database/geo-catalog.md), [authentication-flow.md](../architecture/authentication-flow.md)

---

## Agent quick facts

| Fact | Value |
| --- | --- |
| Scope | New company only (R2R on); legacy company undisturbed |
| Parent | iTop R-000146. No child ticket is created from this pack. A later confirmed child would use `parent_request_id=146`, service **4** / sub **54**. |
| Layers | **Employment** (contractor) + **Deployment** (principal / WO) |
| Tracks | A core · B migrate · C shutdown temp |
| Tags | L1 Org/HO · L2 Principal · L3 Principal→Company→Dept→WO |
| Hard stops | No second login pipeline; no principal in geo `WorkCompany`; no frozen JOBID rewrite without own CR; no production machine-key rotation from CR-035 |
| CR range | Formal IDs CR-2026Q4-001 … 028 and CR-2026Q4-030 … 035. CR-029 is not a formal CR. Register rows exist for 001…028 only. |
| Gate 0 | Authoritative status: [adjudication record](gate-0-cr-adjudication-2026-q4.md). Ticket creation deferred. |
| Definition freeze | [ATS-CR-FREEZE-2026Q4-001](cr-2026q4-definition-freeze-2026-12-13.md) — controlled baseline frozen; implementation not authorized |
| Gate 1 | CR-001 architecture freeze **NO GO** until Gate 0 exit criteria are met |

---

## 1. Catalog — all CRs

| ID | Title |
| --- | --- |
| CR-2026Q4-001 | Employee R2R lifecycle program SoR (new company only) |
| CR-2026Q4-002 | Org-wide unique employee code (single sequence) |
| CR-2026Q4-003 | Manual HR/Admin employee company migration |
| CR-2026Q4-004 | Aadhaar mandatory at joining |
| CR-2026Q4-005 | Capture complete employee address |
| CR-2026Q4-006 | Date of Resignation and Date of Exit |
| CR-2026Q4-007 | New-company pending requisites after migration |
| CR-2026Q4-008 | Temporary candidate registration + temp login code |
| CR-2026Q4-009 | Offer letter generate + accept |
| CR-2026Q4-010 | Asset allocation on hire (optional) |
| CR-2026Q4-011 | CTC templates by org / region / skill |
| CR-2026Q4-012 | Finalize temp→permanent via Dept + Work Order |
| CR-2026Q4-013 | F&F settlement bound to tagged Work Order validity |
| CR-2026Q4-014 | Temp-code login via existing Session builder |
| CR-2026Q4-015 | Old↔new employee identity link and history |
| CR-2026Q4-016 | Retirement stage (new company) |
| CR-2026Q4-017 | Payroll/FNF enforce Work Order validity |
| CR-2026Q4-018 | Requisition / interview / BGV into temp profile |
| CR-2026Q4-019 | Principal employer / client master (Tata, Adani, …) |
| CR-2026Q4-020 | Principal-specific compliance packs + pending gates |
| CR-2026Q4-021 | Mobilize / demobilize to principal site + WO |
| CR-2026Q4-022 | Multi-deployment history under one org code |
| CR-2026Q4-023 | Client rate card / billing templates (vs CTC) |
| CR-2026Q4-024 | Gate/safety/site-access lifecycle per deployment |
| CR-2026Q4-025 | Blacklist / do-not-deploy (per principal or global) |
| CR-2026Q4-026 | Replacement manpower on active WO |
| CR-2026Q4-027 | Shutdown / on-demand temporary employment track |
| CR-2026Q4-028 | Multi-level tagging L1 · L2 · L3 Principal→Company→Dept→WO |
| CR-2026Q4-030 | Employee Write Authorization and Record-Level Access Enforcement |
| CR-2026Q4-031 | Registration database contract and plaintext persistence reconciliation |
| CR-2026Q4-032 | LoginID generation and uniqueness protection |
| CR-2026Q4-033 | Preserve Employee Exit History During Ordinary Updates |
| CR-2026Q4-034 | Work Order validity, header/detail relationship and downstream consumers |
| CR-2026Q4-035 | Machine-Key Exposure and Deployment Configuration Verification |

CR-030 through CR-035 are planning identifiers only. They are not ticket-register rows and they are not iTop requests. CR-028 in this pack is tagging only. Expense rollup is an unregistered target concept. No formal CR-029 definition or ticket has been approved. It needs a separate ChatGPT adjudication before it receives a CR identifier. The register row for CR-028 still says tagging plus expense rollup. This pack does not edit that row and does not give the rollup a number. Gate 0 detail is in the [adjudication record](gate-0-cr-adjudication-2026-q4.md).

### Bands

| Band | IDs | Role |
| --- | --- | --- |
| Program | 001 | Stage machine SoR. Architecture freeze NO GO until Gate 0 exits. |
| Identity | 002, 014, 015 | Org code, temp auth, history. 002 design before issuance. |
| Hire | 004–012, 018 | Profile, offer, CTC, finalize. 010 stays optional. |
| Migrate | 003, 007 | Legacy → new company |
| Principal deploy | 019–026 | Client, compliance, mobilize, rate, passes, blacklist, replace. 022 precedes 021. |
| Exit | 006, 013, 016, 017, 033 | Resign/exit, FNF dependency, retire. Payroll enforce is not established. |
| Shutdown | 027 | On-demand temp employment. Does not consume the permanent sequence. |
| Tagging | 028 | L1/L2/L3 only. Expense rollup is not part of this CR. |
| Gate 0 | 030–035 | Write auth, registration contract, LoginID uniqueness, exit-history preservation, WO validity investigation, machine-key verification |

---

## 2. Solution summary

**Do not put parent company (Tata/Adani) on the geo company cascade.** Geo stays Country→State→Region→**contractor company**→Dept→Location | Worksite. Principals are a separate master. Deployment path is Principal → Company → Department → Work Order. As-is, `tlb_WO_Data` stores region, company, and department. Validity dates are identified on `tlb_WO_Details`, not the header. Do not add those fields to the header (CR-034, investigation only). Availability, validity, exhaustion, closure, and shutdown demand stay distinct. Repository code shows no payroll, F&F or deployment reader of WO detail validity. External consumers remain unverified under CR-034.

| Layer | Owns | Key |
| --- | --- | --- |
| **Employment** | Identity under new company | Temp code → org-wide permanent code |
| **Deployment** | Where they work now | Principal + path; many over career |

| Track | When | Code | Ends when |
| --- | --- | --- | --- |
| **A Core** | Normal hire | Org-wide after Dept+WO finalize | Resign / retire / FNF |
| **B Migrate** | HR click old→new | New org-wide code | Same as A |
| **C Shutdown** | On-demand shutdown WO | Shutdown temp code (not org sequence) | WO window end → demob / convert |

### Supersede vs non-disturbance

| Scope | Behavior |
| --- | --- |
| New company (R2R on) | New architecture supersedes registration-only path |
| Legacy company | Unchanged |
| Shared modules | JOBID, attendance, payroll, supply memo, gate/safety, Session builder — integrate only, no big-bang rewrite |

Hard rules: extend `ApplySessionFromEmployeeRow` only (no Forms Auth); no silent JOBID/payroll rewrite; legacy `WorkmanSL` until migration is explicitly approved. Permanent employee code is issued only after approved finalization or approved migration. The temporary candidate code and the shutdown temporary code stay off that sequence.

---

## 3. Flow diagrams

### F1 — Hire-to-retire (employment)

Temporary candidate code and permanent code are different identities. Permanent code is issued only after approval. CR-009 and CR-012 are both inputs; their order stays configurable.

```mermaid
flowchart TD
  PreHire[CR018_Requisition_Interview_BGV] --> TempCand[CR008_Temporary_Candidate_Code]
  TempCand --> Auth[CR014_Temporary_Login]
  Auth --> Profile[CR004_005_Profile_Compliance]
  Profile --> CTC[CR011_CTC_Templates]
  CTC --> Offer[CR009_Offer]
  Profile --> Fin[CR012_Finalize_Dept_WO]
  Offer --> Ready{Permanent_Code_Approved}
  Fin --> Ready
  Ready -->|no| Profile
  Ready -->|yes| Perm[CR002_Permanent_Code]
  Mig[CR003_Migration] --> Link[CR015_Identity_Link]
  Link --> Pend[CR007_Pending_Requisites]
  Pend --> MigOk{Migration_Criteria_Approved}
  MigOk -->|no| Pend
  MigOk -->|yes| Perm
  Perm --> Active[Employment_Active]
  Active --> Ordinary[Ordinary_Update]
  Ordinary --> Keep{CR033_Preserve_Exit_History}
  Keep -->|preserve| Active
  Active --> Resign[CR006_Resignation_or_Exit]
  Active --> Retire[CR016_Retirement]
  Resign --> Explicit[Explicit_Exit_Persists_Details]
  Explicit --> Fnf[CR013_FNF_Dependency]
  Retire --> Fnf
  Fnf --> Pay{CR017_Rule_Proven}
  Pay -->|no| OpenPay[Payroll_Enforcement_Not_Established]
  CTC -.-> Opt[CR010_Optional_Asset]
```

### F2 — Principal deployment

Active employment is the prerequisite. Ordinary demobilize returns to the same employment and can lead to another principal. That path is not a replacement. CR-026 is a separate proposed transition. Its rules are open. No replacement table or schema is defined here.

WO availability and detail-date validity are different decisions. Repository code shows no payroll, F&F or deployment reader of WO detail validity. External consumers remain unverified under CR-034. Detail-date enforcement is not approved. No header validity columns are added.

```mermaid
flowchart TD
  Active[Employment_Active] --> Principal[CR019_Select_Principal]
  Principal --> CoDept[Company_and_Department]
  CoDept --> History[CR022_Same_Employment_History]
  History --> Avail{WO_Available}
  Avail -->|no| Wait[Wait_or_Bench]
  Avail -->|yes| Valid{CR034_Validity_Decision}
  Valid -->|contract_open| Comp{CR020_CR024_Compliance_and_Gate}
  Comp -->|no| Wait
  Comp -->|yes| Allow{CR025_Deploy_Allowed}
  Allow -->|no| Blocked[Do_Not_Deploy]
  Allow -->|yes| Mob[CR021_Mobilize]
  Mob --> OnSite[On_Site_Deployment]
  OnSite --> Leave{Leave_On_Site_Work}
  Leave -->|ordinary_demobilize| Demob[Demobilize]
  Demob --> Again[Redeploy_Same_Employment]
  Again --> Principal
  Leave -->|CR026_replacement| Repl[Replacement_on_Active_WO]
  Repl --> ReplOpen[Replacement_Rules_OPEN]
```

### F3 — Tagging hierarchy (CR-028)

Tag depth is not an employment state and not three parallel assignments of one person. How a person receives a depth is **OPEN — BUSINESS/ARCHITECTURE DECISION REQUIRED**. This diagram does not set that rule.

```mermaid
flowchart TB
  subgraph L1ex [L1_Depth_Option]
    L1[L1_Organization_or_HO]
  end
  subgraph L2ex [L2_Depth_Option]
    L2[L2_Principal]
  end
  subgraph L3ex [L3_Depth_Option]
    P2[Principal] --> Co[Company]
    Co --> Dept[Department]
    Dept --> WO[Work_Order]
  end
```

**L3 illustrative path:** Principal → Company → Department → Work Order (all four required in that example). L1, L2, and L3 are separate depth-option examples. They are not a cumulative hierarchy and not an assignment rule.

### F4 — Expense rollup (unregistered target)

No formal CR identifier has been approved for expense rollup. CR-028 does not include it. The drawing is a target concept only. It needs a separate ChatGPT adjudication before it receives a CR id. It is not a payroll or F&F rule, and it is not implemented.

```mermaid
flowchart LR
  WO[Cost_at_WO] --> Dept[Rollup_Department]
  Dept --> Co[Rollup_Company]
  Co --> Prin[Rollup_Principal]
  Prin --> Org[Rollup_Organization_HO]
```

### F5 — Tracks A / B / C

Track C uses a shutdown code and does not consume the permanent sequence. Convert enters finalization. It receives a permanent code only if that finalization is approved.

```mermaid
flowchart LR
  subgraph TrackA [TrackA_Normal_New_Hire]
    A1[Temporary_Candidate_Code] --> A2[Offer_and_CTC]
    A2 --> A3[Finalize_Dept_WO]
    A3 --> A4{Approved}
    A4 -->|yes| A5[Permanent_Code_Active]
    A4 -->|no| A3
  end
  subgraph TrackB [TrackB_HR_Approved_Migration]
    B1[Legacy_Identity] --> B2[CR015_Identity_Link]
    B2 --> B3[CR007_Pending_Requisites]
    B3 --> B4{Criteria_Approved}
    B4 -->|yes| B5[New_Permanent_Code]
    B4 -->|no| B3
  end
  subgraph TrackC [TrackC_Shutdown_On_Demand]
    C1[Shutdown_Demand] --> C2[Shutdown_Code_Not_Permanent_Sequence]
    C2 --> C3[Time_Bound_Deployment]
    C3 --> C4{Close_or_Convert}
    C4 -->|close| C5[Shutdown_Ended]
    C4 -->|convert| A3
  end
```

### F6 — Geo cascade vs Principal

Principal is not a node in geo `WorkCompany`. The deployment path is a separate relationship. The contractor company is the company already in the geo cascade. Worksite hangs off Department because `tlb_atsworksites` is department-scoped through `Dept_DBCode`. This drawing does not add a column or a relationship.

```mermaid
flowchart TD
  subgraph Geo [Existing_Geo_Cascade]
    Country --> State --> Region --> WorkCo[Contractor_Company]
    WorkCo --> Dept
    Dept --> Loc[Location]
    Dept --> Site[Worksite]
  end
  subgraph Prin [Principal_Master]
    Principal[Principal_Employer]
  end
  subgraph Dep [Deployment_Relationship]
    Principal --> DCo[Company]
    DCo --> DDept[Department]
    DDept --> DWO[Work_Order]
  end
  WorkCo -.->|contractor_company_only| DCo
```

### F7 — End-to-end target

Shutdown deployment stays on the shutdown track. It does not return to permanent employment unless an explicit convert decision enters finalization. WO availability is separate from detail-date validity. Repository code shows no payroll, F&F or deployment reader of those dates. External consumers remain unverified under CR-034. Detail-date enforcement is not approved. Ordinary demobilize is not CR-026 replacement. Replacement rules are open. No replacement schema is defined.

```mermaid
flowchart TD
  subgraph Intake [Intake]
    A[TrackA_CR018]
    B[TrackB_CR003]
    C[TrackC_CR027]
  end
  subgraph Employment [Employment]
    Temp[Temporary_Profile]
    Final[Finalize_CR012]
    Active[Employment_Active]
    ShutEmp[Shutdown_Temporary_Employment]
  end
  subgraph Identity [Identity]
    TempId[Temporary_Code]
    PermId[Permanent_Code_After_Approval_CR002]
    ShutId[Shutdown_Code]
    Legacy[Legacy_WorkmanSL]
  end
  subgraph Deployment [Deployment]
    PrinSel[Principal_Company_Department]
    Avail{WO_Available}
    Valid{CR034_Validity_Decision}
    Comp{Compliance_and_Gate_Clear}
    OnSite[On_Site]
    Dem[Ordinary_Demobilize]
    Repl[CR026_Replacement]
  end
  subgraph ExitBox [Exit]
    Res[CR006_Resignation_or_Exit]
    Ret[CR016_Retirement]
    FF[CR013_FNF_Dependency]
    Pay{CR034_Consumers_Verified}
  end
  A --> Temp --> TempId --> Final
  Final --> Ok{Finalization_Approved}
  Ok -->|yes| PermId --> Active
  Ok -->|no| Temp
  B --> Legacy --> Pend[CR007_Pending_Requisites]
  Pend --> MigOk{Migration_Criteria_Approved}
  MigOk -->|yes| PermId
  MigOk -->|no| Pend
  C --> ShutEmp --> ShutId --> ShutWO[Time_Bound_Shutdown_Deployment]
  ShutWO --> ShutDec{Close_or_Convert}
  ShutDec -->|close| ShutEnd[Shutdown_Ended]
  ShutDec -->|convert| Final
  Active --> PrinSel --> Avail
  Avail -->|no| Bench[Bench_or_Wait]
  Avail -->|yes| Valid
  Valid -->|contract_open| Comp
  Comp -->|yes| OnSite
  Comp -->|no| Bench
  OnSite --> Leave{Leave_On_Site_Work}
  Leave -->|ordinary_demobilize| Dem --> Active
  Leave -->|CR026_replacement| Repl --> ReplOpen[Replacement_Rules_OPEN]
  Active --> Ordinary[Ordinary_Update]
  Ordinary --> Hist{CR033_Preserve_History}
  Hist -->|preserve| Active
  Active --> Res --> Explicit[Explicit_Exit_Persists_Details]
  Explicit --> FF
  Active --> Ret --> FF
  FF --> Pay
  Pay -->|verified| Sep[Enforcement_Requires_Separate_Approval]
  Pay -->|not_verified| Sep
```

### F8 — Gate 0 and release dependencies

Current state only. No Gate 0 item is shown as implemented. Gate 1 is not shown as approved.

```mermaid
flowchart TD
  C030[CR030_HR_Permission_and_Record_Scope] --> Exit{Gate0_Exit}
  C031[CR031_HOLD_Database_Contract] --> Exit
  C032[CR032_HOLD_Uniqueness_Evidence] --> Exit
  C033[CR033_NonProd_Lifecycle_Tests] --> Exit
  C034[CR034_FK_Orphan_Payroll_Investigation] --> Exit
  C035[CR035_Deployed_Fingerprint_Inventory] --> Exit
  C035 --> Exp{Production_Exposure_Confirmed}
  Exp -->|no| NoRot[No_Production_Key_Rotation]
  Exp -->|yes| Inc[Escalate_Security_Incident_Assessment]
  Exit -->|open| NoGo[Gate1_CR001_Architecture_Freeze_NO_GO]
```

---

## 4. As-is geo cascade (analysis)

| Level | Table | Master page |
| --- | --- | --- |
| Country → State → Region → Company | `tlb_work_*` / `tlb_workregion_company` | `work_country` … `work_company` |
| Department | `tlb_workregion_compdept` | `workcompany_dept.aspx` |
| Location | `tlb_workregion_compdept_loc` | `workcomp_dept_locations.aspx` |
| Worksite | `tlb_atsworksites` (one `Dept_DBCode`) | `ats_work_sites.aspx` |
| Work Order | `tlb_WO_Data` | `add_workorders.aspx` |

- Department is the cascade parent of location and of worksite. `tlb_atsworksites` stores one `Dept_DBCode`. That column is existing evidence, not a new relationship.
- WO stores **Region + Company + Department only** (not worksite/location).
- JOBID selects WO + worksite; location list = all locations for that worksite’s department.
- **No “clubbing” feature** — worksite does not store location sets.
- Doc gap: EG-004 (dept hierarchy) still open in evidence register.

---

## 5. WO / principal dynamics

| WO state | Meaning |
| --- | --- |
| Available | Open for mobilize / shutdown call-up |
| Valid | Detail dates exist on `tlb_WO_Details`. Using them as a gate is not approved. |
| Exhausted / closed | No new mobilize; demob actives |
| Shutdown / demand | Track C intake |

`WO_ValidFrom` and `WO_ValidTo` on `tlb_WO_Details` do not by themselves establish a canonical contract, a unique detail row, or an approved payroll, F&F, or deployment rule. Repository code shows no payroll, F&F or deployment reader of those dates. External consumers remain unverified under CR-034. Enforcement needs a later approval. Do not add validity columns to `tlb_WO_Data`. Availability, exhaustion, closure, and shutdown demand stay separate from those dates. Finalize (CR-012), mobilize (CR-021, after CR-022), F&F (CR-013), payroll (CR-017), and the shutdown window (CR-027) are still proposed. None of them is an approved consumer of detail validity.

---

## 6. Employment states

Target states for the new company. They are not implemented.

| Status | Tracks | May deploy? |
| --- | --- | --- |
| `TempCandidate` | A | No |
| `PendingFinalize` | A | No |
| `Active` | A, B | If WO allows |
| `Benched` | A, B | Waiting |
| `ShutdownTemp` | C | Shutdown WO only |
| `ShutdownEnded` | C | No unless convert |
| `Exiting` / `FNF` | A, B | No |
| `Retired` / `Exited` | A, B | No |
| `DoNotDeploy` | any | Blocked |

Deployment: `Mobilized` · `OnSite` · `Demobilized` · `Replaced`.

---

## 7. Build sequence

Dependency order for planning. A row in this table is not an approval and not a ticket. Optional CR-010 is not a mandatory dependency. Ticket creation and iTop children stay deferred. Gate 1 does not start while the [Gate 0 exit list](gate-0-cr-adjudication-2026-q4.md) is open. CR-001 architecture freeze is **NO GO**.

| Gate | CRs | Rule |
| --- | --- | --- |
| 0 Safety | 030, 031, 032, 033, 034, 035 | 030 and 033 are approved definitions only. 031 and 032 are HOLD. 034 is investigation only. 035 plans verification and does not authorize production key rotation. |
| 1 Foundation | 001, 019, 028, 022, 015 design, 002 design | Blocked until Gate 0 exits. 015 and 002 in this gate are design only. |
| 2 Hire-to-employment | 018, 008, 014, 004/005 requirements, 011, 009, 012, optional 010 | 009 versus 012 order stays configurable. |
| 3 Principal deployment | 020, 024, 025, 021, 023, 026 | 022 precedes 021. |
| 4 Migration | 015 use, 003, 007, then 002 issuance | Gate 4 applies the Gate 1 identity link. It is a later phase, not a second design. Permanent code only after approved criteria. |
| 5 Exit and retirement | 006, 013, 017, 016 | 017 waits until CR-034 establishes the WO validity contract and its consumers. |
| 6 Special tracks | 027 | Shutdown code, separate from the permanent sequence. Expense rollup is not in this sequence. It has no formal CR id. |

### Sequence delta versus the 2026-12-12 pack

The previous pack ordered foundation as 014 → 002 → 015 → 019, placed 022 beside mobilize, placed 028 after deployment, and listed iTop child creation as step 1. This revision uses the gate order above. It does not freeze CR-009 before CR-012. It does not create tickets.

---

## 8. Traceability matrix

Programme status only. Not a ticket register. Gate 0 acceptance detail is in the [adjudication record](gate-0-cr-adjudication-2026-q4.md). Priority is shown only where the approved decision assigned one.

| CR | Title | Priority | Lifecycle stage | Dependencies | Status | Acceptance / exit |
| --- | --- | --- | --- | --- | --- | --- |
| 001 | Employee R2R lifecycle program SoR (new company only) | — | Gate 1 programme | Gate 0 exit | Proposed | Architecture freeze NO GO |
| 002 | Org-wide unique employee code (single sequence) | — | Gate 1 design; Gate 4 issuance | 001; issuance after 012 or 003/007 plus 015 and approved criteria | Proposed | Design may proceed only after Gate 1 opens. Issuance is a later approval. |
| 003 | Manual HR/Admin employee company migration | — | Gate 4 migration | 001, 015 | Proposed | HR-approved move. Legacy WorkmanSL remains until that approval. |
| 004 | Aadhaar mandatory at joining | — | Gate 2 hire | 008 | Proposed | Requirements only in this sequence. Not an approved control. |
| 005 | Capture complete employee address | — | Gate 2 hire | 008 | Proposed | Requirements only in this sequence. |
| 006 | Date of Resignation and Date of Exit | — | Gate 5 exit | Active employment; must not contradict 033 | Proposed | Explicit exit persists intended details. |
| 007 | New-company pending requisites after migration | — | Gate 4 migration | 003 | Proposed | Pending until employee or HR completes them. |
| 008 | Temporary candidate registration + temp login code | — | Gate 2 hire | 001, 018 | Proposed | Temp code is not the permanent sequence. |
| 009 | Offer letter generate + accept | — | Gate 2 hire | 011; order versus 012 is configurable | Proposed | Configurable against 012. Not frozen before finalize. |
| 010 | Asset allocation on hire (optional) | — | Gate 2 hire | None mandatory | Optional | Not a hire or finalize dependency. |
| 011 | CTC templates by org / region / skill | — | Gate 2 hire | 008 | Proposed | Templates before offer in the planning list. |
| 012 | Finalize temp→permanent via Dept + Work Order | — | Gate 2 hire | 008; Dept and WO; 009 order configurable | Proposed | Permanent code still needs a separate approval. |
| 013 | F&F settlement bound to tagged Work Order validity | — | Gate 5 exit | 006; WO validity contract OPEN (034) | Proposed | Dependency only. Enforcement is not established. |
| 014 | Temp-code login via existing Session builder | — | Gate 2 identity | 008 | Proposed | Reuse `ApplySessionFromEmployeeRow`. No second login pipeline. |
| 015 | Old↔new employee identity link and history | — | Gate 1 design; Gate 4 migration use | 001 | Proposed | Design and migration use stay in separate phases. |
| 016 | Retirement stage (new company) | — | Gate 5 exit | Distinct from 006 | Proposed | Retirement is not the resignation path. |
| 017 | Payroll/FNF enforce Work Order validity | — | Gate 5 payroll | 013 and a proven 034 contract | Proposed | Not established. Do not treat payroll as a validity consumer. |
| 018 | Requisition / interview / BGV into temp profile | — | Gate 2 hire | 001 | Proposed | Pre-hire into the temporary profile. |
| 019 | Principal employer / client master (Tata, Adani, …) | — | Gate 1 foundation | 001 | Proposed | Not inserted into geo `WorkCompany`. |
| 020 | Principal-specific compliance packs + pending gates | — | Gate 3 deployment | 019 | Proposed | Prerequisite to mobilize. |
| 021 | Mobilize / demobilize to principal site + WO | — | Gate 3 deployment | 022, 020, 024, 025, active employment | Proposed | Same employment identity on redeploy. |
| 022 | Multi-deployment history under one org code | — | Gate 1 foundation | 001, 019 | Proposed | Precedes 021. |
| 023 | Client rate card / billing templates (vs CTC) | — | Gate 3 deployment | 019 | Proposed | Not a mobilize prerequisite. |
| 024 | Gate/safety/site-access lifecycle per deployment | — | Gate 3 deployment | 019 | Proposed | Prerequisite to mobilize. |
| 025 | Blacklist / do-not-deploy (per principal or global) | — | Gate 3 deployment | 019 | Proposed | Can block mobilize. Per principal or global. |
| 026 | Replacement manpower on active WO | — | Gate 3 deployment | 021 | Proposed | Distinct from demobilize and redeploy. Replacement rules are OPEN. No schema is defined. |
| 027 | Shutdown / on-demand temporary employment track | — | Gate 6 shutdown | 001; shutdown WO demand | Proposed | Shutdown code does not consume the permanent sequence. |
| 028 | Multi-level tagging L1 · L2 · L3 Principal→Company→Dept→WO | — | Gate 1 tagging | 001, 019 | Proposed | L3 path stays Principal → Company → Department → Work Order. Expense rollup is not this CR. |
| 030 | Employee Write Authorization and Record-Level Access Enforcement | P0 | Gate 0 employment write auth | Business policy FINAL ([policy record](cr-030-business-policy-adjudication-2026-q4.md)); architecture evidence and separate implementation auth still required | Approved definition | Implementation gated. Not a proven runtime exploit. |
| 031 | Registration database contract and plaintext persistence reconciliation | Unassigned | Gate 0 identity persistence | Canonical contract OPEN | HOLD | Do not pick UAT or Live as canonical. |
| 032 | LoginID generation and uniqueness protection | Unassigned | Gate 0 identity | Fresh constraint evidence OPEN; schema approval separate | HOLD | Uniqueness is not freshly verified. |
| 033 | Preserve Employee Exit History During Ordinary Updates | P1 | Gate 0 exit history | Field semantics and report consumers OPEN | Approved definition | Preparation is evidence, field review, report consumers, and non-production test design. Application remediation is not authorized. |
| 034 | Work Order validity, header/detail relationship and downstream consumers | Unassigned | Gate 0 deployment / payroll investigation | FK, orphans, and external payroll OPEN | Investigation only | Do not add header validity fields. Enforcement is not approved. |
| 035 | Machine-Key Exposure and Deployment Configuration Verification | P1 | Gate 0 deployment configuration | Deployed fingerprint inventory OPEN | Approved definition | Verification planning only. No production rotation. |

OPEN means a business or architecture decision is still required. It is not a hidden approval.

---

## 9. Change history

| When | What |
| --- | --- |
| 2026-12-12 | SR-2026Q4-025: planning pack committed for agent continuity (analysis + CRs + flows). |
| 2026-12-13 | Gate 0 adjudication reconciled for CR-030…035. CR-029 is not a formal CR. Diagrams and gate order revised. No ticket row added. |
| 2026-12-13 | Definition baseline freeze record added: [cr-2026q4-definition-freeze-2026-12-13.md](cr-2026q4-definition-freeze-2026-12-13.md) (ATS-CR-FREEZE-2026Q4-001). Local draft; commit not authorized by the freeze. No ticket row added. |
| 2026-12-13 | CR-030 business policy adjudicated FINAL: [cr-030-business-policy-adjudication-2026-q4.md](cr-030-business-policy-adjudication-2026-q4.md). Implementation not authorized. No ticket row added. |
