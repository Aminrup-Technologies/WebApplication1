# Ticket register — 2026 Q4 (Oct–Dec)

**Branch line:** `Oct_to_Dec_2026_Support_N_Dev_Works`  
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
| SR-2026Q4-010 | SR | Live REST IR-002 create/assign; resolve after 8h | In Progress | n/a · iTop **R-000326** (id 321) | 2026-12-11 | | REST create+assign OK; deferred **resolve only** (no auto-close per SR-014). |
| IR-2026Q4-003 | IR | iTop notification emails not triggering | Done | n/a (iTop config) · prove **R-000327** | 2026-12-11 | 2026-12-11 | Root cause: triggers omitted Context `REST/JSON`. Added to New/Assigned/Resolved/Reassign; R-000326 assign emails retriggered. |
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
| SR-2026Q4-008 | SR | Document iTop REST create/assign/close for agents | Done | `Oct_to_Dec_2026_Support_N_Dev_Works` | 2026-12-11 | 2026-12-11 | Playbook `docs/operations/itop-rest-agent-playbook.md` (live IDs; no secrets). |
| SR-2026Q4-009 | SR | Smoke-test iTop REST create/assign/resolve | Done | n/a (iTop only) · **R-000325** | 2026-12-11 | 2026-12-11 | REST E2E OK: create→assign(Sr. Dev)→resolve on id 320. |

## Status values

`Proposed` · `Confirmed` · `In Progress` · `Blocked` · `Done` · `Cancelled`

## How agents update this file

1. At task start: append a row with `Proposed` or `Confirmed`, type, title, date.
2. When work starts: set `In Progress` and record branch name.
3. When finished: set `Done` (or `Cancelled`), PR link if any, one-line outcome in Notes.
4. Never reuse an ID. Never put two unrelated changes under one ticket.
