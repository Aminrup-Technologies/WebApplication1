# 07 — eLMS Change History

## 2026-12-01 — eLMS Phase-1 PR #118 accepted

Repository: `Aminrup-Technologies/WebApplication1`  
PR: #118 — https://github.com/Aminrup-Technologies/WebApplication1/pull/118

Accepted remediation commit:
`cc05fc0d7955ff005c0cba99883c271c680a04af`

Merge commit:
`f9bf42c59aa8d56bd518d8276c92298af4d2a36e`

### D1 — Reflected XSS in admin message output

- Updated `lms_admin.aspx.cs` and `lms_assign.aspx.cs`.
- Encoded untrusted `Request.QueryString["msg"]` output using `Server.HtmlEncode`.
- UAT validated hostile payload rendering and normal message readability.

### D2 — Cross-course assignment-rule child mutation

- Updated `LmsStore.SaveRule`.
- Captured parent UPDATE affected-row count.
- Returned before child DELETE/INSERT when the parent row was not updated.
- Uncommitted transaction disposal rolls back the attempted operation.
- UAT validated mismatched course/rule rejection and valid same-course update.

### Validation and acceptance

- Build PASS before and after merge.
- Authenticated UAT PASS for D1, D2 and unauthenticated redirect behavior.
- Freebuff post-review: Review PASS, Scope PASS, Ponytail PASS.
- ChatGPT final acceptance: PASS.
- PR #118 merged and closed.

## 2026-12-01 — Freebuff source audit after PR #118

- Read-only source audit of the merged eLMS source.
- D1 and D2 reverified as resolved.
- N1 stored XSS in learner quiz question text identified.
- R10 client-supplied progress mode identified.
- Additional D/R/U findings recorded in `05_UAT_Findings_Register.md`.
- No build, database or browser execution was performed by Freebuff during this source audit.
- Original D/R/U register was unavailable; reconstructed labels require reconciliation if the original register is supplied.

## Documentation maintenance protocol

For every future approved implementation:
1. Update the affected functional and technical document only after source behavior is verified.
2. Update the database reference only when an approved schema change is actually implemented and reviewed.
3. Update the UAT findings register with commit, build, UAT and independent-review evidence.
4. Record decisions separately from implementation facts.
5. Do not mark production readiness complete until the formal deployment gate passes.
