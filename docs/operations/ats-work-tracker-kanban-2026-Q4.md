# ATS work tracker (Kanban) — 2026 Q4

Rendered on GitHub from branch **`Oct_to_Dec_2026_Support_N_Dev_Works`**. Open this file in the GitHub blob viewer (not the raw view) so tables render.

**View of:** [`ticket-register-2026-Q4.md`](ticket-register-2026-Q4.md), [`gate-0-cr-adjudication-2026-q4.md`](gate-0-cr-adjudication-2026-q4.md), [`cr-2026q4-r2r-hrms-planning-pack.md`](cr-2026q4-r2r-hrms-planning-pack.md), [`../architecture/README.md`](../architecture/README.md)  
**Not:** a second ledger, Gate 0 closure, or implementation authorization  
**Updated:** 2026-12-13 · **Refresh:** SR-2026Q4-037  
**Rule:** `.cursor/rules/ats-work-tracker-kanban.mdc`

Two **parallel** programmes (planning / documentation only):

| Stream | What |
| --- | --- |
| **A — HRMS / hire-to-retire** | CR-001…028 under iTop R-000146 (new company). Register status **Proposed**. Gate 1 / CR-001 freeze **NO GO**. |
| **B — ERP architecture / Gate 0** | Nine architecture hub topics (documentation baseline) **plus** CR-030…035 Gate 0 items. Gate 0 **OPEN**. Implementation **NOT AUTHORIZED**. |

### ERP implementation routing

**Authorized runtime implementation in Q4 routing: none.** There is no third programme (JOBID, payroll, attendance, LMS, or other module) planned or in progress as product code on this line.

| Check | Result |
| --- | --- |
| Register `In Progress` / `Blocked` product tickets | **None** |
| JOBID / Close & Send incidents (IR-001…004) | **Done** — support closed; not an open implementation stream |
| HRMS CR-001…028 | **Proposed** only — not granted to implement |
| Gate 0 CR-030…035 | **OPEN / HOLD** — implementation **NOT AUTHORIZED** |
| Architecture ARCH-01…09 | Documentation **Present** — not a code delivery queue |

Open GitHub PRs that are **not** routed onto this board as ERP implementation: #128 (IR already Done in register), #125 / #119 (eLMS), #117 (lunch factor), #131 / #132 (docs drafts). Do not treat them as a Q4 implementation pipeline.

| Column | Meaning |
| --- | --- |
| Planning | Proposed / confirmed; Gate 0 HOLD or definition without implementation grant |
| Pipeline | In progress / blocked / open evidence or PR |
| Completed | Done (documentation or ticket). Does **not** mean product implementation shipped unless the register says so. |

---

## Summary

