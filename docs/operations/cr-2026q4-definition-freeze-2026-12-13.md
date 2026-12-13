# ATS — CR Definition Baseline Freeze and Implementation Readiness Register

**Record ID:** ATS-CR-FREEZE-2026Q4-001  
**Freeze date:** 2026-12-13  
**Programme:** R2R / HRMS under iTop parent [R-000146](https://support.aminruptechnologies.co.in/pages/UI.php?operation=details&class=UserRequest&id=146)  
**Baseline planning pack:** [cr-2026q4-r2r-hrms-planning-pack.md](cr-2026q4-r2r-hrms-planning-pack.md)  
**Gate 0 adjudication:** [gate-0-cr-adjudication-2026-q4.md](gate-0-cr-adjudication-2026-q4.md)  
**Evidence HEAD (at freeze drafting):** `f337ad323db02f4bacb0ae1831e0956351b323d6`  
**Branch:** `Oct_to_Dec_2026_Support_N_Dev_Works`  
**Decision authority:** ChatGPT — ATS Architecture and Scope Authority  
**Independent audit:** Freebuff (read-only)  
**Documentation agent:** Cursor (documentation only)  
**Approval:** User-approved controlled baseline freeze  
**Record status:** CONTROLLED BASELINE FROZEN — IMPLEMENTATION NOT AUTHORIZED  
**Repository action:** LOCAL DRAFT FOR INDEPENDENT FREEBUFF REVIEW — commit / push / merge not authorized by this freeze

---

## 0. How to read this record

| Label | Meaning in this file |
| --- | --- |
| **Approved decision** | Explicitly frozen by this user-approved freeze and/or by [Gate 0 adjudication](gate-0-cr-adjudication-2026-q4.md) |
| **Repository fact** | Present in working-tree or committed ops/module docs cited below |
| **Historical / external** | Referenced from earlier adjudication context; not re-proven from a repository file in this pass |
| **UNRESOLVED** | Cannot be fully verified from cited sources without inventing policy; evidence gap named |

This freeze is a **requirements-governance decision only**. Approval of this controlled baseline **does not** constitute implementation authorization for any CR.

Related as-is module and architecture evidence (not implementation approval):

- [hr.md](../modules/hr.md)
- [employee-registration.md](../modules/employee-registration.md)
- [exit-process.md](../modules/exit-process.md)
- [geo-masters.md](../modules/geo-masters.md)
- [authentication-flow.md](../architecture/authentication-flow.md)
- [authorization-flow.md](../architecture/authorization-flow.md)
- [payroll.md](../modules/payroll.md)
- [gate-pass.md](../modules/gate-pass.md)
- [safety-pass.md](../modules/safety-pass.md)

---

## 1. Formal decision

The user has approved the proposed controlled CR Definition Baseline Freeze.

The freeze establishes the current CR catalogue, approved scope boundaries, documented architecture invariants, dependencies, sequencing, exclusions and unresolved decisions as the controlled requirements baseline.

It does **not**:

- Approve implementation of any application, database, SQL, configuration or infrastructure change.
- Declare Gate 0 complete.
- Authorize Gate 1 or the CR-001 architecture freeze.
- Declare all CRs fully specified or implementation-ready.
- Authorize iTop ticket creation or ticket-register modification.
- Authorize document commit, push or merge.
- Authorize production deployment, configuration changes or machine-key rotation.

No agent may interpret this approval as blanket implementation permission.

---

## 2. Scope of the freeze

### Included

- Formal CR catalogue: CR-2026Q4-001 through CR-2026Q4-028 (**repository fact:** planning-pack catalog §1).
- Approved Gate 0 definitions: CR-2026Q4-030, CR-2026Q4-033 and CR-2026Q4-035 (**approved decision:** Gate 0 adjudication).
- Gate 0 HOLD and investigation boundaries: CR-2026Q4-031, CR-2026Q4-032 and CR-2026Q4-034 (**approved decision:** Gate 0 adjudication).
- Programme architecture, flow diagrams, sequencing and explicit exclusions in the planning pack, subject to unresolved decisions recorded here.
- Per-CR implementation-readiness classification in §4 (freeze disposition).

### Excluded

- **CR-2026Q4-029.** No formal CR is created for expense rollup. Expense rollup remains an unregistered target requiring separate adjudication (**approved decision** + **repository fact:** planning pack §1 / F4; Gate 0 register note).
- Ticket creation and ticket-register changes (**approved decision**).
- Application implementation, database/schema changes, SQL changes, deployment and production configuration changes (**approved decision**).
- Unapproved business-rule decisions or inferred defaults (**approved decision**).

---

## 3. Controlled status definitions

| Classification | Meaning |
| --- | --- |
| **B — Boundary freeze** | Freeze the known requirement and invariants. Detailed design or business rules remain open. |
| **G — Approved definition** | Definition is approved. Implementation prerequisites or evidence may still be outstanding. |
| **H — Hold / investigation** | Preserve the HOLD or investigation-only boundary. No implementation. |
| **D — Decision required** | A business or architecture decision is required before a complete implementation definition can be frozen. |
| **P — Optional / parked** | Outside the active implementation sequence unless separately authorized. |

Implementation readiness (independent of definition disposition):

| Readiness | Meaning |
| --- | --- |
| **READY** | Approved definition and prerequisites satisfied; implementation may be considered only after **separate** authorization. |
| **BLOCKED** | Dependency, decision, evidence or prerequisite remains outstanding. |
| **INVESTIGATION ONLY** | Evidence gathering only; no implementation. |
| **OPTIONAL / PARKED** | Not part of the active implementation sequence. |
| **BLOCKED — PREPARATION ONLY** | Definition approved; preparation / non-production design only; application remediation not authorized. |
| **BLOCKED — VERIFICATION PLANNING ONLY** | Verification definition approved; no production change authorized. |

**No CR in this register is READY for application implementation at freeze time.** No CR is granted implementation authorization by this register.

---

## 4. Frozen CR disposition register

Sources for titles and sequencing: planning pack catalog and §7–§8. Sources for Gate 0 status/priority: Gate 0 adjudication. Disposition letters (B/G/H/D/P) and readiness classes below are the **approved freeze decision** for this record; where the planning pack still says only “Proposed”, that pack wording remains a **repository fact** and is not silently rewritten here.

### 4.1 Foundation, identity, hire and migration

| CR | Requirement | Definition disposition | Readiness | Frozen boundary / outstanding decision | Evidence notes |
| --- | --- | --- | --- | --- | --- |
| CR-001 | Employee R2R lifecycle programme SoR | D | BLOCKED | Employment stages, transition rules and authoritative lifecycle model require approval. Architecture freeze remains **NO GO**. | **Approved:** Gate 1 / CR-001 freeze NO GO (Gate 0; planning pack). **UNRESOLVED priority:** planning pack §8 shows priority `—`. Freeze approval records a **historical / external** P0 characterization from earlier adjudication context that is **not** among Gate 0 approved priorities (030/033/035 only). Separate explicit priority decision required. Do not treat JOBID Supervisor Wizard `CR-001` docs as this R2R SoR. |
| CR-002 | Org-wide unique employee code | B | BLOCKED | One permanent sequence. Temporary candidate and shutdown codes must not consume the permanent sequence. Issuance, uniqueness and finalization criteria remain to be established. | **Repository fact:** planning pack hard rules + §8. Design before issuance. |
| CR-003 | Manual HR/Admin employee company migration | B | BLOCKED | Preserve legacy identity until approved migration. Mapping, approval, audit and reconciliation rules remain open. | **Repository fact:** planning pack §8; depends on CR-015. |
| CR-004 | Aadhaar mandatory at joining | H | BLOCKED | Mandatory Aadhaar collection is not an approved control. This H classification records the non-approval boundary; it does not mean that CR-004 is a Gate 0 HOLD. Legal/business justification, access, retention and alternative policy remain unresolved. | **Repository fact:** planning pack §8 “Not an approved control.” Disposition **H** is freeze approval of that non-approval boundary (not a Gate 0 HOLD). |
| CR-005 | Capture complete employee address | D | BLOCKED | Exact fields, validation and mandatory-field policy require definition. | **Repository fact:** planning pack §8 “Requirements only.” Field catalogue not frozen in cited sources → disposition **D**. |
| CR-006 | Date of Resignation and Date of Exit | B | BLOCKED | Define resignation and exit date semantics. Must remain consistent with CR-033 exit-history preservation. | **Repository fact:** planning pack §8; as-is exit module gap in [exit-process.md](../modules/exit-process.md). |
| CR-007 | New-company pending requisites after migration | D | BLOCKED | Requisite catalogue, ownership, completion and approval criteria remain open. | **Repository fact:** planning pack §8. Catalogue not specified → **D**. |
| CR-008 | Temporary candidate registration and temporary login code | B | BLOCKED | Temporary candidate identity remains separate from permanent employee code. Code lifecycle and login contract remain open. | **Repository fact:** planning pack §2 / §8. As-is registration: [employee-registration.md](../modules/employee-registration.md). |
| CR-009 | Offer letter generation and acceptance | B | BLOCKED | Offer generation and acceptance remain distinct requirements. Ordering relative to CR-012 is not fixed beyond documented dependencies. Template, approval and acceptance rules remain open. | **Repository fact:** planning pack F1 / §8 — order vs CR-012 configurable; Gate 0 register note. |
| CR-010 | Asset allocation on hire | P | OPTIONAL / PARKED | Optional scope. Not a mandatory hiring or finalization dependency. | **Repository fact:** planning pack §8 Optional. |
| CR-011 | CTC templates by organization, region and skill | D | BLOCKED | Calculation rules, template versions, approval and effective-date behavior require definition. | **Repository fact:** planning pack §8. Calculation rules not frozen → **D**. |
| CR-012 | Finalize temporary employee to permanent via Department and Work Order | B | BLOCKED | Permanent code only after approved finalization with required Department and WO conditions. Exact approval and finalization criteria remain open. | **Repository fact:** planning pack §2 / §8. |
| CR-014 | Temporary-code login using existing Session builder | B | BLOCKED | Reuse `ApplySessionFromEmployeeRow`. No second login pipeline and no Forms Authentication migration. Depends on CR-008 and security prerequisites. | **Repository fact:** planning pack §8; [authentication-flow.md](../architecture/authentication-flow.md). |
| CR-015 | Old/new employee identity link and history | B | BLOCKED | Preserve identity relationship and history. Must be designed before migration execution. | **Repository fact:** planning pack §7 — CR-015 precedes CR-003 use. |

### 4.2 Exit, deployment, principal and compliance

| CR | Requirement | Definition disposition | Readiness | Frozen boundary / outstanding decision | Evidence notes |
| --- | --- | --- | --- | --- | --- |
| CR-013 | F&F settlement bound to tagged Work Order validity | H | BLOCKED | No WO validity enforcement until CR-034 establishes the source, consumers and governing contract. | **Approved boundary:** Gate 0 CR-034 + planning pack §5 / §8. Enforcement not established. |
| CR-016 | Retirement stage | B | BLOCKED | Retirement remains distinct from resignation. Policy and transition criteria remain open. | **Repository fact:** planning pack §8. |
| CR-017 | Payroll/F&F enforce Work Order validity | H | BLOCKED | Enforcement is not approved. CR-034 evidence and a separate governing business rule are required. | **Approved boundary:** Gate 0 CR-034; planning pack §8. As-is payroll map: [payroll.md](../modules/payroll.md) — no WO-validity consumer claimed. |
| CR-018 | Requisition, interview and BGV into temporary profile | D | BLOCKED | Intake states, BGV outcomes, ownership and transition criteria require definition. | **Repository fact:** planning pack §8. Detailed states OPEN → **D**. |
| CR-019 | Principal employer/client master | B | BLOCKED | Principal is a separate master and must not be placed in geo `WorkCompany`. Master fields, key and ownership remain open. | **Repository fact:** planning pack §2 / F6; geo as-is: [geo-masters.md](../modules/geo-masters.md). |
| CR-020 | Principal-specific compliance packs and pending gates | D | BLOCKED | Compliance requirements, expiry, waiver and clearance rules require business definition. | **Repository fact:** planning pack §8. Rules OPEN → **D**. |
| CR-021 | Mobilize/demobilize to principal site and WO | B | BLOCKED | Deployment lifecycle must preserve history and satisfy approved prerequisites. Depends on CR-022 and relevant compliance/restriction definitions. | **Repository fact:** planning pack §7 — CR-022 precedes CR-021. |
| CR-022 | Multi-deployment history under one organization code | B | BLOCKED | One employment identity may have multiple deployments. Deployment relationship and history rules require design before CR-021. | **Repository fact:** planning pack §7 / §8. |
| CR-023 | Client rate card and billing templates | P | OPTIONAL / PARKED | Separate commercial/billing stream. Not a prerequisite for mobilization. | **Repository fact:** planning pack §8 — not a mobilize prerequisite. |
| CR-024 | Gate, safety and site-access lifecycle per deployment | D | BLOCKED | Existing employee-level pass fields do not establish a deployment-level lifecycle. Business rules and relationship to existing attendance behavior require definition. | **Repository fact:** planning pack §8; as-is employee-level only: [gate-pass.md](../modules/gate-pass.md), [safety-pass.md](../modules/safety-pass.md). |
| CR-025 | Blacklist / do-not-deploy | D | BLOCKED | Per-principal versus global scope, authority, review and reinstatement rules remain unresolved. | **Repository fact:** planning pack §8 “Per principal or global.” Scope choice OPEN → **D**. |
| CR-026 | Replacement manpower on active WO | D | BLOCKED | Replacement must be distinguished from ordinary demobilization and redeployment. Eligibility, history, authorization and WO capacity rules remain open. | **Repository fact:** planning pack F2 / §8 — replacement rules OPEN; no schema defined. |
| CR-027 | Shutdown/on-demand temporary employment track | B | BLOCKED | Separate shutdown temporary code; no permanent sequence consumption. Shutdown lifecycle, window end and conversion rules remain open. | **Repository fact:** planning pack §2 Track C / §8. |
| CR-028 | Multi-level tagging L1 · L2 · L3 Principal→Company→Dept→WO | H | BLOCKED | Tagging only. L3 path is Principal → Company → Department → Work Order. Assignment semantics for L1/L2/L3 remain unresolved. Expense rollup is excluded from this CR. | **Repository fact:** planning pack F3 OPEN assignment; CR-028 tagging only. **Conflict note (not reconciled):** `ticket-register-2026-Q4.md` still titles CR-028 as tagging **plus** expense rollup — register not modified by this freeze (Gate 0 register note). |

### 4.3 Gate 0 approved definitions and controlled investigations

| CR | Requirement | Definition disposition | Readiness | Frozen boundary / outstanding decision | Evidence notes |
| --- | --- | --- | --- | --- | --- |
| CR-030 | Employee write authorization and record-level access enforcement | G — P0 | BLOCKED | Gate 0 definition approved. Business policy adjudicated FINAL ([cr-030-business-policy-adjudication-2026-q4.md](cr-030-business-policy-adjudication-2026-q4.md)); clarifications none outstanding. Implementation still unauthorized pending architecture evidence and separate authorization. Source-level gaps do not establish a runtime exploit. | **Approved decision:** Gate 0 + business-policy record ATS-CR030-BUSINESS-POLICY-2026Q4-001. As-is: [hr.md](../modules/hr.md) (no `HR` permission code); [authorization-flow.md](../architecture/authorization-flow.md). |
| CR-031 | Registration database contract and plaintext persistence reconciliation | H — HOLD | BLOCKED | No implementation until canonical registration persistence contract, all plaintext paths and non-production validation are established. | **Approved decision:** Gate 0 HOLD. Priority **Unassigned** — do not infer. |
| CR-032 | LoginID generation and uniqueness protection | H — HOLD | BLOCKED | No implementation or schema change until fresh database duplicate/index/constraint evidence is obtained and any schema change separately approved. | **Approved decision:** Gate 0 HOLD. Priority **Unassigned** — do not infer. |
| CR-033 | Preserve employee exit history during ordinary updates | G — P1 | BLOCKED — PREPARATION ONLY | Definition approved. Ordinary updates must not clear historical exit values. Explicit Permanent exit behavior must remain. Preparation and non-production test design only until implementation is separately authorized. | **Approved decision:** Gate 0. Application remediation **not** authorized. |
| CR-034 | Work Order validity, header/detail relationship and downstream consumers | H — INVESTIGATION ONLY | INVESTIGATION ONLY | Verify WO-detail validity fields, FK/orphan state and actual consumers, including external payroll consumers. Do not add validity columns to WO header or enforce payroll/F&F rules by assumption. | **Approved decision:** Gate 0. Blocks CR-013 / CR-017 enforcement decisions. Priority **Unassigned**. |
| CR-035 | Machine-key exposure and deployment configuration verification | G — P1 | BLOCKED — VERIFICATION PLANNING ONLY | Approved verification definition. Deployed configuration and exposure status remain unknown. No production key rotation or deployment change without evidence and separate authorization. | **Approved decision:** Gate 0. Production rotation **not** authorized. |

### 4.4 Explicit catalogue exclusion

| ID | Status | Note |
| --- | --- | --- |
| CR-029 | **Excluded — not a formal CR** | Expense rollup remains an unregistered target (planning pack F4). Separate ChatGPT adjudication required before any CR identifier. |

---

## 5. Explicit programme architecture invariants

Mandatory constraints for every subsequent design and implementation package (**approved freeze** + **repository fact** from planning pack §2 / F6):

1. Employment and deployment are separate lifecycles.
2. Principal master is separate from the geo contractor-company hierarchy.
3. Geo hierarchy remains Country → State → Region → contractor Company → Department → Location/Worksite.
4. Deployment path is Principal → Company → Department → Work Order.
5. Permanent employee code is issued only after approved finalization or migration criteria.
6. Temporary candidate code and shutdown temporary code are separate from the permanent sequence.
7. Reuse the existing login and `ApplySessionFromEmployeeRow` mechanism. No second login pipeline and no Forms Authentication migration.
8. Preserve JOBID. No silent JOBID rewrite.
9. Legacy company behavior remains undisturbed.
10. Shared modules integrate incrementally. No big-bang rewrite.
11. WO validity enforcement for payroll/F&F remains blocked until the source and consumers are proven and the governing business rule is separately approved.
12. Expense rollup is not part of CR-028 and is not a formal CR in this baseline.

---

## 6. Frozen dependency and sequencing controls

The following ordering is mandatory for planning. It does **not** authorize implementation. (**Repository fact:** planning pack §7; **approved:** Gate 0 exit gating.)

### Foundation and identity

- CR-008 precedes temporary candidate login behavior.
- CR-014 must reuse the existing Session builder.
- CR-015 identity link/history must be designed before migration execution.
- CR-012 finalization criteria precede permanent code issuance under CR-002.
- CR-002 permanent code issuance must not consume temporary or shutdown code sequences.

### Migration

- CR-015 precedes CR-003 migration execution.
- CR-007 defines pending requisites after migration.
- Legacy identity and JOBID must be preserved unless a separately approved CR authorizes a change.

### Deployment

- CR-019 principal master precedes principal deployment use.
- CR-022 deployment history precedes CR-021 mobilization.
- CR-020, CR-024 and CR-025 rules must be defined before the relevant deployment enforcement.
- CR-026 replacement behavior remains separately blocked.
- CR-023 remains optional and is not a mobilization prerequisite.

### Exit and validity

- CR-006 and CR-016 define exit/retirement events.
- CR-033 preservation must be respected by ordinary update paths.
- CR-013 and CR-017 remain blocked pending CR-034 evidence and separate business-rule approval.

### Programme gates

- Gate 0 is **not** closed.
- Gate 1 and CR-001 architecture freeze remain **NO GO** until Gate 0 and identity/authentication prerequisites pass.
- Later programme stages cannot bypass these dependencies.

---

## 7. Implementation-readiness handover

This register is the only permitted starting point for preparing future CR-specific implementation packages.

| Readiness class | Permitted activity | Prohibited activity |
| --- | --- | --- |
| READY | Prepare an implementation proposal for separate authorization. | Implement without explicit authorization. |
| BLOCKED | Resolve named dependencies, gather evidence, prepare non-invasive design material. | Implement the blocked behavior or invent missing business rules. |
| INVESTIGATION ONLY | Read-only source/database/configuration investigation within approved access. | Change application, schema, data or production configuration. |
| OPTIONAL / PARKED | Retain scope note and await separate prioritization. | Pull into active delivery or treat as prerequisite. |
| BLOCKED — PREPARATION ONLY | Evidence, field review, consumer ID, non-production test design. | Application remediation, Build/UAT/closure claims. |
| BLOCKED — VERIFICATION PLANNING ONLY | Secure inventory planning and approved safe config planning. | Production key rotation or deployment change without separate authorization. |

At present, **no CR in this register is authorized for application implementation**.

Every future Cursor implementation handover must include:

- Exact approved CR identifier and frozen definition.
- Current behavior and evidence, including exact files/symbols or database objects.
- Explicit in-scope and out-of-scope changes.
- Dependency and caller tracing requirements.
- Preserved business, Session, authorization, lifecycle, SQL and database invariants.
- Acceptance criteria and UAT scenarios.
- Build and regression requirements.
- Explicit stop condition and escalation triggers.
- Separate implementation authorization.

Cursor must not infer missing policy, expand scope, implement P2 work or proceed through a blocked dependency.

---

## 8. Mandatory validation and acceptance gates

The existing ATS governance sequence remains mandatory:

**ChatGPT direction → Freebuff review → ChatGPT adjudication → Cursor implementation → Build → Cursor UAT → Freebuff independent post-review → ChatGPT final acceptance → Merge/Close**

For each authorized implementation:

- Implementation PASS is required.
- Build PASS is required.
- UAT PASS is required.
- Freebuff must establish Review PASS, Scope PASS and Ponytail PASS.
- ChatGPT must establish Architecture PASS, Evidence PASS and Regression PASS before final acceptance.

Compilation alone is not UAT.

Unrelated findings must be recorded, classified and parked.

---

## 9. Priority and approval integrity

The only priorities explicitly approved by the Gate 0 decision are:

- CR-030 — **P0**
- CR-033 — **P1**
- CR-035 — **P1**

Do **not** infer or assign priorities to CR-001 through CR-028 from sequencing, severity language or previous proposed classifications.

### CR-001 priority discrepancy (explicit)

| Source class | Statement |
| --- | --- |
| **Repository fact** | Planning pack §8 lists CR-001 priority as `—` (unassigned). |
| **Approved Gate 0 priorities** | Only 030 / 033 / 035 carry approved P0/P1. |
| **Historical / external** | Freeze approval notes a historical P0 characterization of CR-001 in earlier adjudication context. |
| **UNRESOLVED** | Whether CR-001 is P0 (or any priority) in the current planning baseline. Requires a **separate explicit decision**. This freeze does not assign one. |

CR-031, CR-032 and CR-034 remain unassigned priority / HOLD or investigation items as recorded. No priority is inferred.

---

## 10. Ticket, repository and deployment controls

This freeze does **not** authorize:

- Creation of iTop CR tickets.
- Modification of the ticket register.
- Commit, push or merge of documentation changes.
- Application or database implementation.
- Production configuration changes or machine-key rotation.

The corrected planning pack, Gate 0 adjudication record, operations README and this freeze record remain documentation working-tree changes until separately authorized repository action is completed.

The approved freeze decision does not change the Git source of truth or imply that working-tree documentation has been committed.

---

## 11. Change control after freeze

Any change to a frozen CR's objective, scope, business rule, dependency, acceptance criteria or priority requires explicit ChatGPT adjudication and, where appropriate, a separately approved change request.

Freebuff findings are evidence, not automatic change instructions.

Cursor may not reinterpret this register, resolve business decisions independently, or broaden implementation scope.

---

## 12. Final status

| Control | Status |
| --- | --- |
| Controlled CR Definition Baseline Freeze | **APPROVED** (governance) |
| Gate 0 | **OPEN** |
| Gate 1 / CR-001 architecture freeze | **NO GO** |
| Implementation authorization | **NOT GRANTED** |
| iTop ticket creation | **DEFERRED** |
| Ticket-register modification | **NOT AUTHORIZED** |
| Commit / push / merge | **NOT AUTHORIZED** |
| Production changes | **NOT AUTHORIZED** |
| This file | **DRAFT FOR INDEPENDENT FREEBUFF REVIEW** |

The programme proceeds only through individually adjudicated readiness and authorization gates.

---

## 13. Drafting evidence limits

- Disposition letters B/G/H/D/P are the freeze approval recorded in this file; the planning pack §8 status column remains “Proposed” / “Optional” / Gate 0 statuses and was **not** rewritten by this task beyond index pointers.
- No Freebuff Gate 0 report file was present in the repository when Gate 0 adjudication was written; that limit still applies.
- UAT/Live procedure bodies are not copied here and are not treated as canonical (CR-031).
- No production machine-key exposure is claimed (CR-035).
- No runtime exploit is claimed for CR-030.
- Ticket register was not read for rewrite and was not modified.

---

**Decision authority:** ChatGPT — ATS Architecture and Scope Authority  
**Approval basis:** Explicit user approval of the controlled CR Definition Baseline Freeze  
**Record status:** Authoritative proposed repository record — local draft pending Freebuff independent review and separately authorized documentation incorporation
