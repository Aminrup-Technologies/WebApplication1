# ATS work tracker (Kanban)

Rendered on GitHub from branch **`Jan_to_Mar_2027_Support_N_Dev_Works`**. Open this file in the GitHub blob viewer (not the raw view) so tables render.

**Living board.** Refresh this file after every ticket-register change.  
**View of:** [`ticket-register-FY26-27-Q4.md`](ticket-register-FY26-27-Q4.md), [`ticket-register-2026-Q4.md`](ticket-register-2026-Q4.md), [`gate-0-cr-adjudication-2026-q4.md`](gate-0-cr-adjudication-2026-q4.md), [`cr-2026q4-r2r-hrms-planning-pack.md`](cr-2026q4-r2r-hrms-planning-pack.md), [`../architecture/README.md`](../architecture/README.md)  
**History snapshot:** [`ats-work-tracker-kanban-2026-Q4.md`](ats-work-tracker-kanban-2026-Q4.md) (frozen; do not use for live status)  
**Not:** a second ledger, Gate 0 closure, or implementation authorization  
**Updated:** 2027-01-02 · **Refresh:** SR-FY2627Q4-046  
**Rule:** `.cursor/rules/ats-work-tracker-kanban.mdc`  
**Default line:** `Jan_to_Mar_2027_Support_N_Dev_Works`

This board lists tickets on the current Q4 register and leftover Oct–Dec items. It does not import announcement-branch IDs that are absent from this register.

HRMS CR-001…028 stay **Proposed**. Gate 0 CR-030…035 stay **OPEN**. Implementation of those items is **NOT AUTHORIZED**.

| Column | Meaning |
| --- | --- |
| Planning | Proposed / confirmed; Gate 0 HOLD or definition without implementation grant |
| Pipeline | In progress / blocked / open evidence or PR |
| Completed | Done in a register or documentation baseline. Does **not** mean the work is merged to default unless the register says so. |

---

## Summary