| Stream | Planning | Pipeline (docs/evidence only) | Completed | Runtime impl in routing |
| --- | ---: | ---: | ---: | ---: |
| A — HRMS | 28 | 1 (PR #131 docs) | 3 | **0** |
| B — ERP architecture | 6 | 2 (evidence / docs branch) | 9 | **0** |
| **Total cards** | **34** | **3** | **12** | **0** |

---

# Stream A — HRMS management (R-000146)

**Parent:** iTop R-000146 Employee MDM · **Pack:** SR-2026Q4-025  
**Bands** from the planning pack (not a new design).

### A.0 Programme / identity

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-001 | R2R lifecycle SoR (new company only) | Register Proposed; architecture freeze NO GO until Gate 0 exits |
| Planning | CR-2026Q4-002 | Org-wide unique employee code | Register Proposed; depends on CR-032 uniqueness work |
| Planning | CR-2026Q4-014 | Temp-code login via existing Session builder | Register Proposed; no second login pipeline |
| Planning | CR-2026Q4-015 | Old↔new employee identity link | Register Proposed |

### A.1 Hire / onboarding

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-004 | Aadhaar mandatory at joining | Register Proposed |
| Planning | CR-2026Q4-005 | Complete employee address | Register Proposed |
| Planning | CR-2026Q4-008 | Temporary candidate registration + temp login | Register Proposed |
| Planning | CR-2026Q4-009 | Offer letter generate + accept | Register Proposed |
| Planning | CR-2026Q4-010 | Asset allocation on hire (optional) | Register Proposed |
| Planning | CR-2026Q4-011 | CTC templates | Register Proposed |
| Planning | CR-2026Q4-012 | Finalize temp→permanent via Dept + WO | Register Proposed |
| Planning | CR-2026Q4-018 | Requisition / interview / BGV into temp profile | Register Proposed |

### A.2 Migrate

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-003 | Manual HR/Admin company migration | Register Proposed |
| Planning | CR-2026Q4-007 | Pending requisites after migration | Register Proposed |

### A.3 Principal / deployment

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-019 | Principal employer / client master | Register Proposed |
| Planning | CR-2026Q4-020 | Principal-specific compliance packs | Register Proposed |
| Planning | CR-2026Q4-021 | Mobilize / demobilize to principal + WO | Register Proposed |
| Planning | CR-2026Q4-022 | Multi-deployment history | Register Proposed |
| Planning | CR-2026Q4-023 | Client rate card / billing vs CTC | Register Proposed |
| Planning | CR-2026Q4-024 | Gate/safety lifecycle per deployment | Register Proposed |
| Planning | CR-2026Q4-025 | Blacklist / do-not-deploy | Register Proposed |
| Planning | CR-2026Q4-026 | Replacement manpower on active WO | Register Proposed |

### A.4 Exit / payroll bind / shutdown / tagging

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-006 | Date of Resignation and Date of Exit | Register Proposed; related Gate 0 CR-033 |
| Planning | CR-2026Q4-013 | F&F bound to tagged WO validity | Register Proposed; waits on CR-034 |
| Planning | CR-2026Q4-016 | Retirement stage | Register Proposed |
| Planning | CR-2026Q4-017 | Payroll/FNF enforce WO validity | Register Proposed; waits on CR-034 |
| Planning | CR-2026Q4-027 | Shutdown / on-demand temp employment | Register Proposed |
| Planning | CR-2026Q4-028 | Multi-level tagging L1/L2/L3 | Register Proposed; pack says tagging only (rollup unnumbered) |

### A.5 HRMS documentation / ops (register)

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Completed | SR-2026Q4-024 | Plan child tickets under R-000146 | Register Done |
| Completed | SR-2026Q4-025 | Persist R2R/HRMS planning pack | Register Done · `cr-2026q4-r2r-hrms-planning-pack.md` |
| Pipeline | PR #131 | Hire-to-retire AS-IS/TO-BE docs pack | Draft PR; 5 files under `docs/hrms/hire-to-retire/` |
| Completed | SR-2026Q4-033 | Gate 0 evidence (includes CR-031 paths) | Register Done; investigation only |

---

# Stream B — ERP architecture (parallel)

## B.1 Nine architecture hub topics

These are the nine topics on [`docs/architecture/README.md`](../architecture/README.md). Index status is **Present** (documentation baseline). That is **not** product-feature Done for Gate 0 CRs.

| # | Column | ID | Feature | Evidence |
| ---: | --- | --- | --- | --- |
| 1 | Completed | ARCH-01 | Authentication flow | `docs/architecture/authentication-flow.md` · index ✅ |
| 2 | Completed | ARCH-02 | MFA | `docs/architecture/mfa.md` · index ✅ |
| 3 | Completed | ARCH-03 | Session keys / architecture | `docs/architecture/session-architecture.md` · index ✅ |
| 4 | Completed | ARCH-04 | Authorization (`CanAccess`) | `docs/architecture/authorization-flow.md` · index ✅ |
| 5 | Completed | ARCH-05 | Permission overlay | `docs/architecture/permission-overlay.md` · index ✅ |
| 6 | Completed | ARCH-06 | Switch User | `docs/architecture/switch-user.md` · index ✅ |
| 7 | Completed | ARCH-07 | Impersonation lifecycle | `docs/architecture/impersonation-lifecycle.md` · index ✅ |
| 8 | Completed | ARCH-08 | Master pages | `docs/architecture/master-pages.md` · index ✅ |
| 9 | Completed | ARCH-09 | Release architecture | `docs/architecture/release-architecture.md` · index ✅ |

`ARCH-01`…`ARCH-09` are **tracker labels only** (not IR/SR/CR IDs).

## B.2 Gate 0 architecture CRs (CR-030…035)

Not ticket-register rows. Status from Gate 0 adjudication.

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-030 | Employee write / record-level access (P0) | Approved definition; implementation gated; policy FINAL |
| Planning | CR-2026Q4-031 | Registration password / SP contract | HOLD; later evidence pack + hash-only **business** decision (docs); implementation not authorized |
| Planning | CR-2026Q4-032 | LoginID / WorkmanSL uniqueness | HOLD; WorkmanSL target **business** decision (docs); no unique index |
| Planning | CR-2026Q4-033 | Preserve exit history on ordinary updates (P1) | Approved definition; remediation **preparation** only |
| Planning | CR-2026Q4-034 | Work Order validity header vs detail | Investigation only |
| Planning | CR-2026Q4-035 | Machine-key exposure / deployment config (P1) | Verification definition; no production rotation |
| Pipeline | SR-2026Q4-033 | CR-035 / CR-031 evidence acquisition | Register Done as investigation; B-02/B-06 still OPEN on Gate 0 |
| Pipeline | docs branch | Authorization governance checkpoint | `docs/ats-authorization-governance-checkpoint` · docs only |

---

## Cross-stream dependencies (do not implement)

| HRMS item | Blocks / waits on architecture |
| --- | --- |
| CR-001 freeze | All Gate 0 exit rows (CR-030…035) |
| CR-002 unique org code | CR-032 uniqueness investigation |
| CR-014 temp login | Existing Session builder (ARCH-03); no second pipeline |
| CR-006 / exit fields | CR-033 |
| CR-013 / CR-017 WO validity in payroll | CR-034 |
| Registration / passwords | CR-031 |

---

## Refresh checklist

1. Register Status for CR-001…028 and SRs.  
2. Gate 0 file for CR-030…035 (do not treat HOLD as Closed).  
3. Architecture hub: documentation Present ≠ implementation Done.  
4. Recount header.  
5. No secrets or PII.
