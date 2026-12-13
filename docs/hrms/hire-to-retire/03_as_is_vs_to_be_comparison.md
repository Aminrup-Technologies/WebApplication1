# AS-IS vs TO-BE Comparison — HRMS Hire-to-Retire

**Ticket:** SR-2026Q4-029  
**Freeze:** ATS-CR-FREEZE-2026Q4-001 (2026-12-13) + Gate 0 (2026-12-13)  
**Rule:** TO-BE column reflects **verified frozen CR requirements only**. Implementation is **not** authorized.

### Change Type values

| Value | Meaning |
| --- | --- |
| **NEW** | Process/capability introduced by a verified frozen CR |
| **MODIFIED** | Existing AS-IS behavior changed by a verified frozen CR |
| **REMOVED** | Existing behavior removed by a verified frozen CR |
| **UNCHANGED** | No verified frozen CR changes this area |
| **CLARIFICATION REQUIRED** | Frozen CR exists but definition/rules insufficient or disposition D/OPEN |

---

## Consolidated comparison

| Lifecycle | AS-IS Behavior | TO-BE Behavior | Change Type | CR ID | Impact |
| --- | --- | --- | --- | --- | --- |
| 1. Workforce Planning & Manpower Requisition | JOBID/WO/manpower attach operational; no HR requisition ATS | Requisition feeds temporary candidate profile (states OPEN) | NEW / CLARIFICATION REQUIRED | CR-018 | New pre-hire intake for new company; design blocked on intake states |
| 2. Recruitment & Candidate Management | Public `career.aspx` / `apply.aspx` only; no ERP candidate identity | Temporary candidate registration + temp code ≠ permanent sequence | NEW | CR-008 | Splits hire identity from permanent code |
| 2b. Candidate authentication | Login only for muster employees via Session builder | Temp-code login reuses `ApplySessionFromEmployeeRow` only | NEW | CR-014 | Extends Session path; forbids second auth pipeline |
| 3. Interview & Selection | Not found | Interview outcomes into temp profile (detail OPEN) | NEW / CLARIFICATION REQUIRED | CR-018 | Requires state/ownership design |
| 4. Offer Management | Not found | Offer letter generate + accept; order vs finalize configurable | NEW / CLARIFICATION REQUIRED | CR-009 | New commercial hire step; order not frozen |
| 5. Pre-Joining & Documentation | Registration captures identity/bank/passes in one insert | Complete address capture required as requirements | CLARIFICATION REQUIRED | CR-005 | Field catalogue not frozen |
| 5b. Aadhaar at joining | Not enforced as approved control | Mandatory Aadhaar **not** approved | UNCHANGED (HOLD boundary) | CR-004 | H disposition — exclude from approved TO-BE ops |
| 5c. Asset allocation | Not found | Optional asset allocation on hire | NEW (parked) | CR-010 | Optional; not a finalize dependency |
| 6. Employee Onboarding | Direct Active muster insert | Finalize via Dept + WO before permanent code | NEW / CLARIFICATION REQUIRED | CR-012 | Ends registration-only path for new company |
| 6b. Permanent employee code | `WorkmanSL` practical unique key (UI duplicate check) | Org-wide permanent sequence after approved finalize/migrate | NEW | CR-002 | Identity model change for new company |
| 6c. CTC / offer packages | Wage/category/designation masters | CTC templates by org/region/skill | NEW / CLARIFICATION REQUIRED | CR-011 | Calculation rules OPEN |
| 7. Employee Master & Profile | Session-gated master pages; no `HR` permission code | Authorized HR GLOBAL_ALL; DM employee-master R/W NONE; sensitive fields separate; server-side enforcement | MODIFIED | CR-030 | Major authorization redesign (impl gated) |
| 7b. Registration persistence / plaintext | Hashed + plaintext password paths diverge (single vs bulk vs update) | Canonical contract required before remediation | CLARIFICATION REQUIRED (HOLD) | CR-031 | Investigation HOLD — not implementation |
| 7c. LoginID uniqueness | Generator race-prone; UI-only WorkmanSL duplicate check | Uniqueness protection after fresh DB evidence | CLARIFICATION REQUIRED (HOLD) | CR-032 | Investigation HOLD |
| 8. Confirmation & Probation | Not found | Not specified by frozen CRs | UNCHANGED | — | Gap remains |
| 9. Attendance & Shift Management | JOB punch + sheets + OT calc operational | Core attendance unchanged unless deployment-level passes defined | UNCHANGED / CLARIFICATION REQUIRED | CR-024 (partial) | CR-024 may later change site-access lifecycle |
| 10. Leave Management | Menu stub; FL tags only | Not covered by frozen CRs | UNCHANGED | — | Gap remains |
| 11. Holiday & Calendar Management | NH/FL tags; no holiday master | Not covered | UNCHANGED | — | Gap remains |
| 12. Timesheets & Overtime | JOB attendance + OT utilities | Not covered for redesign | UNCHANGED | — | Continues AS-IS |
| 13. Payroll & Salary Processing | Dashboards, statutory sheets, deductions operational | Base payroll unchanged; WO-validity enforcement **not** approved | UNCHANGED / HOLD | CR-017, CR-034 | Enforcement blocked |
| 14. Compensation & Benefits | Partial wage masters | CTC template capability (rules OPEN) | NEW / CLARIFICATION REQUIRED | CR-011 | Same as 6c |
| 15. Employee Loans & Advances | Payroll advance/deduction pages; loan menu stub | Not covered | UNCHANGED | — | Continues AS-IS partial |
| 16. Performance Management & Appraisal | Not found | Not covered | UNCHANGED | — | Gap remains |
| 17. Training & Development | CSM + e-LMS operational | Not in R2R CR catalogue | UNCHANGED | — | Continues AS-IS |
| 18. Employee Transfers & Internal Movement | HR transfer not found (material transfer only) | Manual HR/Admin **company migration** with identity link | NEW | CR-003, CR-015 | Migration ≠ classic posting transfer |
| 18b. Pending requisites after migrate | N/A | Pending checklist after migration | NEW / CLARIFICATION REQUIRED | CR-007 | Catalogue OPEN |
| 19. Promotions & Designations | Designation field only; no promotion workflow | Not covered | UNCHANGED | — | Gap remains |
| 20. Grievances | Helpdesk grievances operational | Not covered for change | UNCHANGED | — | Continues AS-IS |
| 20b. Disciplinary | Not found | Not covered | UNCHANGED | — | Gap remains |
| 21. HR Letters & Document Management | Not found (salary slip ≠ letter suite) | Offer letters only | NEW | CR-009 | Relieving/experience still absent |
| 22. Employee Separation & Resignation | Manual muster exit fields; no workflow | Explicit DOR/DOE semantics; resignation path | MODIFIED | CR-006 | Formalizes exit dates for new company |
| 22b. Exit history integrity | Ordinary updates can clear exit fields | Ordinary updates must preserve exit history; Permanent exit still persists details | MODIFIED | CR-033 | Approved definition; prep only |
| 23. Exit Clearance & No-Dues | Not found | Not covered as clearance module | UNCHANGED | — | Gap remains |
| 24. Full & Final Settlement | Not found | F&F bound to tagged WO validity — **HOLD** | NEW / HOLD / CLARIFICATION REQUIRED | CR-013, CR-034 | Cannot implement until validity contract proven |
| 25. Relieving & Experience Letters | `DO_Relief` field only; no letter module | Dates may align with CR-006; letter generation not specified | UNCHANGED / CLARIFICATION REQUIRED | CR-006 | Letter suite still absent |
| 26. Employee History & Alumni | Muster history; exit fields fragile | Old↔new identity link; retirement stage; preserved exit history | NEW / MODIFIED | CR-015, CR-016, CR-033 | Continuity + retirement boundary |
| 27. Principal employer / client | Geo `WorkCompany` contractor cascade only | Separate Principal master | NEW | CR-019 | Structural master split |
| 28. Deployment mobilize/demobilize | JOB site work exists; no employment deployment layer | Mobilize/demobilize under one org code with history | NEW | CR-021, CR-022 | New deployment lifecycle |
| 29. Compliance / gate-safety per deployment | Employee-level Gate/Safety fields | Principal compliance packs + deployment gate/safety lifecycle | NEW / CLARIFICATION REQUIRED | CR-020, CR-024 | Rules OPEN; as-is fields insufficient alone |
| 30. Blacklist / do-not-deploy | Not found | Deploy allow/deny per principal or global | NEW / CLARIFICATION REQUIRED | CR-025 | Scope choice OPEN |
| 31. Replacement manpower | Not found | Mid-WO replacement distinct from demob | NEW / CLARIFICATION REQUIRED | CR-026 | Rules/schema OPEN |
| 32. Shutdown temporary employment | Not found as separate track | Track C shutdown code + windowed demob/convert | NEW | CR-027 | Separate sequence from permanent |
| 33. Multi-level tagging | Not found as L1/L2/L3 employment tagging | Tagging depths Principal→Co→Dept→WO; assignment OPEN | NEW / HOLD / CLARIFICATION REQUIRED | CR-028 | Tagging only; expense rollup excluded |
| 34. Client billing vs CTC | Not found | Rate card / billing templates (optional) | NEW (parked) | CR-023 | Not mobilize prerequisite |
| 35. Programme SoR / stage machine | Implicit WorkStatus only | Formal R2R stage machine SoR | CLARIFICATION REQUIRED | CR-001 | Architecture freeze NO GO |
| 36. Machine-key / ViewState config | Tracked example fingerprints match local; deployed unknown | Verification planning; no production rotation authorized | MODIFIED (ops/security planning) | CR-035 | Not an HR workflow; Gate 0 P1 |

