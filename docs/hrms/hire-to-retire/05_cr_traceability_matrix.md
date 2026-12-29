# CR Traceability Matrix — Verified Frozen CRs (12–13 Dec 2026)

**Ticket:** SR-2026Q4-029  
**Freeze record:** ATS-CR-FREEZE-2026Q4-001 — `docs/operations/cr-2026q4-definition-freeze-2026-12-13.md`  
**Gate 0 record:** `docs/operations/gate-0-cr-adjudication-2026-q4.md`  
**Planning pack:** `docs/operations/cr-2026q4-r2r-hrms-planning-pack.md`  
**Parent iTop (programme):** R-000146 (children deferred — freeze does not authorize ticket creation)

---

## 1. Freeze / approval evidence summary

| Evidence | Date | What it proves |
| --- | --- | --- |
| Planning pack committed (SR-2026Q4-025) | 2026-12-12 | CR-001…028 catalogue + flows exist as planning artefacts |
| Gate 0 adjudication | 2026-12-13 | CR-030/033/035 approved definitions; 031/032 HOLD; 034 investigation |
| Controlled Definition Baseline Freeze (user-approved) | 2026-12-13 | Catalogue 001–028 + Gate 0 items frozen as requirements baseline; **implementation not authorized** |
| CR-030 business policy FINAL | 2026-12-13 | Policy A1–A8 / §1–§2 decisions; amendment HR Administrator for exceptional non-HR cross-region |
| CR-030 decision closure register persistence | 2026-12-13 | D1–D5 parked pending revalidation — not impl auth |

**UNVERIFIED / excluded**

| Item | Classification |
| --- | --- |
| CR-2026Q4-029 expense rollup | Excluded — not a formal CR |
| Pack F4 expense rollup diagram | Unregistered target concept |
| `docs/CR-001_*` Supervisor Wizard / JOBID docs | Different CR programme — do not map as R2R CR-001 |
| Any CR frozen solely because a file was edited on 12–13 Dec without freeze evidence | Excluded |

---

## 2. Master traceability — CR-2026Q4-001 … 028

