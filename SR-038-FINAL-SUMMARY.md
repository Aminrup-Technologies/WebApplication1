# SR-038 Final Summary — Read-Only Verification Complete

**Assignment**: Perform read-only source verification of SWITCH_USER operator authorization, target eligibility/scope, target configuration, and audit lifecycle. Produce 10 deliverables. Return evidence to ChatGPT for final adjudication.

**Authority**: BR-SWITCH-USER-01 and BR-SWITCH-USER-02 as adjudicated by ChatGPT from SR-037A.

**Restrictions**: Read-only only. No source/code/config/db modifications. Preserve all worktree changes.

---

## HEAD & Branch
- **HEAD**: `f6ab5c4` — `docs(ATS): persist CR-030 business decision closure register`
- **Branch**: `Oct_to_Dec_2026_Support_N_Dev_Works`

---

## Worktree Status (before/after review)
| State | Files |
|-------|-------|
| **Before** | `M docs/operations/ticket-register-2026-Q4.md` (pre-existing)<br>Untracked: SR-036, SR-037, SR-037A, SR-038 reports, docs/hrms/, docs/operations/gate0-evidence-*.md |
| **After** | **Identical** — no source files modified. Pre-existing `ticket-register-2026-Q4.md` change preserved. |

---

## Deliverables Produced

All 10 deliverables are in `SR-038-SWITCH_USER-Final-Remediation-Boundary-and-Audit-Verification-Report.md`:

1. ✅ Exact HEAD and branch
2. ✅ Worktree status before and after review
3. ✅ Exact source file paths, method names and line references (32+ entries)
4. ✅ Relevant code excerpts and caller traces
5. ✅ Corrected operator and target truth tables (2 tables)
6. ✅ Findings classified P0/P1/P2 (6 findings: 1 P0, 3 P1, 2 P2)
7. ✅ Smallest safe remediation proposal for each P1 (3 proposals)
8. ✅ Files and symbols that would be modified if separately authorized (5 files)
9. ✅ Build/UAT regression scenarios (5 scenarios)
10. ✅ Explicit verdicts for all 5 categories

---

## Key Findings — Verdicts

| Category | Verdict | BR Rule |
|----------|---------|---------|
| **Operator authorization** | **PASS** | BR-SWITCH-USER-01: `SwitchUserAuthorizedUsers` CSV is the primary gate; Admin not a substitute |
| **Target eligibility** | **FAIL** | BR-SWITCH-USER-02: Code restricts to Active only — SQL `WorkStatus='Active'` filter + `IsActive(row)` checks exclude Inactive |
| **Target scope** | **PASS** (empty/"*") | `SwitchUserAuthorizedTargets=""` → organization-wide access; restrictive CSVs narrow to listed WorkmanSLs |
| **Configuration compatibility** | **PASS** | `SwitchUserAuthorizedUsers=J8` is the primary gate; `SwitchUserAuthorizedTargets=""` consistent |
| **Audit attribution** | **PASS** (with conditions) | Original identities attributable during impersonation via 6 `Original*` keys; lost after `ClearOriginalIdentity`; `GetLogoutPresenceIdentity` reads originals before session clear |

---

## P1 Remediation Proposals (smallest safe)

| P1 | Proposal |
|----|----------|
| **P1.1**: `CanImpersonate` not called in enforcement path | Add `ImpersonationAudit.CanImpersonate(session)` check to `CanAccess(SWITCH_USER)` for invariant consistency |
| **P1.2**: `IsActive(row)` excludes Inactive targets (BR-SWITCH-USER-02 mismatch) | Remove `IsActive(row)` checks from `SwitchToUser` + `ReturnToOriginal`; change SQL `WorkStatus='Active'` to `WorkStatus IN ('Active','Inactive')` in `SearchActiveEmployeesForSwitch` |
| **P1.3**: `IsTargetWorkmanAuthorized` fallback to `SwitchUserAuthorizedUsers` | Make method exclusively check `SwitchUserAuthorizedTargets` + `AllowsAnySwitchTarget()` — remove fallback to operator allowlist CSV |

---

## Files Inspected (all required + additional)

| File | Key Methods |
|------|------------|
| `AuthorizationService.cs` | `DescribeSwitchUser` L412-464, `CanAccess` L218-248, `IsWorkmanOnConfigAllowlist` L353-360 |
| `PermissionRepository.cs` | `TryGetSource` L38, `LoadSnapshot` L86-116, `QuerySnapshot` L137-181 |
| `ImpersonationAudit.cs` | `CanImpersonate` L30-42, `AllowsAnySwitchTarget` L58-59, `IsTargetWorkmanAuthorized` L61-67, `CaptureOriginalIdentity` L86-95, `GetLogoutPresenceIdentity` L128-142, `ClearOriginalIdentity` L112-121 |
| `SwitchUser.aspx.cs` | `SwitchToUser` L167-278 (incl. `IsActive` L328), `ReturnToOriginal` L236-285, `btn_search_click` L22-38 |
| `Login.aspx.cs` | `SearchActiveEmployeesForSwitch` L160-225 (SQL `WorkStatus='Active'` filter), `FetchEmployeeRowByLoginId` L147-167, `ApplySessionFromEmployeeRow` L306-337 |
| `webmaster.Master.cs` | `btn_lgout_click` L211-253, `LogoutUser` L236-247, `GetLogoutPresenceIdentity` L218-227 |
| `Web.config.example` | `SwitchUserAuthorizedUsers=J8`, `SwitchUserAuthorizedTargets=""` |
| `docs/architecture/authorization-flow.md` | Dual-path documentation (superseded by BR-SWITCH-USER-01) |
| `docs/operations/gate-0-cr-adjudication-2026-q4.md` | Gate 0 OPEN, CR-030 through CR-035 remain |

---

## No Source/Config/DB Changes Made

**All 8 required source files inspected plus 2 additional.** Zero modifications to repository files. Pre-existing worktree changes preserved. Report generated read-only.

---

**Report**: `SR-038-SWITCH_USER-Final-Remediation-Boundary-and-Audit-Verification-Report.md`

**Ready for ChatGPT adjudication** on final verdicts and governance step.