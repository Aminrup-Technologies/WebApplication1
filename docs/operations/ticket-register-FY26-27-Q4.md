# Ticket register — FY26-27 Q4 (Jan–Mar 2027)

**Branch line:** `Jan_to_Mar_2027_Support_N_Dev_Works`  
**Fiscal quarter:** FY26-27 Q4 = January–March 2027  
**Prior line (FY26-27 Q3 / Oct–Dec 2026):** `Oct_to_Dec_2026_Support_N_Dev_Works` · register [`ticket-register-2026-Q4.md`](ticket-register-2026-Q4.md)  
**Types:** **IR** (Incident Request) · **SR** (Service Request) · **CR** (Change Request)  
**Rule:** One ticket = one pipeline = one record. Do not batch unrelated small tasks.

## ID format

`{TYPE}-FY2627Q4-{nnn}` — e.g. `IR-FY2627Q4-001`, `SR-FY2627Q4-002`, `CR-FY2627Q4-003`.  
Assign the next free sequence number for that type (or next global nnn if preferred; keep IDs unique in this file).  
Do not reuse Oct–Dec 2026 IDs (`*-2026Q4-*`) on this line.

## Register

| ID | Type | Title | Status | Branch / PR | Opened | Closed | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- |
| CR-2026Q4-037 | CR | Create FY26-27 Q4 line Jan–Mar 2027 | Done | `Jan_to_Mar_2027_Support_N_Dev_Works` · iTop **R-000413** (id 408) | 2027-01-01 | 2027-01-01 | Cut from Oct–Dec `b320d09`. Cursor default line and this register opened. Oct–Dec kept. Prompter asked commit, push, and GitHub default. iTop created, not assigned. |

## Status values

`Proposed` · `Confirmed` · `In Progress` · `Blocked` · `Done` · `Cancelled`

## How agents update this file

1. At task start: append a row with `Proposed` or `Confirmed`, type, title, date.
2. When work starts: set `In Progress` and record branch name.
3. When finished: set `Done` (or `Cancelled`), PR link if any, one-line outcome in Notes.
4. Never reuse an ID. Never put two unrelated changes under one ticket.