| CR ID | Title | Freeze date evidence | Disposition | Readiness | Module / lifecycle | AS-IS screens / objects | Proposed workflow change | Approval change | Data change | Notification change | Business rules | Acceptance (from freeze/pack) | Impl status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **001** | Employee R2R lifecycle SoR | 2026-12-13 freeze §4.1 | D | BLOCKED | Programme | WorkStatus only | Stage machine SoR | TBD | TBD | NOT VERIFIED | Employment stages OPEN | Architecture freeze NO GO | Not implemented; NO GO |
| **002** | Org-wide unique employee code | 2026-12-13 | B | BLOCKED | Hire / identity | `WorkmanSL` UI uniqueness | Permanent sequence after finalize/migrate | Issuance approval required | New permanent code model | NOT VERIFIED | Temp/shutdown ≠ permanent sequence | Design after Gate 1; issuance later | Not implemented |
| **003** | Manual HR/Admin company migration | 2026-12-13 | B | BLOCKED | Movement | Not found | Click migrate | HR/Admin criteria OPEN | Company move + audit | NOT VERIFIED | Preserve legacy until approved | Depends on CR-015 | Not implemented |
| **004** | Aadhaar mandatory at joining | 2026-12-13 | H | BLOCKED | Pre-join | Not approved control | — | — | — | — | **Not an approved control** | HOLD boundary | Excluded from approved TO-BE ops |
| **005** | Complete employee address | 2026-12-13 | D | BLOCKED | Pre-join / master | Partial registration fields | Capture complete address | TBD | Address fields OPEN | NOT VERIFIED | Field catalogue OPEN | Clarification required | Not implemented |
| **006** | Date of Resignation and Date of Exit | 2026-12-13 | B | BLOCKED | Separation | `DOR`/`DOE` fields exist | Formal resign/exit semantics | TBD | Date semantics | NOT VERIFIED | Align with CR-033 | Boundary freeze | Fields exist; workflow absent |
| **007** | Pending requisites after migration | 2026-12-13 | D | BLOCKED | Migration | Not found | Pending checklist | TBD | Requisite catalogue OPEN | NOT VERIFIED | Catalogue OPEN | Clarification required | Not implemented |
| **008** | Temporary candidate + temp login code | 2026-12-13 | B | BLOCKED | Recruitment / onboarding | Direct Active insert | Temp identity separate | TBD | Temp code | NOT VERIFIED | Temp ≠ permanent sequence | Boundary freeze | Not implemented |
| **009** | Offer letter generate + accept | 2026-12-13 | B | BLOCKED | Offer | Not found | Generate + accept | Template/approvers OPEN | Offer artefacts | NOT VERIFIED | Order vs CR-012 configurable | Boundary freeze | Not implemented |
| **010** | Asset allocation on hire | 2026-12-13 | P | OPTIONAL | Onboarding | Not found | Optional assets | TBD | Asset records | NOT VERIFIED | Optional | Parked | Not implemented |
| **011** | CTC templates | 2026-12-13 | D | BLOCKED | Compensation | Wage masters | Template engine | TBD | Templates OPEN | NOT VERIFIED | Calc rules OPEN | Clarification required | Not implemented |
| **012** | Finalize temp→permanent via Dept+WO | 2026-12-13 | B | BLOCKED | Onboarding | Not found | Finalize gate | Criteria OPEN | Finalization state | NOT VERIFIED | Dept+WO required | Boundary freeze | Not implemented |
| **013** | F&F bound to tagged WO validity | 2026-12-13 | H | BLOCKED | F&F | Not found | F&F↔WO validity | — | — | — | Blocked on CR-034 | HOLD | Not approved |
| **014** | Temp-code login via Session builder | 2026-12-13 | B | BLOCKED | Auth | `ApplySessionFromEmployeeRow` | Extend for temp | — | Temp Session | NOT VERIFIED | No second login / Forms Auth | Boundary freeze | Not implemented |
| **015** | Old↔new identity link and history | 2026-12-13 | B | BLOCKED | History / migrate | Not found | Identity link | — | Link + history | NOT VERIFIED | Design before migrate | Precedes CR-003 | Not implemented |
| **016** | Retirement stage | 2026-12-13 | B | BLOCKED | Separation | Not found | Retirement ≠ resignation | TBD | Retirement state | NOT VERIFIED | Criteria OPEN | Boundary freeze | Not implemented |
| **017** | Payroll/FNF enforce WO validity | 2026-12-13 | H | BLOCKED | Payroll / F&F | No WO-validity consumer found | Enforcement | — | — | — | Blocked on CR-034 | HOLD | Not approved |
| **018** | Requisition / interview / BGV → temp | 2026-12-13 | D | BLOCKED | Recruitment | Public apply only | Intake → temp profile | TBD | Intake states OPEN | NOT VERIFIED | States OPEN | Clarification required | Not implemented |
| **019** | Principal employer / client master | 2026-12-13 | B | BLOCKED | Deployment | Geo WorkCompany only | Separate Principal master | TBD | Principal entity | NOT VERIFIED | Not in geo cascade | Boundary freeze | Not implemented |
| **020** | Principal compliance packs | 2026-12-13 | D | BLOCKED | Deployment | Not found | Pending gates | TBD | Compliance rules OPEN | NOT VERIFIED | Rules OPEN | Clarification required | Not implemented |
| **021** | Mobilize / demobilize | 2026-12-13 | B | BLOCKED | Deployment | JOB site work only | Mobilize/demobilize | Prerequisites | Deployment states | NOT VERIFIED | Depends on 022/020/024/025 | Boundary freeze | Not implemented |
| **022** | Multi-deployment history | 2026-12-13 | B | BLOCKED | Deployment | Not found | History under one code | — | Deployment history | NOT VERIFIED | Precedes CR-021 | Boundary freeze | Not implemented |
| **023** | Client rate card / billing vs CTC | 2026-12-13 | P | OPTIONAL | Commercial | Not found | Billing templates | TBD | Rate cards | NOT VERIFIED | Not mobilize prerequisite | Parked | Not implemented |
| **024** | Gate/safety lifecycle per deployment | 2026-12-13 | D | BLOCKED | Attendance / site access | Employee-level Gate/Safety fields | Deployment-level lifecycle | TBD | Per-deployment passes OPEN | NOT VERIFIED | As-is fields ≠ deployment lifecycle | Clarification required | Not implemented |
| **025** | Blacklist / do-not-deploy | 2026-12-13 | D | BLOCKED | Deployment | Not found | Block mobilize | TBD | Blacklist scope OPEN | NOT VERIFIED | Per principal vs global OPEN | Clarification required | Not implemented |
| **026** | Replacement manpower on active WO | 2026-12-13 | D | BLOCKED | Deployment | Not found | Replacement ≠ demob | TBD | No schema defined | NOT VERIFIED | Rules OPEN | Clarification required | Not implemented |
| **027** | Shutdown temporary employment | 2026-12-13 | B | BLOCKED | Hire / deploy | Not found | Track C shutdown code | TBD | Shutdown code | NOT VERIFIED | Off permanent sequence | Boundary freeze | Not implemented |
| **028** | Multi-level tagging L1/L2/L3 | 2026-12-13 | H | BLOCKED | Tagging | Not found | Tagging only | Assignment OPEN | Tag depths | NOT VERIFIED | Expense rollup excluded; assignment OPEN | HOLD / tagging only | Not implemented; register title conflict |