---

## Change-type tally (lifecycle rows above)

| Change Type | Count (approx., including sub-rows) |
| --- | ---: |
| NEW (incl. parked/HOLD-new) | 18 |
| MODIFIED | 4 |
| REMOVED | **0** |
| UNCHANGED | 12 |
| CLARIFICATION REQUIRED (primary or combined) | 14 |
| HOLD boundary called out | 5 (CR-004, 013/017, 031, 032, 028 tagging boundary) |

**REMOVED processes:** None of the verified frozen CRs remove an existing operational AS-IS workflow. They add/supersede for **new company** or constrain authorization/exit preservation.

---

## Critical AS-IS vs TO-BE differences (executive)

1. **Identity model:** AS-IS creates Active employees immediately; TO-BE introduces temporary candidate → finalize/migrate → permanent code.  
2. **Authorization:** AS-IS has no `HR` permission code; TO-BE CR-030 defines GLOBAL_ALL HR with DM exclusion and sensitive-field separation.  
3. **Exit integrity:** AS-IS can clear exit history on ordinary update; TO-BE CR-033 forbids that.  
4. **Deployment layer:** AS-IS has JOB/site work; TO-BE adds Principal + mobilize/demobilize under one employment identity.  
5. **F&F / WO validity:** Proposed in catalogue but **HOLD** — not approved TO-BE enforcement.  
6. **Classic HRMS gaps** (leave, appraisal, probation, promotions, clearance, letter suite beyond offer) remain **UNCHANGED gaps** — not filled by this freeze.  
7. **Implementation:** Freeze is requirements governance only — **no CR is READY for application implementation**.

---

**Companion:** [01_as_is_hire_to_retire.md](01_as_is_hire_to_retire.md) · [02_to_be_hire_to_retire.md](02_to_be_hire_to_retire.md) · [04_hire_to_retire_process_diagrams.md](04_hire_to_retire_process_diagrams.md) · [05_cr_traceability_matrix.md](05_cr_traceability_matrix.md)
