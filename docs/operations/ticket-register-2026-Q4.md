# Ticket register — 2026 Q4 calendar (Oct–Dec) / FY26-27 Q3

**Branch line:** `Oct_to_Dec_2026_Support_N_Dev_Works`  
**Status:** prior quarter line. Current development line is `Jan_to_Mar_2027_Support_N_Dev_Works` with register [`ticket-register-FY26-27-Q4.md`](ticket-register-FY26-27-Q4.md). Do not open new tickets here unless the user names this Oct–Dec line.  
**Types:** **IR** (Incident Request) · **SR** (Service Request) · **CR** (Change Request)  
**Rule:** One ticket = one pipeline = one record. Do not batch unrelated small tasks.

## ID format

`{TYPE}-2026Q4-{nnn}` — e.g. `IR-2026Q4-001`, `SR-2026Q4-002`, `CR-2026Q4-003`.  
Assign the next free sequence number for that type (or next global nnn if preferred; keep IDs unique in this file).

## Register

| ID | Type | Title | Status | Branch / PR | Opened | Closed | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- |
| SR-2026Q4-001 | SR | Create always-on pre-task Cursor rule | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | `.cursor/rules/pre-task-mandatory.mdc` (`alwaysApply`) |
| SR-2026Q4-002 | SR | Require agent IR/SR/CR type suggestion | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Type table + task-start script in pre-task rule |
| SR-2026Q4-003 | SR | One-task pipeline + Q4 ticket register | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Register file + pipeline rules; ops README link |
| SR-2026Q4-004 | SR | Feasibility: iTOP auto ticket creation | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Feasible. REST create OK. IR-001 mirrored as iTop `R-000324`. |
| IR-2026Q4-001 | IR | K119 Ajay Yadav missing JOBIDs for approval | Done | `ir/001-k119-approval-inbox` · iTop **R-000324** | 2026-12-11 | 2026-12-11 | LIVE remediated; logged in iTop UserRequest R-000324. |
| IR-2026Q4-002 | IR | Auto-close after last OUT (Close & Send root cause) | Done | `ir/002-close-send-after-out` · PR #128 · iTop **R-000326** | 2026-12-11 | 2026-12-11 | Code fix shipped; iTop live REST create+assign; resolve/close after 8h (SR-010). |
| SR-2026Q4-005 | SR | Tag Service & Service Category on iTop R-000324 | Done | n/a (iTop only) | 2026-12-11 | 2026-12-11 | Set Service=`AS-Application Support`, Sub=`Application Support` on R-000324. |
| SR-2026Q4-006 | SR | Assign iTop R-000324 to Senior Developer | Done | n/a (iTop only) | 2026-12-11 | 2026-12-11 | Assigned to agent `Sr. Developer`, team `IT Support`; status Assigned. |
| SR-2026Q4-007 | SR | Close iTop R-000324 after 10 min with notes | Cancelled | n/a (iTop only) | 2026-12-11 | 2026-12-11 | 10m closer killed; ops moved live test + deferred close to IR-002 / SR-010 (8h). |
| SR-2026Q4-010 | SR | Live REST IR-002 create/assign; resolve after 8h | Done | n/a · iTop **R-000326** (id 321) | 2026-12-11 | 2026-12-12 | REST create+assign OK; deferred resolve completed via SR-022. |
| IR-2026Q4-003 | IR | iTop notification emails not triggering | Done | n/a (iTop config) · prove **R-000327** | 2026-12-11 | 2026-12-11 | Root cause: triggers omitted Context `REST/JSON`. Added to New/Assigned/Resolved/Reassign; R-000326 assign emails retriggered. |
| IR-2026Q4-004 | IR | K119 missing December JOBIDs for approval (second batch) | Done | `ir/004-k119-december-approval` · iTop **R-000333** (id 328) | 2026-12-13 | 2026-12-13 | LIVE: 7 closes + 24h shield through 2026-12-14 08:22; JOB261202130 unblocked; JOB261211045 unchanged. |
| SR-2026Q4-026 | SR | Assign iTop R-000333 to Tech Lead | Done | n/a (iTop only) · **R-000333** (id 328) | 2026-12-13 | 2026-12-13 | ev_assign team 8, agent 6 Tech Lead. Status assigned. |
| SR-2026Q4-027 | SR | Explain dual assign and reassign emails on R-000333 | Done | n/a (iTop only) · **R-000333** | 2026-12-13 | 2026-12-13 | One ev_assign entered state assigned (trigger 5) and changed agent_id (trigger 12). Four emails. No config change. |
| IR-2026Q4-005 | IR | First iTop assign also sends reassignment emails | Done | n/a (iTop config) · no iTop ticket | 2026-12-13 | 2026-12-13 | Trigger 12 filter: reassignment mail only when history shows a previous real agent. First ev_assign keeps the two assignment mails. |
| SR-2026Q4-028 | SR | Resolve iTop R-000333 after Q4 merge | Done | n/a (iTop only) · **R-000333** · PR #130 | 2026-12-13 | 2026-12-13 | ev_resolve → resolved / bug fixed. Left at resolved. |
| SR-2026Q4-011 | SR | Verify iTop email triggers; ensure reassignment | Done | n/a (iTop config) · ActionEmail **11** | 2026-12-11 | 2026-12-11 | Core triggers OK + REST/JSON. Added agent reassignment email; proved on R-000326. |
| SR-2026Q4-012 | SR | Align iTop Service/Category with IR/SR/CR | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Mapping in playbook: IR/SR→2/2; CR mirror→4/19; peers match. |
| SR-2026Q4-013 | SR | Revisit iTop catalog + notify-every-step for REST | Done | n/a (iTop) · prove **R-000328** | 2026-12-11 | 2026-12-11 | Subs IR52/SR53/CR54; pending+closed+resolve-agent emails; 15 Sent on prove. |
| SR-2026Q4-014 | SR | No auto-close; Resolved is final; Cursor rule | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Rule `.cursor/rules/itop-rest-lifecycle.mdc` + playbook; stop at resolved. |
| SR-2026Q4-015 | SR | Gate iTop create/assign/resolve on prompter + PR | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Encoded in `itop-rest-lifecycle.mdc` + pre-task + playbook. |
| SR-2026Q4-016 | SR | Commit iTop REST agent governance on Q branch | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` @ `80547fe` | 2026-12-11 | 2026-12-11 | Playbook + lifecycle rule + register committed on Q branch. |
| SR-2026Q4-017 | SR | Enrich iTop email templates per lifecycle step | Done | n/a (iTop) · prove **R-000329** | 2026-12-11 | 2026-12-11 | All step ActionEmails enriched; expansion verified. |
| SR-2026Q4-018 | SR | Move iTop REST password to gitignored local file | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | `.itop.local.env` + example; User env cleared; REST smoke OK. |
| SR-2026Q4-019 | SR | Save shareable iTop bootstrap prompt + context pack | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | `itop-workspace-bootstrap-prompt.md` + `itop-lifecycle-context-pack-2026-12-11.md`. |
| SR-2026Q4-020 | SR | Save shareable iTop setup verify prompt | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | `itop-workspace-setup-verify-prompt.md`. |
| SR-2026Q4-021 | SR | Resolve iTop R-000324 after LIVE verify | Done | n/a (iTop only) · **R-000324** | 2026-12-12 | 2026-12-12 | LIVE JOB261202130 closed state confirmed; `ev_resolve` → resolved / bug fixed. |
| SR-2026Q4-022 | SR | Resolve iTop R-000326 after repo verify | Done | n/a (iTop only) · **R-000326** · PR #128 | 2026-12-12 | 2026-12-12 | Fix `9052c0f` on ir/002; `ev_resolve` → resolved / bug fixed. |
| SR-2026Q4-023 | SR | Assess R-000319 Job & Manpower resolution readiness | Done | n/a (iTop) · **R-000319** · PR #121 | 2026-12-12 | 2026-12-12 | LIVE 8×`P` + PR #121; `ev_resolve` → resolved / bug fixed. |
| SR-2026Q4-024 | SR | Plan child tickets under iTop R-000146 Employee MDM | Done | n/a · parent **R-000146** | 2026-12-12 | 2026-12-12 | Planning complete; pack in `cr-2026q4-r2r-hrms-planning-pack.md` (SR-025). |
| SR-2026Q4-025 | SR | Persist R2R/HRMS analysis+plan into repo for agents | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-12 | 2026-12-12 | `docs/operations/cr-2026q4-r2r-hrms-planning-pack.md`. |
| CR-2026Q4-001 | CR | Employee R2R lifecycle (new company only) | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Program SoR; see planning pack. |
| CR-2026Q4-002 | CR | Org-wide unique employee code (single sequence) | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Finalize/migrate only — not temp/shutdown. |
| CR-2026Q4-003 | CR | Manual HR/Admin employee company migration | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Click-to-migrate; gradual. |
| CR-2026Q4-004 | CR | Aadhaar mandatory at employee joining | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Parent R-000146 item 1. |
| CR-2026Q4-005 | CR | Capture complete employee address on registration | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Parent R-000146 item 2. |
| CR-2026Q4-006 | CR | Record Date of Resignation and Date of Exit | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Exit stage (new company). |
| CR-2026Q4-007 | CR | New-company pending requisites after migration | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Pending until employee or HR completes. |
| CR-2026Q4-008 | CR | Temporary candidate registration + temp login code | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Temp code ≠ org sequence. |
| CR-2026Q4-009 | CR | Offer letter generate + accept (new company) | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Order vs finalize configurable (CR-012). |
| CR-2026Q4-010 | CR | Asset allocation on hire (new company, optional) | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Optional onboarding. |
| CR-2026Q4-011 | CR | CTC templates by org / region / skill metrics | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Multiple CTC formats. |
| CR-2026Q4-012 | CR | Finalize temp→permanent via Dept + Work Order | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Before/after CTC accept = Admin/HR config. |
| CR-2026Q4-013 | CR | F&F settlement bound to tagged Work Order validity | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Rule; payroll enforce = CR-017. |
| CR-2026Q4-014 | CR | Temp-code login via existing Session builder | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | No second auth pipeline. |
| CR-2026Q4-015 | CR | Old↔new employee identity link and history | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Audit/payroll continuity. |
| CR-2026Q4-016 | CR | Retirement stage (new company) | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | End-of-career. |
| CR-2026Q4-017 | CR | Payroll/FNF enforce Work Order validity | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Implements CR-013 in payroll. |
| CR-2026Q4-018 | CR | Requisition / interview / BGV into temp profile | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Pre-hire depth. |
| CR-2026Q4-019 | CR | Principal employer / client master | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Tata/Adani/… ≠ geo WorkCompany. |
| CR-2026Q4-020 | CR | Principal-specific compliance packs | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Pending gates per client. |
| CR-2026Q4-021 | CR | Mobilize / demobilize to principal + WO | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Deployment layer. |
| CR-2026Q4-022 | CR | Multi-deployment history under one org code | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Career across principals. |
| CR-2026Q4-023 | CR | Client rate card / billing vs CTC | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Bill ≠ pay. |
| CR-2026Q4-024 | CR | Gate/safety lifecycle per deployment | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Extend muster pass fields. |
| CR-2026Q4-025 | CR | Blacklist / do-not-deploy | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Per principal or global. |
| CR-2026Q4-026 | CR | Replacement manpower on active WO | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Mid-WO substitute. |
| CR-2026Q4-027 | CR | Shutdown / on-demand temporary employment | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | Track C; temp code; windowed demob. |
| CR-2026Q4-028 | CR | Multi-level tagging L1/L2/L3 + expense rollup | Proposed | TBD · iTop child of **R-000146** | 2026-12-12 | | L3=Principal→Company→Dept→WO. |
| SR-2026Q4-008 | SR | Document iTop REST create/assign/close for agents | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Playbook `docs/operations/itop-rest-agent-playbook.md` (live IDs; no secrets). |
| SR-2026Q4-009 | SR | Smoke-test iTop REST create/assign/resolve | Done | n/a (iTop only) · **R-000325** | 2026-12-11 | 2026-12-11 | REST E2E OK: create→assign(Sr. Dev)→resolve on id 320. |
| SR-2026Q4-033 | SR | Gate 0 evidence CR-035/B-06 and CR-031/B-02 | Done | read-only (no app branch) | 2026-12-13 | 2026-12-13 | Report docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md; no impl; no iTop. |
| SR-2026Q4-034 | SR | Cursor rule + Kanban work-tracker view (module/feature) | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-13 | 2026-12-13 | `.cursor/rules/ats-work-tracker-kanban.mdc` + `docs/operations/ats-work-tracker-kanban-2026-Q4.md`. View of register/Gate 0; not a second ledger. |
| SR-2026Q4-035 | SR | Populate Kanban: HRMS CR-001…028 + 9 architecture topics | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-13 | 2026-12-13 | Refresh `ats-work-tracker-kanban-2026-Q4.md` streams A/B. Docs only. |
| SR-2026Q4-036 | SR | Land Kanban on Q4 branch for GitHub document viewer | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-13 | 2026-12-13 | Cherry-pick tracker onto quarter line; README + index links. Docs only. |
| SR-2026Q4-037 | SR | Record no other ERP implementation left in Q4 routing | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-13 | 2026-12-13 | Kanban: runtime impl routing empty; leftover GitHub PRs not a third stream. |
| IR-2026Q4-006 | IR | A283 unable to view/access eLMS module | Done | `ir/006-elms-mylearning-default` · PR #133 · iTop **R-000386** (id 381) | 2026-12-17 | 2026-12-17 | My Learning default for all auth users; Admin/Assign stay LMS_ADMIN. Localhost verified; iTop assigned+resolved (bug fixed). |
| SR-2026Q4-038 | SR | Map JOBID block and unblock write paths | Done | read-only (no app branch) | 2026-12-31 | 2026-12-31 | Clarification only. Two layers: `JOBID_Status` Active/Blocked in ERP; `IsBlocked` 72h lock written by Windows service `ATS_Aminrup` (`JOBID_Blocker`). No iTop until confirmed. |
| IR-2026Q4-007 | IR | JOB360 cannot unblock 72h service-locked JOBIDs | Done | read-only diagnosis | 2026-12-31 | 2026-12-31 | Diagnosis only. Product target moved to CR-2026Q4-036. No code change. |
| CR-2026Q4-036 | CR | 72h approval lock, admin unlock, and approver non-compliance audit | In Progress | `cr/036-72h-approval-lock-audit` @ `d07c59e` · spec `docs/operations/cr-2026q4-036-72h-approval-lock-audit.md` | 2026-12-31 | | Implementation authorized 2026-12-31. LIVE `ats_erp` schema apply verified 2027-01-01. Commit `d07c59e`. Prompter: no iTop. UAT SQL apply and IIS/service deploy still pending. |
| SR-2026Q4-039 | SR | Explain LIVE CR-036 script aggregate NULL warning | Done | read-only diagnosis | 2027-01-01 | 2027-01-01 | Warning is from `MAX(tbl_attendance.LastModified)` skipping NULL punch timestamps. Script still completed. This workstation could not reach LIVE `ats_erp` to re-count stamps. No iTop. |
| SR-2026Q4-040 | SR | Record LIVE CR-036 schema apply verification | Done | read-only (prompter SSMS) | 2027-01-01 | 2027-01-01 | LIVE `ats_erp`: `ExitClosedOnLen=8`, `AuditTableId=477960779`, ExitJobs=234744, stamped=234744, unstamped=0. No iTop. |
| SR-2026Q4-041 | SR | Advise next step after LIVE CR-036 schema apply | Done | read-only | 2027-01-01 | 2027-01-01 | Next: commit/PR on `cr/036-72h-approval-lock-audit`, then deploy ERP + ATS_Aminrup together. UAT SQL apply if that catalog is used first. No iTop. |
| SR-2026Q4-042 | SR | Commit CR-036 and prepare UAT/LIVE publish packages | Done | `cr/036-72h-approval-lock-audit` @ `d07c59e` | 2027-01-01 | 2027-01-01 | Committed. Release package at `D:\PersonalRnD\AminrupWorks\ATS\ATS_Publish_CR036`. Named UAT/LIVE `.pubxml` files are listed in csproj but missing on this workstation, so IIS Web Deploy was not run. No iTop. |
| SR-2026Q4-046 | SR | Pull Cursor/repo rules for quarter-line naming | Done | read-only | 2027-01-01 | 2027-01-01 | FY26-27: Oct–Dec 2026 is Q3; Jan–Mar 2027 is Q4. Current Cursor default line is still `Oct_to_Dec_2026_Support_N_Dev_Works`. No Jan–Mar branch on origin. No iTop. |
| CR-2026Q4-037 | CR | Create FY26-27 Q4 line Jan–Mar 2027 | Done | `Jan_to_Mar_2027_Support_N_Dev_Works` · iTop **R-000413** (id 408) | 2027-01-01 | 2027-01-01 | Cut from Oct–Dec `b320d09`. Cursor default line and FY26-27 Q4 register opened. Oct–Dec kept. Prompter asked commit, push, and GitHub default. iTop created, not assigned. |

## Status values

`Proposed` · `Confirmed` · `In Progress` · `Blocked` · `Done` · `Cancelled`

## How agents update this file

1. At task start: append a row with `Proposed` or `Confirmed`, type, title, date.
2. When work starts: set `In Progress` and record branch name.
3. When finished: set `Done` (or `Cancelled`), PR link if any, one-line outcome in Notes.
4. Never reuse an ID. Never put two unrelated changes under one ticket.