---

## 3. Master traceability — Gate 0 CR-2026Q4-030 … 035

| CR ID | Title | Freeze / Gate 0 evidence | Disposition | Priority | Module | AS-IS evidence | Proposed change | Impl status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **030** | Employee write authorization & record-level access | Gate 0 2026-12-13; freeze §4.3 G; policy FINAL 2026-12-13 | **G** | P0 | Employee master / authz | `docs/modules/hr.md` — no `HR` code; Session/chrome pages | GLOBAL_ALL HR; DM NONE; sensitive fields; HR Admin approvals; server-side enforcement | Definition approved; **implementation NOT authorized**; D1–D5 parked |
| **031** | Registration DB contract & plaintext persistence | Gate 0 HOLD | **H** | Unassigned | Registration | Single vs bulk vs `viewupdate_empmustertabledata_v2` plaintext path | Canonical contract after investigation | HOLD — no implementation |
| **032** | LoginID generation & uniqueness | Gate 0 HOLD | **H** | Unassigned | Identity | Race-prone generator; UI WorkmanSL check | Uniqueness after fresh DB evidence | HOLD — no schema change |
| **033** | Preserve employee exit history | Gate 0 approved; freeze G; prep only | **G** | P1 | Exit / master update | Ordinary update can clear `DOR`/`DOE`/`DO_Relief`/`ExitType`/`ExitInitiatedByWrk` | Preserve on ordinary update; Permanent exit persists | Prep authorized; **app remediation NOT authorized** |
| **034** | WO validity header/detail & consumers | Gate 0 investigation | **H** | Unassigned | WO / payroll / F&F | Validity on `tlb_WO_Details`; not on header; no repo payroll consumer | Investigate FK/orphans/external consumers | Investigation only — blocks 013/017 |
| **035** | Machine-key exposure & deployment config | Gate 0 approved verification planning | **G** | P1 | Security / config | Example vs local fingerprint match; deployed unknown | Inventory; safe example cleanup; no prod rotation without evidence | Verification planning only |

---

## 4. Screen / object impact map (where AS-IS exists)

