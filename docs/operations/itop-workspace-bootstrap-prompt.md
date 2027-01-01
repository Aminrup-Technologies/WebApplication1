# Shareable prompt — bootstrap iTop lifecycle in another Cursor workspace

**Ticket:** SR-2026Q4-019  
**Companion:** [`itop-lifecycle-context-pack-2026-12-11.md`](itop-lifecycle-context-pack-2026-12-11.md) (rules / policy pack)  
**Audience:** Paste into a Cursor agent chat in a *different* repo that shares the same Combodo iTop instance.  
**Fill** every `[[…]]` placeholder before sending. Do not put real passwords in this committed file.

---

Copy everything below the line into the other workspace’s agent chat:

---

```text
Set up iTop REST ticketing lifecycle for THIS workspace only (same pattern as our other ATS repos).

## Goal
1) Repo-local iTop credentials (gitignored) — never Windows User/Machine env.
2) Always-on Cursor rule for IR/SR/CR → iTop create/assign/resolve gates.
3) Optional ops playbook + ticket register so agents mirror work in iTop without spamming.

Do not invent passwords. Ask me once for values, then write them only into the gitignored file.

## 1. Secrets (this repo only)
Create at repo root:

A) `.itop.local.env.example` (committed):
```
ITOP_BASE_URL=https://support.aminruptechnologies.co.in
ITOP_AUTH_USER=
ITOP_AUTH_PWD=
# Optional:
# ITOP_AUTH_TOKEN=
```

B) `.itop.local.env` (gitignored, never commit) with THIS workspace’s account:
```
ITOP_BASE_URL=https://support.aminruptechnologies.co.in
ITOP_AUTH_USER=[[ITOP_USER e.g. AT012]]
ITOP_AUTH_PWD=[[ASK_ME]]
```

C) Add to `.gitignore`:
```
.itop.local.env
```

D) Smoke-test REST only after `.itop.local.env` exists:
POST `{ITOP_BASE_URL}/webservices/rest.php`
form: version=1.3, auth_user, auth_pwd, json_data={"operation":"list_operations"}
Expect code 0. Do not print the password.

## 2. Cursor rule (alwaysApply)
Create `.cursor/rules/itop-rest-lifecycle.mdc` with this policy:

### Auth
- Load only from repo-root `.itop.local.env` (template `.itop.local.env.example`).
- Keys: ITOP_BASE_URL, ITOP_AUTH_USER, ITOP_AUTH_PWD (optional ITOP_AUTH_TOKEN).
- Never store password in Windows User/Machine env.
- Never commit `.itop.local.env`.

### Map every task IR / SR / CR → iTop tags (this Combodo instance)
| Type | When | service_id | servicesubcategory_id |
| IR | Broken vs intended | 2 | 52 |
| SR | Support/docs/config/ops | 2 | 53 |
| CR | Design/schema/workflow change | 4 | 54 |

Defaults for ATS ERP work (override if this product uses another org):
- org_id = [[ORG_ID default 6 ATS]]
- caller_id = [[CALLER_ID default 7]]
- team_id = 8 (IT Support)
- agent_id on assign = [[AGENT_ID default 13 Sr. Developer]] (CR may use 6 Tech Lead)

Always set service_id + servicesubcategory_id on create so email triggers fire.
Triggers must include Context REST/JSON (already configured on this iTop).

### Gated actions (prompter-driven — do not spam iTop)
| Step | When allowed | REST |
| Create | Only after I confirm the proposed ticket (type + title) | core/create UserRequest |
| Assign | When work starts on that ticket | ev_assign team 8 + agent |
| Resolve | When that ticket is committed and merged, or I say resolve | ev_resolve + HTML solution |
| Close | NEVER auto. No ev_close unless I explicitly ask in that turn | — |

### Task-start script
1. Propose: `Ticket: {ID} · Type: IR|SR|CR · Title: … — <one-line reason>`
2. Record in a local ticket register (create `docs/operations/ticket-register.md` if missing).
3. Wait for my confirmation before iTop create.
4. After create, write iTop `ref`/id into the register Notes.
5. One local ticket ↔ one iTop UserRequest; do not reuse IDs.

### Hard stops
- No create before confirmation
- Assign when work starts
- Resolve when committed and merged
- No auto-close
- Prefer core/apply_stimulus over raw status updates
- Prefer AuthorizationService / existing product rules in THIS repo; do not weaken auth “to make iTop work”

## 3. Optional docs (create if useful)
- `docs/operations/itop-rest-agent-playbook.md` — short REST helper that loads `.itop.local.env`, then Invoke-RestMethod create/assign/resolve samples (no secrets in the file).
- PowerShell load pattern:
  Read `.itop.local.env` → set process Env:ITOP_* → POST rest.php

## 4. Workspace-specific fill-ins (ask me if unknown)
- Product / repo name: [[REPO]]
- iTop user for THIS workspace: [[ITOP_USER]]
- Default org / caller / assign agent: [[ORG]] / [[CALLER]] / [[AGENT]]
- Ticket ID scheme: e.g. IR-2026Q4-nnn or repo-local IR-nnn
- Default git branch for support work: [[BRANCH]]

## 5. Deliverables checklist
- [ ] `.itop.local.env.example` committed
- [ ] `.itop.local.env` present + gitignored (secret never staged)
- [ ] `.cursor/rules/itop-rest-lifecycle.mdc` alwaysApply
- [ ] Register file stub
- [ ] list_operations smoke OK
- [ ] Summarize what you created; do NOT echo the password

Start by inspecting this repo’s existing `.cursor/rules` and `.gitignore`, then implement the missing pieces only. Ask me for ITOP_AUTH_PWD and any unknown IDs before writing `.itop.local.env`.
```

---

## How to use

1. Fill `[[ITOP_USER]]` (and org/caller/agent if the product is not ATS ERP).
2. Optionally paste the [context pack](itop-lifecycle-context-pack-2026-12-11.md) in the same turn so the agent gets full IR/SR/CR + gate policy.
3. Same iTop instance and subcategory IDs **52 / 53 / 54** stay shared; only the per-repo service account changes.
