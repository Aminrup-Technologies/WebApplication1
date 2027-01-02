# iTop REST playbook — Cursor Agent (create / assign / close)

**Ticket:** SR-2026Q4-008  
**Instance:** https://support.aminruptechnologies.co.in  
**REST:** `POST https://support.aminruptechnologies.co.in/webservices/rest.php`  
**API version:** `1.3`  
**Verified:** 2026-12-11 against live instance — full **create → assign → resolve** REST smoke on **`R-000325`** (id 320); prior create/assign on `R-000324`  
**Official docs:** [iTop REST/JSON](https://www.itophub.io/wiki/page?id=latest:advancedtopics:rest_json)

**Secrets (SR-2026Q4-018):** Never commit passwords or tokens. Load from **repo-root gitignored** `.itop.local.env` (copy from `.itop.local.env.example`). Keys: `ITOP_BASE_URL`, `ITOP_AUTH_USER`, `ITOP_AUTH_PWD` (or `ITOP_AUTH_TOKEN`). Do **not** use Windows User env for the password (other Cursor repos would inherit it). Service login: **`AT011`** (REST Services User; no Portal user). Tighten Admin profile after spike.

## Transport

Form body (`application/x-www-form-urlencoded`):

| Field | Value |
| --- | --- |
| `version` | `1.3` |
| `auth_user` / `auth_pwd` | service account (or `auth_token`) |
| `json_data` | JSON string of the operation |

Available operations on this instance: `core/create`, `core/update`, `core/apply_stimulus`, `core/get`, `core/delete`, `core/get_related`, `core/check_credentials`.

Always set `"comment": "…"` (audit) and `"output_fields"` you need (`id,ref,status,…`).

## Catalog IDs (this instance)

### Organizations

| id | name |
| --- | --- |
| 5 | Aminrup Technologies |
| 6 | **ATS** (default for ATS ERP IR/SR) |
| 7 | Flame-ex |
| 12 | Bulls Eye |
| 13 | Anmol Industries Limited |
| 1 | My Company/Department |

### Callers (Person) — prefer org mailbox contacts

| id | Display | email | org_id |
| --- | --- | --- | --- |
| 7 | Aman Chourasia | ats.tickets@… | 6 ATS |
| 10 | Anish Dwivedi | flameex.tickets@… | 7 |
| 17 | Debajyoti Paul | bullseye.tickets@… | 12 |
| 19 | Kaushik Majhi | …@anmolindustries.com | 13 |

### Team + agents (assign)

| id | Role | Notes |
| --- | --- | --- |
| **Team 8** | **IT Support** | Only team; `it.support@aminruptechnologies.co.in` |
| Agent **13** | **Sr. Developer** | Default agent for engineering IR/SR |
| Agent 12 | Jr. Developer | On team 8 |
| Agent 6 | Tech Lead | On team 8 |
| Agent 11 | Purnima Bhakat | On team 8 |

Agents must be linked to Team 8 (`lnkPersonToTeam`) or assign fails.

### Service families (catalog snapshot 2026-12-11)

| Family | Typical use |
| --- | --- |
| **Support Services** | Day-to-day ATS ERP tickets (IR/SR) — **default family for agents** |
| Application Maintenance | Corrective/adaptive/perfective/preventive app maintenance |
| Development & Deployment | Enhancements, new build, rollout, QA (CR-shaped work) |
| Server Management / Server Access Management | Infra / access — not default for Q4 IR/SR/CR |

**Do not use** junk catalog entry Service **33** (`NIgga1`) / sub **51**.

### Service + subcategory (required for email triggers)

**Mandatory:** set both `service_id` and `servicesubcategory_id` on create. Team “new ticket” emails use `lnkContactToService` for that service (IT Support is linked to services **2, 3, 4, 9** among others).

#### Agreed Q4 IR / SR / CR → iTop mapping (SR-2026Q4-012 / **013**)

**Auto-select for Cursor REST (preferred):** dedicated subcategories added 2026-12-11 under existing production services (no new Service families required).

| Q4 type | Meaning (register) | iTop class | Service | Subcategory (auto) | Default agent |
| --- | --- | --- | --- | --- | --- |
| **IR** | Broken vs intended | `UserRequest` | **2** AS-Application Support | **52** Incident Request (IR) (`request_type=incident`) | 13 Sr. Developer |
| **SR** | Support/ops/docs/config | `UserRequest` | **2** AS-Application Support | **53** Service Request (SR) (`request_type=service_request`) | 13 |
| **CR** (engineering mirror) | Design/schema/workflow change | `UserRequest` | **4** DD-Custom Development | **54** Change Request (CR) | 6 Tech Lead or 13 |
| **CR** (formal ITSM) | Approved change record | `Change` | — | later dual-write CR | CAB |

Legacy peer default **2 / 2** (Application Support) remains valid for manual tickets; **agents must use 52 / 53 / 54** so IR/SR/CR are distinguishable in iTop reports and filters.

Optional alternatives (only if clearly better): IR acute → service **3** / Issue Resolution **4**; IR bug-fix track → service **8** / Bug Fixes **16**; SR helpdesk-ish → service **12** / Help Desk **25**. Do **not** use junk Service **33**.

**CR rule:** Do not file product CRs as AS-Application Support. Keep markdown register + CR id as SoR until Change dual-write is approved (SR-2026Q4-004).

#### Email notifications — every lifecycle step (SR-2026Q4-013 / **017**)

All UserRequest triggers below include Context **`REST/JSON`**. Bodies enriched 2026-12-11 (org, caller/team/agent, priority/urgency, service family/service/subcategory, dates + step fields) — see [`sr-2026q4-017-itop-email-template-enrichment.md`](sr-2026q4-017-itop-email-template-enrichment.md). Prove: **R-000329**.

| Step | Trigger | Emails |
| --- | --- | --- |
| Create | Ticket - New | Caller + Team (service contacts) |
| Assign | Ticket - Assigned | Agent + Caller |
| Reassign | Ticket Reassigned (`agent_id`, only after a previous agent) | Caller + new Agent |
| Pending | Ticket - Pending (id 14) | Caller + Agent |
| Resolve | Ticket - Resolved | Caller + Team + Agent |
| Close | Ticket - Closed (id 15) | Caller + Agent — **not used by agents** (SR-2026Q4-014) |

Team “new/resolved” still requires `service_id` with `lnkContactToService` (IT Support linked on services **2** and **4**).

## Agent workflow (Q4 IR/SR/CR → iTop)

**Gated by prompter** (SR-2026Q4-015 / `.cursor/rules/itop-rest-lifecycle.mdc`):

1. **Map** IR/SR/CR from task nature → auto tags **IR→2/52**, **SR→2/53**, **CR→4/54**.  
2. After **planning finalization**, when moving to **build**, **ask** whether to create the iTop ticket. After **task delivery**, if iTop is still missing, **ask** again. **Create** only after the prompter says yes or explicitly asks to create.  
3. **Assign** (`ev_assign`, team **8**, agent **13** / Tech Lead **6**) only when the **prompter asks**.  
4. Do work; keep Q4 register in sync.  
5. **Resolve** (`ev_resolve` + `solution`) when the ticket’s **commit/PR resolution** is done. **Last agent step.**  
6. **Do not auto-close.** `ev_close` only if the prompter explicitly asks.

## 1) Create

```json
{
  "operation": "core/create",
  "comment": "Cursor agent SR-2026Q4-00x create",
  "class": "UserRequest",
  "output_fields": "id,ref,status,friendlyname",
  "fields": {
    "org_id": 6,
    "caller_id": 7,
    "title": "IR-2026Q4-00n: short title",
    "description": "<p>HTML body with JOBIDs, evidence, links…</p>",
    "origin": "phone",
    "impact": "1",
    "urgency": "4",
    "service_id": 2,
    "servicesubcategory_id": 53
  }
}
```

OQL alternatives are allowed for keys, e.g. `"org_id": "SELECT Organization WHERE name = \"ATS\""`.

**Response:** use returned numeric `key` / `fields.id` (e.g. `319`) and `ref` (e.g. `R-000324`). Store both on the Q4 register row.

## 2) Assign

From `new` → `assigned`:

```json
{
  "operation": "core/apply_stimulus",
  "comment": "Cursor agent assign to Sr. Developer",
  "class": "UserRequest",
  "key": 319,
  "stimulus": "ev_assign",
  "output_fields": "id,ref,status,team_id,agent_id",
  "fields": {
    "team_id": 8,
    "agent_id": 13
  }
}
```

Reassign (when already assigned): use UI stimulus name if present (often `ev_reassign`) with the same team/agent fields — confirm via Transitions if unsure.

## 3) Resolve

From `assigned` (or pending) → `resolved`. Peer tickets use `resolution_code` values such as `bug fixed`, `other`.

```json
{
  "operation": "core/apply_stimulus",
  "comment": "Cursor agent resolve",
  "class": "UserRequest",
  "key": 319,
  "stimulus": "ev_resolve",
  "output_fields": "id,ref,status,resolution_code",
  "fields": {
    "resolution_code": "bug fixed",
    "solution": "<p>Root cause…</p><p>Remediation…</p><p>Preventive ticket / PR…</p>"
  }
}
```

## 4) Close — **not part of the agent pipeline** (SR-2026Q4-014)

Agents **must not** call `ev_close`. Final automated state is **`resolved`**. Humans may close later in the UI if process requires it; closed-state email actions remain configured but unused by Cursor agents.

## 5) Read / verify

```json
{
  "operation": "core/get",
  "class": "UserRequest",
  "key": 319,
  "output_fields": "id,ref,status,org_id,caller_id,service_id,servicesubcategory_id,team_id,agent_id,title,solution"
}
```

## PowerShell helper (local agent)

```powershell
# Load repo-local secrets (gitignored)
Get-Content (Join-Path (git rev-parse --show-toplevel) '.itop.local.env') | ForEach-Object {
  if ($_ -match '^\s*#' -or $_ -match '^\s*$') { return }
  $k, $v = $_ -split '=', 2
  Set-Item -Path "Env:$k" -Value $v
}
$uri = ($env:ITOP_BASE_URL.TrimEnd('/') + '/webservices/rest.php')
function Invoke-Itop([string]$JsonData) {
  $body = @{
    version   = '1.3'
    auth_user = $env:ITOP_AUTH_USER
    auth_pwd  = $env:ITOP_AUTH_PWD
    json_data = $JsonData
  }
  Invoke-RestMethod -Uri $uri -Method Post -Body $body -ContentType 'application/x-www-form-urlencoded'
}
```

## Hard rules for agents

1. One Q4 register ticket ↔ one iTop UserRequest when mirroring; put iTop `ref` in Branch/PR or Notes.  
2. **Always** set Service + Subcategory or email triggers will not fire.  
3. **Always** assign team 8 + an agent on team 8 before expecting agent notifications.  
4. Do not store credentials in repo, chat logs committed to git, or playbook samples.  
5. Prefer `core/apply_stimulus` over raw status `core/update` (lifecycle + triggers).  
6. C# ERP dual-write remains a **CR** (see SR-2026Q4-004); this playbook is for **Cursor Agent / ops** use now.  
7. If REST returns profile/permission errors, fix the service account in iTop Admin — do not widen auth by disabling checks.  
8. **Trigger Context must include `REST/JSON`** (IR-2026Q4-003). New / Assigned / Resolved / Reassigned triggers were updated 2026-12-11. If emails stop again after a config change, check Configuration → Notifications → trigger **Context** (empty = all contexts; listing Console/Portal only excludes REST).  
9. **Reassignment emails** (SR-2026Q4-011, filter fixed by IR-2026Q4-005): Trigger **Ticket Reassigned** (id 12, `agent_id` / `assignment_date`) → Action **10** caller + Action **11** agent. Its OQL filter matches only when history already has an `agent_id` change whose previous value was a real agent (`oldvalue` not `0` or empty). The first `ev_assign` therefore sends only **Ticket - Assigned**. A later agent change sends only the reassignment pair.  
10. **Auto tags** (SR-2026Q4-013): IR→`2/52`, SR→`2/53`, CR→`4/54`. Pending/Closed/Resolve-agent notifies added; full path proven on **R-000328**.  
11. **No auto-close** (SR-2026Q4-014): stop at **`resolved`**; rule `.cursor/rules/itop-rest-lifecycle.mdc` (`alwaysApply`).  
12. **Prompter gates** (SR-2026Q4-015 / SR-FY2627Q4-040): ask to create after planning finalization / move to build, and after task delivery if iTop is missing; create only after yes; assign on ask; resolve on PR/commit done.

## Related

- Feasibility: [`sr-2026q4-004-itop-auto-ticket-feasibility.md`](sr-2026q4-004-itop-auto-ticket-feasibility.md)  
- Q4 register: [`ticket-register-2026-Q4.md`](ticket-register-2026-Q4.md)  
- Integrations index: [`../integrations/README.md`](../integrations/README.md)
