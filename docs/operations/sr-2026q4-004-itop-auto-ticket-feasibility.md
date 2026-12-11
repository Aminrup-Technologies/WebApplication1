# SR-2026Q4-004 — Feasibility: iTOP auto ticket creation

**Type:** SR (assessment only)  
**Branch:** `Oct_to_Dec_2026_Support_N_Dev_Works`  
**Date:** 2026-12-11  
**Verdict:** **Feasible** technically. Implementation needs a **CR** after product/ops decisions below.

## What was asked

Assess whether ATS ERP (and/or the Q4 IR/SR/CR pipeline) can create tickets automatically in **iTop** (Combodo ITSM).

## Known instance (provided 2026-12-11)

| Item | Value |
| --- | --- |
| UI | https://support.aminruptechnologies.co.in/pages/UI.php |
| REST (inferred) | https://support.aminruptechnologies.co.in/webservices/rest.php |
| Probe | Unauthenticated REST returns `{"code":1,"message":"Error: Invalid login"}` — endpoint is **live** and auth-gated (expected) |
| Product | Combodo iTop (login page branding Verified) |
| Auth probe (2026-12-11) | Service login **`AT011`** works for REST after removing **Portal user** and granting write rights. **Do not store passwords in git.** |
| Spike create (2026-12-11) | `core/create` **UserRequest** succeeded → **`R-000324`** (id 319) for IR-2026Q4-001. Org ATS, caller Aman Chourasia. UI: `https://support.aminruptechnologies.co.in/pages/UI.php?operation=details&class=UserRequest&id=319` |
| Required for email triggers | Always set **`service_id`** + **`servicesubcategory_id`**. Peer ATS tickets use Service **`AS-Application Support`** (id 2) / Subcategory **`Application Support`** (id 2). Missing tags → notification triggers do not fire. Fixed on R-000324 via SR-2026Q4-005. |

## What exists today (repo evidence)

| Area | Today | Gap vs iTop |
| --- | --- | --- |
| ERP Helpdesk | `add_nwhelpdsk.aspx` → `HelpdeskCalls.InsertHelpDeskTicket` → `usp_InsertHelpDeskTicket` → `tbl_helpdesktickets` | Local ERP tickets only; email via Zoho SMTP |
| Agent IR/SR/CR | Markdown register `docs/operations/ticket-register-2026-Q4.md` | Not an ITSM system; no API |
| Other integrations | SMTP, MSG91 WhatsApp, Superset (`docs/integrations/README.md`) | **No** iTop / generic REST ITSM client yet |
| HTTP client pattern | `HttpClient` already used (e.g. outpunch notifications) | Can reuse for iTop REST under C# 6 / .NET 4.8 |

No iTop call sites in the repository (Verified search).

## What iTop offers

Official **REST/JSON** at:

`POST {itop-root}/webservices/rest.php?version=1.3`

Typical create:

- `operation`: `core/create`
- `class`: `UserRequest` (service request) or `Incident` (depending on iTop datamodel / extensions)
- Auth: `auth_user` + `auth_pwd`, or `auth_token` (preferred)
- Profile required: **REST Services User** (+ write/bulk write on ticket classes)
- Mandatory fields usually include `org_id`, `caller_id` (or equivalent), `title`, `description`

Docs: [iTop REST/JSON](https://www.itophub.io/wiki/page?id=latest:advancedtopics:rest_json)

## Feasibility by integration mode

| Mode | Feasibility | Notes |
| --- | --- | --- |
| **A. ERP Helpdesk → create iTop ticket** on save | **High** | Hook after successful `InsertHelpDeskTicket`; dual-write or iTop-primary. Map root1–3 / priority → iTop service / urgency. |
| **B. ERP events → auto Incident** (e.g. stuck JOB after OUT, auth failures) | **High** | Background/fire-and-forget create; needs idempotency key (e.g. JOBID + event) stored in ERP or iTop `ref`. |
| **C. Agent IR/SR/CR register → iTop** | **Medium** | Agent or CI posts to iTop when a ticket is opened; keep markdown as audit mirror or drop it later. Needs service account + network from Cursor/CI host to iTop. |
| **D. Replace ERP helpdesk with iTop UI only** | **Low–Medium** | Large UX/security CR; SSO, deep links, offline risk. Not recommended as first step. |

**Recommended first slice:** Mode **A** (helpdesk create) or **B** (one operational event), behind AppSettings feature flag. Mode **C** only if iTop is the system of record for engineering IR/SR/CR.

## Stack fit (ATS)

| Constraint | Impact |
| --- | --- |
| ASP.NET WebForms, .NET 4.8, **C# 6** | Use `HttpClient` + `JavaScriptSerializer` / `Newtonsoft` if already referenced; no modern source generators |
| Secrets | Store `iTopBaseUrl`, token/user in AppSettings / secure config — **not** in git; never hardcode like helpdesk SMTP host |
| Failure policy | Ticket create in ERP must not fail if iTop is down (queue/retry or log + ops alert) |
| TLS / network | IIS app pool must reach iTop URL (VPN/firewall) |
| Mapping | `WorkmanSL` / employee → iTop `Person` / `caller_id`; company/region → `Organization` |

## Decisions required before a CR

1. **System of record:** ERP `tbl_helpdesktickets`, iTop, or dual-write with link field (`iTop_ref`)?
2. **Ticket classes:** **Working agreement (SR-012/013):** IR/SR/CR → `UserRequest` with auto subs **52 / 53 / 54** (services **2 / 2 / 4**). Notify create→assign→reassign→pending→resolve→close. See [`itop-rest-agent-playbook.md`](itop-rest-agent-playbook.md).
3. **Triggers:** Helpdesk only? JOB orphan close? Agent register? All?
4. **Environments:** Separate iTop UAT vs LIVE; which REST account?
5. **Person sync:** Create callers on the fly vs pre-provision from `tbl_Employee_Mustertable`?
6. **Idempotency:** How to avoid duplicate tickets on double-submit / retry?

## Rough effort (once CR approved)

| Slice | Effort (order of magnitude) |
| --- | --- |
| Spike: REST create from a console/script against UAT iTop | 0.5–1 day |
| `ITopClient` helper + AppSettings + feature flag | 1–2 days |
| Helpdesk dual-write + store external id | 2–4 days |
| One auto-event (e.g. stuck OUT) + ops runbook | 1–3 days |
| Person/org mapping + UAT evidence pack | 2–5 days |

## Risks

- Mandatory iTop fields / catalog mismatch → create failures until datamodel aligned  
- REST user over-privileged  
- Silent failure if exceptions swallowed (helpdesk already swallows insert errors)  
- Dual-write drift without sync of status updates (create-only is safer for v1)

## Recommendation

1. **Yes — proceed to a short spike** against your iTop UAT (`core/create` `UserRequest`) with a REST token.  
2. Open a **CR** only after answers to the six decisions above.  
3. Do **not** build production wiring in this SR.

## Related

- **Agent REST playbook (create/assign/close):** [`itop-rest-agent-playbook.md`](itop-rest-agent-playbook.md) (SR-2026Q4-008)  
- `docs/modules/helpdesk.md`  
- `docs/integrations/README.md`  
- Q4 register: `docs/operations/ticket-register-2026-Q4.md`
