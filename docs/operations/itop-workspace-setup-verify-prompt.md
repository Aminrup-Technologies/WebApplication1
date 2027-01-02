# Shareable prompt — verify iTop lifecycle setup in another Cursor workspace

**Ticket:** SR-2026Q4-020  
**Companions:**  
- [`itop-workspace-bootstrap-prompt.md`](itop-workspace-bootstrap-prompt.md) — create the setup  
- [`itop-lifecycle-context-pack-2026-12-11.md`](itop-lifecycle-context-pack-2026-12-11.md) — full policy pack  

**Audience:** Paste into a Cursor agent in another repo to **audit** whether that workspace matches the agreed iTop + ticket lifecycle setup.  
**Do not** put real passwords in this committed file. The agent must **not** print `ITOP_AUTH_PWD`.

---

Copy everything below the line into the other workspace’s agent chat:

---

```text
Audit whether THIS workspace has the same iTop REST + ticket lifecycle setup we use on ATS repos (2026-12-11 pack). Report only — do not fix unless I say “fix gaps”. Do not print passwords or full .itop.local.env contents.

## Expected checklist (pass / fail / missing / N/A)

### A. Secrets (repo-local only)
- [ ] `.itop.local.env.example` exists at repo root (committed template)
- [ ] `.itop.local.env` exists locally
- [ ] `.itop.local.env` is listed in `.gitignore` and `git check-ignore` reports it ignored
- [ ] `.itop.local.env` is NOT tracked (`git ls-files` must not list it)
- [ ] Keys present (names only): ITOP_BASE_URL, ITOP_AUTH_USER, ITOP_AUTH_PWD (optional ITOP_AUTH_TOKEN)
- [ ] ITOP_AUTH_USER is set (show username only)
- [ ] ITOP_AUTH_PWD is non-empty (report yes/no only — never echo value)
- [ ] Windows User env does NOT hold ITOP_AUTH_PWD / ITOP_AUTH_USER (should be empty so other Cursor repos do not inherit)

### B. Cursor rules (alwaysApply)
- [ ] `.cursor/rules/itop-rest-lifecycle.mdc` exists with `alwaysApply: true`
- [ ] Rule encodes auth from `.itop.local.env` only (not User env)
- [ ] Rule maps IR→2/52, SR→2/53, CR→4/54
- [ ] Rule gates: ask to create iTop after planning finalization / move to build, and after task delivery if iTop is missing; create only after the prompter says yes; assign only when asked; resolve on commit/PR done; never auto `ev_close`
- [ ] `.cursor/rules/pre-task-mandatory.mdc` (or equivalent) exists with `alwaysApply: true`
- [ ] Pre-task: one task → one ticket → one pipeline; IR/SR/CR definitions; task-start line `Ticket: {ID} · Type · Title`
- [ ] Pre-task points at iTop gates / lifecycle rule

### C. Register + docs
- [ ] Ticket register exists under `docs/operations/` (or documented path)
- [ ] Optional but preferred: short REST playbook that loads `.itop.local.env` (no secrets in file)
- [ ] Ops README (or index) links bootstrap / context / verify docs if present

### D. Live REST smoke (safe)
Only if `.itop.local.env` loads cleanly:
- Load file into process env (do not log secrets)
- POST `{ITOP_BASE_URL}/webservices/rest.php` with version=1.3 and `{"operation":"list_operations"}`
- Expect code 0
- Report success/fail and HTTP/iTop code only

### E. Behavioral rules (quote evidence from rule files)
Confirm the files explicitly say:
1. Propose ticket before work; wait for prompter confirmation before iTop create
2. Do not assign on create by default
3. Resolve with solution (register id, root cause, outcome, PR URL); leave status resolved
4. No automatic close
5. One local ticket ↔ one iTop UserRequest

## Output format
1. Summary verdict: READY | PARTIAL | NOT SET UP
2. Table of each checklist item: Pass / Fail / Missing + file path or note
3. Gaps list (ordered by severity)
4. If PARTIAL/NOT SET UP: one-line next step (“run bootstrap prompt” or “fix gaps”)
5. Do NOT create iTop tickets during this audit
6. Do NOT modify files unless I reply “fix gaps”

Start now: inspect `.gitignore`, `.itop.local.env*`, `.cursor/rules/`, and `docs/operations/`, then run the smoke test if credentials file exists.
```

---

## How to use

1. Paste into the target workspace’s Cursor chat.
2. If verdict is **NOT SET UP** / **PARTIAL**, paste [`itop-workspace-bootstrap-prompt.md`](itop-workspace-bootstrap-prompt.md) (and optionally the [context pack](itop-lifecycle-context-pack-2026-12-11.md)), or tell the agent **fix gaps**.
3. After fixes, re-run this verify prompt until verdict is **READY**.
