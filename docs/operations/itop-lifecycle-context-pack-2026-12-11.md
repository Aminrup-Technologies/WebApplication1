# iTop + Cursor agent lifecycle — context pack (2026-12-11)

**Ticket:** SR-2026Q4-019  
**Companion:** [`itop-workspace-bootstrap-prompt.md`](itop-workspace-bootstrap-prompt.md) (setup prompt for a new workspace)  
**Audience:** Paste into another Cursor workspace for policy/context, or keep as SoR for what we locked in on 2026-12-11.  
**Portable** across repos that share the same Combodo iTop instance.  
**Workspace-specific:** `ITOP_AUTH_USER` / password live only in that repo’s gitignored `.itop.local.env`.

---

Copy everything below the line into another workspace’s agent chat when you need the full rule pack (not only bootstrap):

---

```text
# iTop + Cursor agent lifecycle — context pack (2026-12-11)
# Portable across workspaces sharing the same Combodo iTop instance.
# Workspace-specific: ITOP_AUTH_USER in that repo’s .itop.local.env only.

## Instance
- Base: https://support.aminruptechnologies.co.in
- REST: POST /webservices/rest.php · version 1.3
- Auth file (per repo, gitignored): `.itop.local.env`
  - ITOP_BASE_URL, ITOP_AUTH_USER, ITOP_AUTH_PWD
  - NEVER Windows User/Machine env (leaks to other Cursor repos)
  - NEVER commit the password file; commit only `.itop.local.env.example`
- Service account needs REST Services User (not Portal-only)

## One task → one ticket → one pipeline
- Every ask (even tiny) gets its own IR/SR/CR. Do not batch.
- Propose at start: `Ticket: {ID} · Type: IR|SR|CR · Title: … — <reason>`
- Record in a local ticket register; IDs never reused
- Prefer one ticket per branch / per PR
- Multi-item dumps: list proposed tickets, then run them one at a time

## When to use IR / SR / CR
| Type | Use when |
| IR | Broken vs intended (defect, regression, crash, wrong data, auth failure). Restore behavior; no new design. Diagnose before coding. |
| SR | Support/ops/docs/config/small non-behavior work. If scope becomes design/workflow/schema → reclassify to CR. |
| CR | Intentional product/baseline change (feature, schema/SP, workflow/states, authz model). Stop for confirmation before implement. |

## iTop catalog auto-tags (required on create)
| Type | service_id | servicesubcategory_id |
| IR | 2 AS-Application Support | 52 Incident Request (IR) |
| SR | 2 AS-Application Support | 53 Service Request (SR) |
| CR | 4 DD-Custom Development | 54 Change Request (CR) |

Always set BOTH service + subcategory or team email triggers will not fire.
Do not use junk catalog Service 33.

## Default people/org (ATS ERP; override per product workspace)
- org_id 6 ATS · caller_id 7 (typical) · team_id 8 IT Support
- Default assign agent 13 Sr. Developer · CR may use 6 Tech Lead
- Agent must be on team 8 or assign fails

## Prompter gates (do not spam iTop)
| Step | Allowed when | REST |
| Create | Only AFTER prompter confirms proposed ticket (type + title) | core/create UserRequest with mapped tags |
| Assign | Only when prompter asks (e.g. “assign to Sr. Developer”) — NOT on create by default | ev_assign (team 8 + agent) |
| Resolve | When that ticket’s commit/PR work is done, or prompter says resolve | ev_resolve + resolution_code + HTML solution |
| Close | NEVER automatic. No ev_close unless prompter explicitly asks in that turn | — |

Final automated state = **resolved**. Humans close later if needed.

### Create checklist
1. Propose ticket + register row (Proposed/Confirmed)
2. Wait for confirmation
3. Create iTop; write ref/id back to register Notes
4. Do not assign unless asked

### Resolve checklist
1. Implementation/docs for THAT ticket done
2. Commit and/or PR as agreed
3. ev_resolve with solution: register id, root cause, outcome, PR URL
4. Mark register Done; leave iTop at resolved

## Emails / notifications (instance already configured)
- Triggers include Context **REST/JSON** (Console/Portal-only Context blocks REST emails)
- Steps that notify: create, assign, reassign, pending, resolve
- Close emails exist but agents do not close by default
- Bodies were enriched (org, caller/team/agent, priority, service family/service/sub, dates, step fields)

## Hard stops
- No iTop create before confirmation
- No assign unless asked
- No auto-close
- One local ticket ↔ one iTop UserRequest
- Prefer core/apply_stimulus over raw status core/update
- Do not store secrets in committed docs, rules, or chat-committed files

## Suggested alwaysApply Cursor rules in each workspace
1) `itop-rest-lifecycle.mdc` — auth file + tags + gates above
2) `pre-task-mandatory.mdc` (portable core) — one task/one ticket; IR/SR/CR definitions; task-start script; iTop gates pointer
   (Omit product-specific hard constraints like C# 6 / AuthorizationService unless that repo needs them.)

## Proven smoke refs (same iTop; informational)
- REST E2E create→assign→resolve: R-000325
- Email enrichment prove: R-000329
```

---

## Notes

- The [bootstrap prompt](itop-workspace-bootstrap-prompt.md) is enough to *create* files; this pack adds IR/SR/CR definitions, one-ticket pipeline, resolve-only policy, email/REST-JSON, solution contents, and hard stops.
- Product-only constraints (C# 6, AuthorizationService, JOBID CR rule) stay in WebApplication1 unless the other repo needs the same — see `.cursor/rules/pre-task-mandatory.mdc`.
- Normative live playbook for *this* repo: [`itop-rest-agent-playbook.md`](itop-rest-agent-playbook.md).
