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
| IR-2026Q4-001 | IR | K119 Ajay Yadav missing JOBIDs for approval | Done | `ir/001-k119-approval-inbox` | 2026-12-11 | 2026-12-11 | LIVE close applied: JOB261202130 → Out-Punch Done/Exit/MSC4/Blocked/Pending. 113 already Approved. |
| IR-2026Q4-002 | IR | Root cause: Close & Send not completed after OUT (JOB261202130) | Done | `ir/002-close-send-after-out` · [#128](https://github.com/Aminrup-Technologies/WebApplication1/pull/128) | 2026-12-11 | 2026-12-11 | Auto-close after last OUT published; UAT/deploy verify on PR. |

## Status values

`Proposed` · `Confirmed` · `In Progress` · `Blocked` · `Done` · `Cancelled`

## How agents update this file

1. At task start: append a row with `Proposed` or `Confirmed`, type, title, date.
2. When work starts: set `In Progress` and record branch name.
3. When finished: set `Done` (or `Cancelled`), PR link if any, one-line outcome in Notes.
4. Never reuse an ID. Never put two unrelated changes under one ticket.