| AS-IS artefact | Affected by frozen CR(s) | Nature of impact (proposed) |
| --- | --- | --- |
| `emp_registration.aspx(.cs)` / `SP_InsertInto_EmployeeMusterTable` | 008, 005, 014, 031, 032, 002, 012 | Superseded for new-company path by temp→finalize; plaintext/LoginID HOLDs |
| `emp_bulkregistration.aspx(.cs)` | 031, 008 | Persistence contract HOLD; temp identity |
| `viewupdate_empmustertabledata*.aspx(.cs)` | 030, 033, 006, 024 | Authz rewrite; exit preserve; resign dates; deployment passes later |
| `view_emp_mastertbldata*.aspx(.cs)` | 030, 033, 006 | Same |
| `Login.aspx(.cs)` / Session builder | 014, 032 | Temp login extension; LoginID HOLD |
| `AuthorizationService` / overlay | 030 | New HR write model (design later) |
| Gate/Safety muster fields + IN-punch | 024 | Employee-level today → deployment-level OPEN |
| Payroll dashboards / deductions | 017, 013, 034 | Enforcement HOLD |
| `tlb_WO_Details` validity fields | 034, 013, 017 | Investigation; no approved enforcement |
| Public `career.aspx` / `apply.aspx` | 018 | May feed temp profile — OPEN |
| CSM / e-LMS / helpdesk | — | No R2R freeze change |
| Leave/loan menu stubs | — | No freeze coverage |

---

## 5. Dependencies (frozen sequencing — planning only)

```text
Gate 0 (030–035) exit
  → Gate 1 / CR-001 architecture (currently NO GO)
    → Identity: 015 design, 008, 014, 019, 022, 002 design
      → Hire: 018 → 008 → 011/009/012 (009↔012 order configurable) → 002 issuance
      → Migrate: 015 → 003 → 007 → 002 issuance
      → Deploy: 019/022 → 020/024/025 → 021; 026 separate OPEN; 023 optional
      → Exit: 006/016 + 033; 013/017 blocked on 034
      → Shutdown: 027
      → Tagging: 028 (tagging only)
```

---

## 6. Overlaps and conflicts (recorded, not reconciled)

| Conflict | Sources | Resolution status |
| --- | --- | --- |
| CR-028 tagging vs register “+ expense rollup” | Freeze §4.2 vs `ticket-register-2026-Q4.md` | Freeze wins for TO-BE: tagging only; rollup unregistered |
| CR-009 vs CR-012 order | Planning pack F1 / freeze | Configurable — **not frozen** |
| CR-001 priority | Pack `—` vs historical P0 note | **UNRESOLVED** — freeze §9 |
| CR-004 in catalogue vs not approved control | Freeze H | Exclude from approved TO-BE ops |
| CR-013/017 vs missing WO consumer | Freeze H + CR-034 | HOLD until investigation + separate rule |
| Ordinary demob vs CR-026 | Pack F2 | Replacement rules OPEN |
| Policy “clarifications none outstanding” vs D1–D5 | CR-030 policy vs closure register | Policy A1–A8 closed; D1–D5 operational still pending |

---

## 7. Implementation status (separate from freeze approval)

| Status | CRs |
| --- | --- |
| Requirements baseline frozen | 001–028, 030–035 (as catalogued) |
| Approved definition (G) | 030, 033, 035 |
| Boundary freeze (B) | 002, 003, 006, 008, 009, 012, 014, 015, 016, 019, 021, 022, 027 |
| Decision required (D) | 001, 005, 007, 011, 018, 020, 024, 025, 026 |
| HOLD / investigation (H) | 004, 013, 017, 028, 031, 032, 034 |
| Optional / parked (P) | 010, 023 |
| Application implementation authorized | **None** |
| READY for implementation | **None** (freeze §3) |

---

## 8. Document cross-links

| Deliverable | Path |
| --- | --- |
| AS-IS | [01_as_is_hire_to_retire.md](01_as_is_hire_to_retire.md) |
| TO-BE | [02_to_be_hire_to_retire.md](02_to_be_hire_to_retire.md) |
| Comparison | [03_as_is_vs_to_be_comparison.md](03_as_is_vs_to_be_comparison.md) |
| Diagrams | [04_hire_to_retire_process_diagrams.md](04_hire_to_retire_process_diagrams.md) |

---

**End of CR traceability matrix**