| Stream | Planning | Pipeline | Completed | Runtime impl in routing |
| --- | ---: | ---: | ---: | ---: |
| Current quarter (FY26-27 Q4 register) | 0 | 5 | 54 | **1** (CR-FY2627Q4-010) |
| Leftover Oct–Dec product (CR-036) | 0 | 1 | 0 | **1** |
| A — HRMS | 28 | 1 (PR #131 docs) | 2 | **0** |
| B — ERP architecture / Gate 0 | 6 | 1 (PR #132 docs) | 10 | **0** |
| **Total cards** | **34** | **8** | **66** | **2** |

Cancelled, listed separately: **1** (`SR-2026Q4-007`).

### Pipeline now

| Status | ID | Title | Evidence |
| --- | --- | --- | --- |
| In Progress | CR-2026Q4-036 | 72h approval lock, admin unlock, and approver non-compliance audit | Oct–Dec register In Progress; later UAT/LIVE steps are on the FY26-27 Q4 register |
| Blocked | SR-FY2627Q4-010 | Check passwords and deploy CR-036 to UAT | Register Blocked; UAT dump 401; this workstation cannot reach `atserp_uat` |
| Blocked | SR-FY2627Q4-012 | Retry UAT deploy after username change to administrator | Register Blocked; dump succeeded; UAT SQL still unreachable |
| Blocked | SR-FY2627Q4-029 | Localhost test scorecard JOB360 link on LIVE DB | Register Blocked; login page HTTP 200; Admin session still needed |
| In Progress | IR-FY2627Q4-001 | Restore J1 scorecard visibility after user name change | Register In Progress; LIVE `ats_erp` data restore; re-login required |
| Blocked | SR-FY2627Q4-043 | Deploy Q4 working line ERP to UAT | Register Blocked; code published; UAT secrets still empty |
| Pipeline | PR #131 | Hire-to-retire / Gate 0 docs pack | Draft PR still open. Docs only; not HRMS implementation |
| Pipeline | PR #132 | Authorization governance checkpoint | Draft PR still open. Docs only; Gate 0 stays OPEN |

---

# Current quarter — Operations / Q4 line and deploy

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Completed | CR-2026Q4-037 | Create FY26-27 Q4 line Jan–Mar 2027 | Register Done; iTop R-000413 resolved |
| Completed | SR-FY2627Q4-002 | Advise if shared publish profiles can drive deploy | Register Done; read-only |
| Completed | SR-FY2627Q4-004 | Inspect shared atswork.co.in.publishsettings | Register Done; read-only |
| Completed | SR-FY2627Q4-005 | Inspect shared atsuat.aminruptechnologies.co.in.publishsettings | Register Done; read-only |
| Completed | SR-FY2627Q4-006 | Discard unused ats_live.pubxml project reference | Register Done |
| Completed | SR-FY2627Q4-007 | Advise next deployment step | Register Done; read-only |
| Completed | SR-FY2627Q4-008 | Tell where to input Web Deploy passwords | Register Done |
| Completed | SR-FY2627Q4-009 | Create local UAT/LIVE publish profile and password files | Register Done |
| Pipeline | SR-FY2627Q4-010 | Check passwords and deploy CR-036 to UAT | Register Blocked |
| Completed | SR-FY2627Q4-011 | Confirm UAT deploy target and user | Register Done; read-only |
| Pipeline | SR-FY2627Q4-012 | Retry UAT deploy after username change to administrator | Register Blocked |
| Completed | SR-FY2627Q4-013 | Record UAT CR-036 SQL apply and publish UAT ERP | Register Done |
| Completed | SR-FY2627Q4-014 | Guide ATS_Aminrup UAT service deploy | Register Done; guide only |
| Completed | SR-FY2627Q4-015 | Interpret ATS_Aminrup InstallUtil reinstall output | Register Done; read-only |
| Completed | SR-FY2627Q4-016 | Read ATS_Aminrup service logs after reinstall | Register Done; read-only |
| Completed | SR-FY2627Q4-017 | Verify CR-036 lock evidence on LIVE ats_erp | Register Done |
| Completed | SR-FY2627Q4-018 | Publish CR-036 ERP to LIVE atswork.co.in | Register Done |
| Completed | SR-FY2627Q4-034 | Commit and merge current work to Q4 working line | Register Done; merge `383ef26` |
| Completed | SR-FY2627Q4-035 | Stop IIS, confirm Q4 merge, deploy ERP to LIVE | Register Done; `b28f1a1` |
| Completed | SR-FY2627Q4-037 | Commit CR-006 and merge latest commits to Q4 working line | Register Done; merge `0c63993` |
| Completed | SR-FY2627Q4-042 | Sync Q4 working line with origin | Register Done; `origin` `a2ac851`; prompter declined iTop |
| Pipeline | SR-FY2627Q4-043 | Deploy Q4 working line ERP to UAT | Register Blocked; code on UAT; secrets restore pending |
| Completed | SR-FY2627Q4-044 | Keep UAT connections.config on atserp_uat | Register Done; UAT catalog `atserp_uat`; prompter declined iTop |
| Completed | SR-FY2627Q4-045 | Commit UAT catalog rule and sync Q4 line with origin | Register Done; `origin` `f388a1d` |
| Completed | SR-FY2627Q4-046 | Commit SR-045 register and Kanban notes | Register Done; docs only; not pushed |

---

# Current quarter — Operations / iTop

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Completed | SR-FY2627Q4-001 | Assign iTop R-000413 | Register Done; R-000413 |
| Completed | SR-FY2627Q4-003 | Record prompter waiver: no iTop tickets | Register Done |
| Completed | SR-FY2627Q4-026 | Create and assign iTop for scorecard JOB360 link | Register Done; R-000414 |
| Completed | SR-FY2627Q4-031 | Resolve iTop R-000413 | Register Done; resolved; not closed |
| Completed | SR-FY2627Q4-038 | Create and assign iTop for CR-FY2627Q4-010 | Register Done; R-000423 assigned |
| Completed | SR-FY2627Q4-039 | Create and assign iTop for IR-FY2627Q4-005 | Register Done; R-000424 assigned |

---

# Current quarter — Documentation / rule book

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Completed | SR-FY2627Q4-027 | Add localhost UAT/LIVE test gate before commit and merge | Register Done |
| Completed | SR-FY2627Q4-028 | Confirm feature branch after ticket type is finalized | Register Done; read-only |
| Completed | SR-FY2627Q4-040 | Ask to create iTop after planning finalization and after task delivery | Register Done; merged via `4a6d5cd`; prompter declined iTop |
| Completed | SR-FY2627Q4-041 | Place always-on Cursor rule books on the Q4 line | Register Done; merge `4a6d5cd`; post-commit gap rule always-on; prompter declined iTop |

---

# Current quarter — Authorization / Switch User

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Completed | SR-FY2627Q4-019 | Confirm Switch User web.config for J1 | Register Done; read-only |
| Completed | SR-FY2627Q4-020 | Verify J1 Switch User assignment | Register Done |
| Completed | SR-FY2627Q4-021 | Grant J1 Switch User via web.config CSV | Register Done |
| Pipeline | IR-FY2627Q4-001 | Restore J1 scorecard visibility after user name change | Register In Progress; LIVE data restore |

---

# Current quarter — JOBID / attendance

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Pipeline | CR-2026Q4-036 | 72h approval lock, admin unlock, and approver non-compliance audit | Oct–Dec register In Progress |
| Completed | SR-FY2627Q4-022 | Explain Admin unlock steps and audit trail | Register Done; read-only |
| Completed | SR-FY2627Q4-023 | Advise JOB360 hyperlink from Blocked JOBID list | Register Done; read-only |
| Completed | SR-FY2627Q4-024 | Confirm scorecard JOB360 hyperlink target page | Register Done; read-only |
| Completed | SR-FY2627Q4-025 | Link scorecard audit-trail JOBID to JOB360 | Register Done; iTop R-000414 |
| Pipeline | SR-FY2627Q4-029 | Localhost test scorecard JOB360 link on LIVE DB | Register Blocked |
| Completed | IR-FY2627Q4-002 | Check missing Unblock button on JOB261226333 | Register Done; diagnose |
| Completed | SR-FY2627Q4-030 | Add Refresh button on approval scorecard | Register Done |
| Completed | CR-FY2627Q4-001 | Show JOBID date, blocked-on, and unblocked-on on scorecard | Register Done; iTop R-000415 |
| Completed | CR-FY2627Q4-002 | Add scorecard month navigation like manage_jobid_v2 | Register Done |
| Completed | SR-FY2627Q4-032 | Guide four scorecard trail rows from 07:39 lock pass | Register Done; read-only |
| Completed | SR-FY2627Q4-033 | Confirm scorecard shows the audit trail | Register Done; read-only |
| Completed | CR-FY2627Q4-003 | Add JOB360 tab with lifecycle and block/unblock grids | Register Done; iTop R-000416 |
| Completed | IR-FY2627Q4-003 | Restore parked scorecard and rule-book work after CR-003 branch cut | Register Done |
| Completed | IR-FY2627Q4-004 | Check whether JOB360 actions appear on the Logs tab | Register Done; diagnose |
| Completed | CR-FY2627Q4-004 | Write missing JOB360 action logs for the Logs tab | Register Done; iTop R-000417 |
| Completed | SR-FY2627Q4-036 | Inventory transactional pages that write JOB tables | Register Done; read-only |
| Completed | CR-FY2627Q4-005 | Append lifecycle logs from other JOB-table writers | Register Done; iTop R-000418 |
| Completed | CR-FY2627Q4-006 | Retire legacy JOB create and lifecycle pages; keep `_v2.aspx` | Register Done; iTop R-000419 |
| Completed | CR-FY2627Q4-010 | Allow HR manpower add on 30-day backdated JOBIDs without the 3-day Active IN-Punch inbox | Register Done; merge `3ee6b34`; iTop R-000423 assigned; add-manpower test after deployment |
| Completed | IR-FY2627Q4-005 | Keep JOB360 Add Manpower modal open after Lookup | Register Done; merge `384bd3d`; iTop R-000424 assigned |

---

# Stream A — HRMS management (R-000146)

**Parent:** iTop R-000146 Employee MDM · **Pack:** SR-2026Q4-025  
**Status:** CR-001…028 **Proposed**. Gate 1 / CR-001 freeze **NO GO**. Implementation **NOT AUTHORIZED**.

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-001 | R2R lifecycle SoR (new company only) | Register Proposed |
| Planning | CR-2026Q4-002 | Org-wide unique employee code | Register Proposed |
| Planning | CR-2026Q4-003 | Manual HR/Admin company migration | Register Proposed |
| Planning | CR-2026Q4-004 | Aadhaar mandatory at joining | Register Proposed |
| Planning | CR-2026Q4-005 | Complete employee address | Register Proposed |
| Planning | CR-2026Q4-006 | Date of Resignation and Date of Exit | Register Proposed |
| Planning | CR-2026Q4-007 | Pending requisites after migration | Register Proposed |
| Planning | CR-2026Q4-008 | Temporary candidate registration + temp login | Register Proposed |
| Planning | CR-2026Q4-009 | Offer letter generate + accept | Register Proposed |
| Planning | CR-2026Q4-010 | Asset allocation on hire (optional) | Register Proposed |
| Planning | CR-2026Q4-011 | CTC templates | Register Proposed |
| Planning | CR-2026Q4-012 | Finalize temp→permanent via Dept + WO | Register Proposed |
| Planning | CR-2026Q4-013 | F&F bound to tagged WO validity | Register Proposed |
| Planning | CR-2026Q4-014 | Temp-code login via existing Session builder | Register Proposed |
| Planning | CR-2026Q4-015 | Old↔new employee identity link | Register Proposed |
| Planning | CR-2026Q4-016 | Retirement stage | Register Proposed |
| Planning | CR-2026Q4-017 | Payroll/FNF enforce WO validity | Register Proposed |
| Planning | CR-2026Q4-018 | Requisition / interview / BGV into temp profile | Register Proposed |
| Planning | CR-2026Q4-019 | Principal employer / client master | Register Proposed |
| Planning | CR-2026Q4-020 | Principal-specific compliance packs | Register Proposed |
| Planning | CR-2026Q4-021 | Mobilize / demobilize to principal + WO | Register Proposed |
| Planning | CR-2026Q4-022 | Multi-deployment history | Register Proposed |
| Planning | CR-2026Q4-023 | Client rate card / billing vs CTC | Register Proposed |
| Planning | CR-2026Q4-024 | Gate/safety lifecycle per deployment | Register Proposed |
| Planning | CR-2026Q4-025 | Blacklist / do-not-deploy | Register Proposed |
| Planning | CR-2026Q4-026 | Replacement manpower on active WO | Register Proposed |
| Planning | CR-2026Q4-027 | Shutdown / on-demand temp employment | Register Proposed |
| Planning | CR-2026Q4-028 | Multi-level tagging L1/L2/L3 | Register Proposed |
| Completed | SR-2026Q4-024 | Plan child tickets under R-000146 | Register Done |
| Completed | SR-2026Q4-025 | Persist R2R/HRMS planning pack | Register Done |
| Pipeline | PR #131 | Hire-to-retire / Gate 0 docs pack | Draft PR still open. Docs only |

---

# Stream B — ERP architecture (parallel)

## B.1 Nine architecture hub topics

| # | Column | ID | Feature | Evidence |
| ---: | --- | --- | --- | --- |
| 1 | Completed | ARCH-01 | Authentication flow | `docs/architecture/authentication-flow.md` |
| 2 | Completed | ARCH-02 | MFA | `docs/architecture/mfa.md` |
| 3 | Completed | ARCH-03 | Session keys / architecture | `docs/architecture/session-architecture.md` |
| 4 | Completed | ARCH-04 | Authorization (`CanAccess`) | `docs/architecture/authorization-flow.md` |
| 5 | Completed | ARCH-05 | Permission overlay | `docs/architecture/permission-overlay.md` |
| 6 | Completed | ARCH-06 | Switch User | `docs/architecture/switch-user.md` |
| 7 | Completed | ARCH-07 | Impersonation lifecycle | `docs/architecture/impersonation-lifecycle.md` |
| 8 | Completed | ARCH-08 | Master pages | `docs/architecture/master-pages.md` |
| 9 | Completed | ARCH-09 | Release architecture | `docs/architecture/release-architecture.md` |

## B.2 Gate 0 architecture CRs (CR-030…035)

Gate 0 **OPEN**. Implementation **NOT AUTHORIZED**.

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Planning | CR-2026Q4-030 | Employee write / record-level access (P0) | Approved definition; implementation gated |
| Planning | CR-2026Q4-031 | Registration password / SP contract | HOLD |
| Planning | CR-2026Q4-032 | LoginID / WorkmanSL uniqueness | HOLD |
| Planning | CR-2026Q4-033 | Preserve exit history on ordinary updates (P1) | Approved definition |
| Planning | CR-2026Q4-034 | Work Order validity header vs detail | Investigation only |
| Planning | CR-2026Q4-035 | Machine-key exposure / deployment config (P1) | Verification definition |
| Completed | SR-2026Q4-033 | CR-035 / CR-031 evidence acquisition | Oct–Dec register Done as investigation |
| Pipeline | PR #132 | Authorization governance checkpoint | Draft PR still open. Docs only |

---

## Cancelled

| Column | ID | Feature | Evidence |
| --- | --- | --- | --- |
| Cancelled | SR-2026Q4-007 | Close iTop R-000324 after 10 min with notes | Oct–Dec register Cancelled |

---

## Refresh checklist

1. Current-quarter register Status for every `*-FY2627Q4-*` row and `CR-2026Q4-037`.  
2. Oct–Dec register Status for CR-001…028 and CR-036.  
3. Gate 0 file for CR-030…035.  
4. Recount header.  
5. Do not refresh the frozen Oct–Dec snapshot for live status.  
6. Do not import ticket IDs that are absent from the registers on this branch.  
7. No secrets or PII.
