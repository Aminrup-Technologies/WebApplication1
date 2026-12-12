# CR-2026Q4 — R2R / HRMS planning pack (under iTop R-000146)

**Ticket (docs):** SR-2026Q4-025  
**Parent iTop:** [R-000146](https://support.aminruptechnologies.co.in/pages/UI.php?operation=details&class=UserRequest&id=146) Employee MDM  
**Status:** Proposed / planning — **no schema or runtime code until CR-001 SoR is confirmed**  
**Audience:** Cursor agents and engineers continuing hire-to-retire work  
**Related as-is:** [hr.md](../modules/hr.md), [employee-registration.md](../modules/employee-registration.md), [exit-process.md](../modules/exit-process.md), [geo-masters.md](../modules/geo-masters.md), [geo-catalog.md](../database/geo-catalog.md), [authentication-flow.md](../architecture/authentication-flow.md)

---

## Agent quick facts

| Fact | Value |
| --- | --- |
| Scope | New company only (R2R on); legacy company undisturbed |
| Parent | iTop R-000146; children `parent_request_id=146`, service **4** / sub **54** |
| Layers | **Employment** (contractor) + **Deployment** (principal / WO) |
| Tracks | A core · B migrate · C shutdown temp |
| Tags | L1 Org/HO · L2 Principal · L3 Principal→Company→Dept→WO |
| Hard stops | No second login pipeline; no principal in geo `WorkCompany`; no frozen JOBID rewrite without own CR |
| CR range | CR-2026Q4-001 … CR-2026Q4-028 |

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

### Bands

| Band | IDs | Role |
| --- | --- | --- |
| Program | 001 | Stage machine SoR |
| Identity | 002, 014, 015 | Org code, temp auth, history |
| Hire | 004–012, 018 | Profile, offer, CTC, finalize |
| Migrate | 003, 007 | Legacy → new company |
| Principal deploy | 019–026 | Client, compliance, mobilize, rate, passes, blacklist, replace |
| Exit | 006, 013, 016, 017 | Resign/exit, FNF↔WO, retire, payroll enforce |
| Shutdown | 027 | On-demand temp employment |
| Tagging | 028 | L1/L2/L3 + expense rollup |

---

## 2. Solution summary

**Do not put parent company (Tata/Adani) on the geo company cascade.** Geo stays Country→State→Region→**contractor company**→Dept→Location | Worksite. Principals are a separate master. Work Orders keep region+company+dept and gain Principal + availability/validity.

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

Hard rules: extend `ApplySessionFromEmployeeRow` only (no Forms Auth); no silent JOBID/payroll rewrite; legacy `WorkmanSL` until migrated.

---

## 3. Flow diagrams

### F1 — Hire-to-retire (employment)

```mermaid
flowchart TD
  PreHire[CR018_PreHire] --> TempCand[CR008_TempCandidate]
  TempCand --> Auth[CR014_TempLogin]
  Auth --> Profile[CR004_005_Profile]
  Profile --> OfferCTC[CR009_011_Offer_CTC]
  OfferCTC --> Finalize[CR012_Finalize_Dept_WO]
  Finalize --> OrgCode[CR002_OrgWide_Code]
  Migrate[CR003_007_Migrate] --> OrgCode
  OrgCode --> Active[Employment_Active]
  Active --> Resign[CR006_Resign_Exit]
  Active --> Retire[CR016_Retirement]
  Resign --> FNF[CR013_017_FNF]
  Retire --> FNF
```

### F2 — Deployment under multiple principals

```mermaid
flowchart TD
  Active[Employment_Active] --> Tag{Current_Tag_Level}
  Tag -->|L1| Bench[Org_or_HO_Bench]
  Tag -->|L2| PrincipalPool[Principal_Pool]
  Tag -->|L3| CheckWO{WO_Available_Valid}
  CheckWO -->|yes| Mobilize[CR021_Mobilize]
  CheckWO -->|no| Wait[Wait_or_Bench]
  Mobilize --> Compliance[CR020_024_Compliance_Passes]
  Compliance --> OnSite[On_Principal_Site]
  OnSite --> Demob[Demobilize]
  Demob --> Active
  Shutdown[CR027_ShutdownTemp] --> CheckWO
```

### F3 — Tagging levels

```mermaid
flowchart TB
  subgraph L1 [L1_Organization_or_HO]
    OrgHO[Org_or_HeadOffice]
  end
  subgraph L2 [L2_Principal]
    Principal[Parent_Company]
  end
  subgraph L3 [L3_Full_Path]
    P2[Principal] --> Co[Company]
    Co --> Dept[Department]
    Dept --> WO[Work_Order]
  end
  Emp[Employee] -->|temp_or_permanent| OrgHO
  Emp -->|temp_or_permanent| Principal
  Emp -->|temp_or_permanent| P2
```

**L3 locked path:** Principal → Company → Department → Work Order (all four required).

### F4 — Expense rollup

```mermaid
flowchart LR
  WO[Cost_at_WO] --> Dept[Rollup_Department]
  Dept --> Co[Rollup_Company]
  Co --> Prin[Rollup_Principal]
  Prin --> Org[Rollup_Org_HO]
```

### F5 — Tracks A / B / C

```mermaid
flowchart LR
  subgraph TrackA [TrackA_Core]
    A1[Temp] --> A2[Offer_CTC] --> A3[Finalize] --> A4[OrgCode_Active]
  end
  subgraph TrackB [TrackB_Migrate]
    B1[HR_Click] --> B2[Pending_Requisites] --> B3[OrgCode_Active]
  end
  subgraph TrackC [TrackC_Shutdown]
    C1[Shutdown_WO] --> C2[ShutTemp_Code] --> C3[Windowed_Deploy]
    C3 --> C4{End_Window}
    C4 -->|convert| A3
    C4 -->|close| C5[ShutdownEnded]
  end
```

### F6 — Geo cascade vs Principal layer

```mermaid
flowchart TD
  subgraph Geo [AsIs_Geo_Cascade]
    Country --> State --> Region --> Company --> Dept
    Dept --> Loc[Location]
    Company --> Site[Worksite]
  end
  subgraph New [New_HRMS_Layer]
    PrincipalMaster[Principal_Master]
    TagL3[L3_Principal_Company_Dept_WO]
    PrincipalMaster --> TagL3
    Company --> TagL3
    Dept --> TagL3
    WOMaster[Work_Order] --> TagL3
  end
```

### F7 — End-to-end target

```mermaid
flowchart TD
  subgraph intake [Intake]
    SrcA[TrackA_NewHire] --> Temp[Temp_or_Shutdown_Profile]
    SrcB[TrackB_Migrate] --> PendingReq[Pending_Requisites]
    SrcC[TrackC_ShutdownDemand] --> ShutTemp[Shutdown_Temp_Code]
    Temp --> Profile[Profile_Offer_CTC]
    ShutTemp --> ShutProfile[Minimal_Profile_Compliance]
  end
  subgraph employ [Employment_Layer]
    Profile --> Finalize[Finalize_Dept_WO]
    Finalize --> OrgCode[OrgWide_Employee_Code]
    PendingReq --> OrgCode
    ShutProfile --> ShutActive[Shutdown_Active_no_org_code]
    OrgCode --> EmpActive[Employment_Active]
  end
  subgraph deploy [Deployment_Layer]
    EmpActive --> CheckWO{WO_Available_and_Valid}
    ShutActive --> CheckWO
    CheckWO -->|yes| Mobilize[Mobilize_Principal_Site]
    CheckWO -->|no| Bench[Bench_or_Waitlist]
    Mobilize --> OnSite[On_Principal_Site]
    OnSite --> WOEnd{WO_or_Shutdown_Window_End}
    WOEnd -->|core| Demob[Demobilize_stay_employed]
    WOEnd -->|shutdown| SoftExit[Soft_Exit_or_Convert]
    Demob --> EmpActive
  end
  subgraph exitFull [Full_Exit]
    EmpActive --> Resign[Resign_Retire]
    Resign --> FNF[FNF_gated_by_WO_validity]
  end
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

- After company, tree **forks**: dept→location vs worksite→one dept.
- WO stores **Region + Company + Department only** (not worksite/location).
- JOBID selects WO + worksite; location list = all locations for that worksite’s department.
- **No “clubbing” feature** — worksite does not store location sets.
- Doc gap: EG-004 (dept hierarchy) still open in evidence register.

---

## 5. WO / principal dynamics

| WO state | Meaning |
| --- | --- |
| Available | Open for mobilize / shutdown call-up |
| Valid | Today in validity window |
| Exhausted / closed | No new mobilize; demob actives |
| Shutdown / demand | Track C intake |

Gates: finalize (CR-012), mobilize (CR-021+), FNF (CR-013/017), shutdown window end (CR-027).

---

## 6. Employment states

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

## 7. Build sequence (after confirm)

1. Confirm CR-001…028; create iTop children under R-000146.
2. Draft CR-001 SoR (stage machine).
3. Foundation: 014 → 002 → 015 → 019.
4. Hire A: 008/004/005/018 → 011/009/012 → 010.
5. Deploy: 020/024 → 021/022/023 → 025/026.
6. Tagging: 028.
7. Shutdown C: 027.
8. Migrate B: 003/007.
9. Exit: 006 → 013/017 → 016.

---

## 8. Change history

| When | What |
| --- | --- |
| 2026-12-12 | SR-2026Q4-025: planning pack committed for agent continuity (analysis + CRs + flows). |
