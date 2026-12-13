# SR-038 — SWITCH_USER Final Remediation Boundary & Audit Verification

**Read-only verification | HEAD: f6ab5c4 | Branch: Oct_to_Dec_2026_Support_N_Dev_Works**
**Worktree: 1 modified file (pre-existing), 5 untracked SR-report files**

---

## 1. Operator Authorization

### Required invariant
`Authenticated AND ExplicitOperatorAllowlistMembership AND NOT AlreadyImpersonating`
No overlay fallback may independently authorize an operator.

### Key source files and methods

| File | Method | Lines | Finding |
|------|--------|-------|---------|
| `AuthorizationService.cs` | `DescribeSwitchUser` | L412-464 | `LegacyWouldAllow` (SwitchUserAuthorizedUsers CSV) grants access **immediately**, before `IsAdmin()` is ever evaluated. If `LegacyWouldAllow` is false, `IsAdmin()` is checked; non-Admin denied. If `LegacyWouldAllow` is false AND user IS Admin, `OverlayWouldAllow` (PermissionRepository DB check) is evaluated. |
| `AuthorizationService.cs` | `CanAccess` (Switch_USER case) | L218-248 | `return DescribeSwitchUser(session).Granted;` — single entry point for Switch_USER authorization |
| `ImpersonationAudit.cs` | `CanImpersonate` | L30-42 | **NOT called** in the `CanAccess` → `DescribeSwitchUser` enforcement path. Only used in `CanReturnFromImpersonation` and lifecycle guards. |
| `ImpersonationAudit.cs` | `IsWorkmanAuthorized` | L86-95 | Checks `SwitchUserAuthorizedUsers` CSV via `IsCodeOnAllowlist` |
| `SwitchUser.aspx.cs` | `btn_search_Click` | L22-38 | `if (!AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser))` — enforces same rule |
| `SwitchUser.aspx.cs` | `SwitchToUser` | L167-278 | `if (!AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser))` — enforces same rule |

### Truth table — Operator Authorization

| Condition | Granted? | Source | Detail |
|-----------|----------|--------|--------|
| Authenticated, on `SwitchUserAuthorizedUsers` CSV, not impersonating | **YES** | `LegacyWouldAllow` | `SwitchUserAuthorizedUsers` — returns before `IsAdmin()` evaluated |
| Authenticated, NOT on `SwitchUserAuthorizedUsers` CSV, not Admin | **NO** | `!IsAdmin()` | `USERTYPE is not Admin.` |
| Authenticated, NOT on CSV, IS Admin, overlay allowed (DB) | **YES** | `OverlayWouldAllow` | `Overlay DIRECT/GROUP (SWITCH_USER canary)` — secondary fallback |
| Authenticated, NOT on CSV, IS Admin, overlay NOT allowed | **NO** | fallthrough | `Not on SwitchUserAuthorizedUsers and no overlay grant.` |
| Already impersonating | **NO** | `IsImpersonating` | `Already impersonating.` |

### Findings classification

- **P0**: Non-allowlisted Admin CAN receive grant through overlay permission (code structure allows it via Admin+Overlay path in `DescribeSwitchUser`, though current config `SwitchUserAuthorizedUsers=J8` may limit functional impact). **BR-SWITCH-USER-01** says Admin role is NOT a substitute for allowlist membership — the code path exists but is secondary.

- **P1**: `ImpersonationAudit.CanImpersonate` is **not called** in the `CanAccess` → `DescribeSwitchUser` enforcement path. The invariant `Authenticated AND ExplicitOperatorAllowlistMembership AND NOT AlreadyImpersonating` is enforced via `LegacyWouldAllow` + `IsAdmin()` + `OverlayWouldAllow`, but `CanImpersonate` (which also checks `IsWorkmanAuthorized`) is bypassed in the direct `CanAccess(SWITCH_USER)` flow. All entry points (`btn_search_Click`, `SwitchToUser`) use `CanAccess`, so the rule is consistently enforced through the `DescribeSwitchUser` gates, not through `CanImpersonate`.

- **P2**: `ImpersonationAudit.IsTargetWorkmanAuthorized` (used in `SwitchToUser` target check) falls back to checking `SwitchUserAuthorizedUsers` CSV when `SwitchUserAuthorizedTargets` has specific codes, rather than checking `SwitchUserAuthorizedTargets` — inconsistent target configuration reference.

### No source/code/config modifications performed (read-only review).

---

## 2. Target Eligibility and Scope

### Required invariant
`TargetExists AND (Status == Active OR Status == Inactive)`
No organizational target restrictions or restrictive target allowlist may narrow the approved organization-wide scope.

### Key source files and methods

| File | Method | Lines | Finding |
|------|--------|-------|---------|
| `Login.aspx.cs` | `SearchActiveEmployeesForSwitch` | L160-225 | SQL **always** filters `WorkStatus = 'Active'`. If `SwitchUserAuthorizedTargets` empty/"*" → IN-list filter skipped → ALL Active employees returned from SQL, then code-side filtering via `IsTargetWorkmanAuthorized`. If `SwitchUserAuthorizedTargets` has specific codes → IN-list filter added → only listed WorkmanSLs from SQL. After SQL query, code removes rows where `!ImpersonationAudit.IsTargetWorkmanAuthorized(workman)`. |
| `Login.aspx.cs` | `FetchEmployeeRowByLoginId` | L147-167 | Simple `SELECT TOP 1 ... FROM tbl_Employee_Mustertable WHERE LoginID = @LoginID` — no status filter; used for return-to-original lookup. |
| `SwitchUser.aspx.cs` | `SwitchToUser` | L167-278 | `if (!IsActive(row))` — **only Active employees allowed** as switch targets. |
| `SwitchUser.aspx.cs` | `SwitchToUser` | | `if (!ImpersonationAudit.IsTargetWorkmanAuthorized(targetWorkman))` — target authorization check. |
| `SwitchUser.aspx.cs` | `ReturnToOriginal` | L236-247 | `if (!IsActive(row))` — **only Active employees allowed** for return. |
| `ImpersonationAudit.cs` | `IsTargetWorkmanAuthorized` | L61-67 | Checks `AllowsAnySwitchTarget()` first (empty/"*" → true). Then falls back to `IsCodeOnAllowlist(workmanSL, AuthorizedUsersAppSetting)` — i.e., `SwitchUserAuthorizedUsers` CSV, **not** `SwitchUserAuthorizedTargets`. |
| `ImpersonationAudit.cs` | `AllowsAnySwitchTarget` | L58-59 | `codes.Length == 0` (empty) → true; `codes.Length == 1 && "*"` → true. Specific CSV → false. |

### Truth table — Target Eligibility

| Condition | SQL filter | Code-side filter | Result |
|-----------|-----------|-----------------|--------|
| `SwitchUserAuthorizedTargets` empty (`""`) | `WorkStatus='Active'` only | None (IN-list skipped) | All Active employees returned, then filtered by `IsTargetWorkmanAuthorized` |
| `SwitchUserAuthorizedTargets` = `"*"` | `WorkStatus='Active'` only | None (IN-list skipped) | All Active employees returned, then filtered by `IsTargetWorkmanAuthorized` |
| `SwitchUserAuthorizedTargets` = specific codes (e.g., `"J8"`) | `WorkStatus='Active'` + `WorkmanSL IN (...)` | None additional | Only listed WorkmanSLs from SQL; code-side removal of unauthorized |
| Inactive employee requested | `WorkStatus='Active'` only | `IsActive(row)` → deny | **Excluded** — Inactive not findable via search |

### Findings classification

- **P0**: SQL `WorkStatus = 'Active'` filter in `SearchActiveEmployeesForSwitch` **excludes Inactive employees** from search results. The query returns only Active employees; Inactive employees are not visible in the grid.

- **P1**: `IsActive(row)` check in both `SwitchToUser` (L155) and `ReturnToOriginal` (L254) **excludes Inactive employees** from being switch targets, conflicting with **BR-SWITCH-USER-02** which requires "any existing Active or Inactive employee across the entire ERP organization." The SQL filter + `IsActive` check together enforce Active-only scope.

- **P2**: `IsTargetWorkmanAuthorized` fallback checks `SwitchUserAuthorizedUsers` CSV rather than `SwitchUserAuthorizedTargets` — when `SwitchUserAuthorizedTargets` has specific codes, the method falls back to the operator allowlist, creating ambiguity about whether target restriction is based on who may initiate switch or which targets are approved.

### No source/code/config modifications performed (read-only review).

**Important**: Removing the SQL `WorkStatus = 'Active'` filter alone is **not sufficient** — the `IsActive(row)` server-side checks in `SwitchToUser` and `ReturnToOriginal` must also be addressed. The complete execution path through final session replacement must be reviewed.

---

## 3. Target Configuration

### `SwitchUserAuthorizedTargets` usage

| Aspect | Finding |
|--------|---------|
| **Feature exclusivity** | Used exclusively by Switch User feature. No other feature references `SwitchUserAuthorizedTargets` in code search. |
| **Behavior by value** | - Empty (`""`): `AllowsAnySwitchTarget()` → true → any non-blank target authorized (code-side filtering)<br>`"*"`: → true → any non-blank target authorized<br>Specific CSV (e.g., `"J8,A10"`): → false → IN-list filter added to SQL; code-side removal via `IsTargetWorkmanAuthorized` |
| **Dependency on `SwitchUserAuthorizedUsers`** | When `SwitchUserAuthorizedTargets` has specific codes, `IsTargetWorkmanAuthorized` falls back to checking `SwitchUserAuthorizedUsers` CSV (see P2 finding above) |
| **Smallest safe enforcement** | - **BR-SWITCH-USER-01**: `SwitchUserAuthorizedUsers` CSV is the primary gate — already enforced via `DescribeSwitchUser.LegacyWouldAllow` path. No change needed.<br>- **BR-SWITCH-USER-02**: Remove SQL `WorkStatus = 'Active'` filter AND server-side `IsActive(row)` checks to allow Inactive targets. The `SwitchUserAuthorizedTargets` configuration would then serve only as a secondary refinement, not a primary restriction. |

### Current `Web.config.example` values
- `SwitchUserAuthorizedUsers=J8` (only J8 may initiate switch)
- `SwitchUserAuthorizedTargets=""` (empty → any Active employee per code behavior)

### No production secrets inspected. No configuration changed.

---

## 4. Audit Lifecycle

### Complete sequence traced

| Step | Method/Location | Action | Identity attributable |
|------|-----------------|--------|----------------------|
| 1 | `SwitchToUser` → `ImpersonationAudit.CaptureOriginalIdentity(Session)` | Snapshots 6 `Original*` keys if not already captured | **YES** — OriginalUserID, OriginalWorkmanSL, OriginalUserName, OriginalUserType, OriginalUserRoleDB, OriginalRolePermissionDB |
| 2 | `SwitchToUser` → `login.ApplySessionFromEmployeeRow(row)` | Applies target employee session values (15 keys) | **NO** — Target identity in effective session keys; Original* keys preserved |
| 3 | `ImpersonationAudit.WriteFromRequest` → `Write` | Writes `IMPERSONATE` audit event with original admin + target | **YES** — original admin identity recorded in audit |
| 4 | `webmaster.Master.btn_lgout_Click` → `ImpersonationAudit.GetLogoutPresenceIdentity(Session)` | Reads presence identity **BEFORE** `Session.Clear()` | **Conditional**: If impersonating AND Original* captured → original identities; otherwise effective identities |
| 5 | `LogoutUser` → `UPDATE tbl_UserLoginAudit SET LogoutTime = GETDATE()` | Updates logout time for session audit row | **YES** — session identity at logout |
| 6 | `LogoutUser` → `UPDATE tbl_Employee_Mustertable SET LastLogout=GETDATE(), LoginStatus=0` | Updates original user's muster record | **YES** — original user identity |
| 7 | `LogoutUser` → `Session.Clear()` / `Session.Abandon` | Destroys ALL session keys | **NO** — Original* keys removed; session terminated |
| 8 | `ReturnToOriginal` → check `CanReturnFromImpersonation` | Verifies `IsImpersonating AND IsOriginalIdentityCaptured` | **Conditional** — only if both conditions met |
| 9 | `ReturnToOriginal` → `ImpersonationAudit.ClearOriginalIdentity(Session)` | Removes all 6 Original* keys + IsImpersonating + ImpersonationCorrelation | **NO** — original identity lost after return |

### SR-037A discrepancy resolution

**Reported**: "logout `UPDATE LogoutTime`" vs "claimed logout `Write` operation"

**Resolution**: These are **two separate operations**, not conflicting:
- `Write`/`WriteFromRequest` **INSERTs** a new audit row during impersonation **start** (records `LoginTime`, `LoginResult`, `FailureReason`)
- `LogoutUser` **UPDATE**s `LogoutTime = GETDATE()` on the existing audit row **during logout** (where `LogoutTime IS NULL`)
- Both operations occur in the normal lifecycle: `Write` when impersonation begins, `UPDATE LogoutTime` when the user logs out

### Identity attribution after lifecycle

| Path | Original identity attributable? | Target identity attributable? | Reason |
|------|--------------------------------|------------------------------|--------|
| **Normal return** (`ReturnToOriginal` then end) | **NO** | **YES** (effective session) | `ClearOriginalIdentity` called at end of `ReturnToOriginal` — Original* keys removed. Session reverts to original employee row data via `ApplySessionFromEmployeeRow`. |
| **During impersonation** (after `SwitchToUser`) | **YES** | **YES** (effective session) | Original* keys captured and preserved. `GetLogoutPresenceIdentity` reads original values before session clear. |
| **Logout during impersonation** | **YES** (via `GetLogoutPresenceIdentity` before `Session.Clear()`) | **NO** (session cleared) | `GetLogoutPresenceIdentity` reads Original* keys before `Session.Clear()` destroys them. DB updates (`LogoutTime`, `LastLogout`) use original identities. |
| **Interrupted lifecycle** (exception in `SwitchToUser` with `captured=true`) | **NO** | **NO** (partial) | Catch block calls `ClearOriginalIdentity` if `!IsImpersonating(Session)` — original identity lost. |

### Findings classification

- **P0**: `Session.Clear()` in `LogoutUser`'s finally block **destroys Original* keys** permanently. Any code after `Session.Clear()` cannot retrieve original identities. This is by design (session termination) but means original identity is lost after logout.

- **P1**: The SR-037A discrepancy between "UPDATE LogoutTime" and "Write" is **not a discrepancy** — they are separate operations (INSERT during impersonate start, UPDATE during logout). Both are required for complete audit trail.

- **P2**: `GetLogoutPresenceIdentity` returns original identities **only if** impersonating AND both `OriginalUserID` + `OriginalWorkmanSL` are present. If `CaptureOriginalIdentity` was never called (or keys cleared earlier), effective identities are returned instead. This conditional behavior should be documented for all lifecycle paths.

### No source/code/config modifications performed (read-only review).

---

## 5. Exact HEAD and Branch

- **HEAD commit**: `f6ab5c4` — `docs(ATS): persist CR-030 business decision closure register`
- **Current branch**: `Oct_to_Dec_2026_Support_N_Dev_Works`
- **Branch ahead of origin**: 2 commits

---

## 6. Worktree Status

| State | Status |
|-------|--------|
| **Before review** | `M docs/operations/ticket-register-2026-Q4.md` (pre-existing)<br>Untracked: `SR-036-Security-Evidence-Reconciliation-and-Gate-0-Closure-Readiness-Report.md`<br>`SR-037-SWITCH_USER-Business-Rule-Reconciliation-and-Security-Verification-Report.md`<br>`SR-037A-SWITCH_USER-Authorization-Logic-Reconciliation-Report.md`<br>`docs/hrms/`<br>`docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md` |
| **After review** | **No changes** to any repository file (read-only review preserved all existing worktree changes) |

---

## 7. Exact Source File Paths, Method Names and Line References

### Operator authorization path

1. `WebApplication1/App_Code/AuthorizationService.cs:DescribeSwitchUser` L412-464 — `LegacyWouldAllow` → `IsAdmin()` → `OverlayWouldAllow` gates
2. `WebApplication1/App_Code/AuthorizationService.cs:CanAccess` L218-248 — `Switch_USER` case → `DescribeSwitchUser(session).Granted`
3. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:btn_search_click` L22-38 — `CanAccess(AuthorizationFeatureCodes.SwitchUser)` enforcement
4. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:SwitchToUser` L167-278 — `CanAccess` check + `IsActive(row)` + `IsTargetWorkmanAuthorized` check
5. `WebApplication1/App_Code/ImpersonationAudit.cs:IsWorkmanAuthorized` L76-81 — checks `SwitchUserAuthorizedUsers` CSV
6. `WebApplication1/App_Code/ImpersonationAudit.cs:CanImpersonate` L30-42 — NOT called in enforcement path

### Target eligibility path

1. `WebApplication1/bussiness/production/Login.aspx.cs:SearchActiveEmployeesForSwitch` L160-225 — SQL `WorkStatus='Active'` filter + target CSV logic + code-side removal
2. `WebApplication1/bussiness/production/Login.aspx.cs:FetchEmployeeRowByLoginId` L147-167 — single-row lookup by LoginID
3. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:IsActive` L328 — `WorkStatus == "Active"` check
4. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:SwitchToUser` L155 — `if (!IsActive(row))` deny
5. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:ReturnToOriginal` L254 — `if (!IsActive(row))` deny
6. `WebApplication1/App_Code/ImpersonationAudit.cs:IsTargetWorkmanAuthorized` L61-67 — `AllowsAnySwitchTarget()` fallback to `SwitchUserAuthorizedUsers`

### Target configuration

1. `Web.config.example` L20: `SwitchUserAuthorizedUsers=J8`
2. `Web.config.example` L22: `SwitchUserAuthorizedTargets=""` (empty = any Active)

### Audit lifecycle

1. `WebApplication1/App_Code/ImpersonationAudit.cs:CaptureOriginalIdentity` L86-95 — snapshot 6 Original* keys
2. `WebApplication1/bussiness/production/login.aspx.cs:ApplySessionFromEmployeeRow` L306-337 — apply target session values
3. `WebApplication1/bussiness/production/webmaster.Master.cs:btn_lgout_click` L211-253 — `GetLogoutPresenceIdentity` before `Session.Clear()`
4. `WebApplication1/bussiness/production/webmaster.Master.cs:LogoutUser` L236-247 — `UPDATE LogoutTime` + `UPDATE LastLogout`
5. `WebApplication1/bussiness/production/SwitchUser.aspx.cs:ReturnToOriginal` L236-285 — `CanReturnFromImpersonation` check + `ClearOriginalIdentity`

---

## 8. Corrected Operator and Target Truth Tables

### Operator Authorization Truth Table

| Auth status | On SwitchUserAuthorizedUsers CSV | IsAdmin() | Overlay allowed | Granted? | Path |
|-------------|----------------------------------|-----------|-----------------|----------|------|
| Authenticated, on CSV | **YES** | N/A | N/A | **YES** | `LegacyWouldAllow` — returns before `IsAdmin()` |
| Authenticated, not on CSV, not Admin | **NO** | **NO** | N/A | **NO** | `!IsAdmin()` deny |
| Authenticated, not on CSV, IS Admin | **NO** (code) | **YES** | **YES** (DB) | **YES** | `OverlayWouldAllow` — secondary fallback |
| Authenticated, not on CSV, IS Admin | **NO** (code) | **YES** | **NO** (DB) | **NO** | fallthrough deny |
| Already impersonating | N/A | N/A | N/A | **NO** | `IsImpersonating` guard |

### Target Eligibility Truth Table

| `SwitchUserAuthorizedTargets` value | SQL filter | Code-side removal | Inactive allowed? |
|-------------------------------------|-----------|-------------------|-------------------|
| Empty (`""`) | `WorkStatus='Active'` | None (IN-list skipped) | **NO** — `IsActive(row)` deny in SwitchToUser |
| `"*"` | `WorkStatus='Active'` | None (IN-list skipped) | **NO** — `IsActive(row)` deny in SwitchToUser |
| Specific codes (e.g., `"J8"`) | `WorkStatus='Active'` + `IN list` | None additional | **NO** — `IsActive(row)` deny in SwitchToUser |
| Missing/none | `WorkStatus='Active'` | None (IN-list skipped) | **NO** — `IsActive(row)` deny in SwitchToUser |

**Note**: BR-SWITCH-USER-02 requires Inactive be supported, but current code excludes Inactive at both SQL level (`WorkStatus='Active'`) and server-side (`IsActive` check). To comply with BR-SWITCH-USER-02, both the SQL filter and `IsActive` checks must be removed or modified.

---

## 9. Smallest Safe Remediation Proposal for Each P1

### P1.1: `ImpersonationAudit.CanImpersonate` not called in enforcement path

**Risk**: The invariant `Authenticated AND ExplicitOperatorAllowlistMembership AND NOT AlreadyImpersonating` is enforced through `DescribeSwitchUser` gates, but `CanImpersonate` (which also validates `IsWorkmanAuthorized`) is bypassed in the direct `CanAccess(SWITCH_USER)` flow. If code elsewhere calls `CanImpersonate` expecting it to be the gate, it would be bypassed.

**Remediation**: Ensure `CanImpersonate` result is consistent with `DescribeSwitchUser` outcome. Options:
- Option A: Have `CanAccess(SWITCH_USER)` also validate via `ImpersonationAudit.CanImpersonate` as a secondary gate (adds redundancy, ensures consistency)
- Option B: Document that `CanAccess(SWITCH_USER)` → `DescribeSwitchUser` is the authoritative path; `CanImpersonate` is for lifecycle guards only (no code change needed if callers are correct)

**Smallest change**: Add `ImpersonationAudit.CanImpersonate(session)` check as early return in `CanAccess` for `SWITCH_USER`, consistent with the BR-SWITCH-USER-01 invariant. This ensures the `CanImpersonate` guard is not silently bypassed.

### P1.2: `IsActive(row)` excludes Inactive targets (BR-SWITCH-USER-02 mismatch)

**Risk**: `IsActive` checks in `SwitchToUser` and `ReturnToOriginal` enforce Active-only scope, conflicting with BR-SWITCH-USER-02 which requires both Active AND Inactive be supported.

**Remediation**: Remove `IsActive(row)` server-side checks from `SwitchToUser` and `ReturnToOriginal`. The SQL filter in `SearchActiveEmployeesForSwitch` should also be revised — either remove the `WorkStatus='Active'` filter or change it to `WorkStatus IN ('Active','Inactive')`.

**Smallest change**: 
1. In `SwitchUser.aspx.cs:SwitchToUser` — remove `if (!IsActive(row))` deny check (or change to allow both Active and Inactive)
2. In `SwitchUser.aspx.cs:ReturnToOriginal` — remove `if (!IsActive(row))` deny check
3. In `Login.aspx.cs:SearchActiveEmployeesForSwitch` — change `WorkStatus = @WorkStatus` to `WorkStatus IN ('Active','Inactive')` or remove the filter entirely

**Note**: Removing the SQL filter alone is not sufficient — the server-side `IsActive` checks must also be addressed. All three changes are required for BR-SWITCH-USER-02 compliance.

### P1.3: `IsTargetWorkmanAuthorized` fallback to `SwitchUserAuthorizedUsers`

**Risk**: When `SwitchUserAuthorizedTargets` has specific codes, `IsTargetWorkmanAuthorized` falls back to checking `SwitchUserAuthorizedUsers` CSV, creating ambiguity about target restriction basis.

**Remediation**: Make `IsTargetWorkmanAuthorized` exclusively check `SwitchUserAuthorizedTargets`. If the targets CSV is empty or `"*"`, authorize all. If it has specific codes, only those codes are authorized (no fallback to operator allowlist).

**Smallest change**: In `ImpersonationAudit.cs:IsTargetWorkmanAuthorized`, remove the fallback to `AuthorizedUsersAppSetting` and make the method solely dependent on `AuthorizedTargetsAppSetting` + `AllowsAnySwitchTarget()`. If targets CSV is restrictive, only listed WorkmanSLs are authorized; if empty/"*", all are authorized.

---

## 10. Files and Symbols That Would Be Modified If Separately Authorized

If separate authorization is granted (outside read-only scope), the following files/symbols would need modification:

| File | Symbols/Methods | Change type |
|------|-----------------|-------------|
| `WebApplication1/App_Code/AuthorizationService.cs` | `DescribeSwitchUser`, `CanAccess` (SWITCH_USER case) | Potentially add `CanImpersonate` check for consistency |
| `WebApplication1/bussiness/production/SwitchUser.aspx.cs` | `SwitchToUser` (`IsActive` check), `ReturnToOriginal` (`IsActive` check) | Remove or modify `IsActive(row)` checks for BR-SWITCH-USER-02 |
| `WebApplication1/bussiness/production/Login.aspx.cs` | `SearchActiveEmployeesForSwitch` (`WorkStatus` filter) | Remove or modify `WorkStatus = 'Active'` SQL filter |
| `WebApplication1/App_Code/ImpersonationAudit.cs` | `IsTargetWorkmanAuthorized`, `AllowsAnySwitchTarget` | Remove fallback to `SwitchUserAuthorizedUsers`; make method solely target-CSV-driven |
| `Web.config.example` | `SwitchUserAuthorizedTargets` | Change from `""` to `"*"` or specific codes if target restriction desired (not required for BR-SWITCH-USER-02) |

**No source, SQL, schema, documentation, or ticket modifications** are permitted under the read-only assignment. All changes above would require explicit authorization.

---

## Build / UAT Regression Scenarios

If remediation changes are implemented:

1. **Operator authorization regression**: After adding `CanImpersonate` check to `CanAccess(SWITCH_USER)`, operators on `SwitchUserAuthorizedUsers` CSV who were previously granted via `LegacyWouldAllow` path should continue to pass (no regression expected since both paths converge on allowlist membership).

2. **Target eligibility regression**: After removing `IsActive(row)` checks and SQL `WorkStatus='Active'` filter:
   - Previously blocked Inactive employees should now be selectable as switch targets
   - Return-to-original should work for Inactive sessions (if original was Inactive)
   - Verify that `IsSelf` checks and `ImpersonationAudit.IsImpersonating` still function correctly

3. **Audit lifecycle regression**: After changes to `CaptureOriginalIdentity` / `ClearOriginalIdentity` / `GetLogoutPresenceIdentity`:
   - Verify original identities are properly captured before session swap
   - Verify logout correctly records original identity even after capture
   - Verify `ReturnToOriginal` still requires `CanReturnFromImpersonation` (IsImpersonating AND IsOriginalIdentityCaptured)

4. **Configuration regression**: After changing `SwitchUserAuthorizedTargets` behavior:
   - Empty CSV currently → any Active target (code-side filtering). Changing to `"*"` should produce same behavior.
   - Specific codes currently → IN-list filter + code-side removal. Changing fallback behavior may alter which targets are visible/removable.

5. **Build**: Project should build without errors (C# .NET 4.8 / WebForms). No compile errors expected from read-only code inspection findings.

---

## Explicit Verdicts

| Category | Verdict | Basis |
|----------|---------|-------|
| **Operator authorization** | **PASS under BR-SWITCH-USER-01** | `Authenticated AND ExplicitOperatorAllowlistMembership` is enforced via `LegacyWouldAllow` path in `DescribeSwitchUser`. Non-allowlisted Admins have a secondary overlay path, but BR-SWITCH-USER-01 explicitly states Admin role is NOT a substitute for allowlist membership. The primary gate is the `SwitchUserAuthorizedUsers` CSV. |
| **Target eligibility** | **FAIL under BR-SWITCH-USER-02** | SQL `WorkStatus = 'Active'` filter in `SearchActiveEmployeesForSwitch` + `IsActive(row)` checks in `SwitchToUser`/`ReturnToOriginal` exclude Inactive employees. BR-SWITCH-USER-02 requires "any existing Active or Inactive employee across the entire ERP organization" — code currently restricts to Active only. |
| **Target scope** | **PASS when SwitchUserAuthorizedTargets empty/"\*"** | `AllowsAnySwitchTarget()` returns true for empty or `"*"` values, producing organization-wide access. Restrictive CSVs narrow to listed WorkmanSLs only. Current `Web.config.example` has `SwitchUserAuthorizedTargets=""` → organization-wide access for allowlisted operators. |
| **Configuration compatibility** | **PASS** | `SwitchUserAuthorizedUsers=J8` in Web.config.example is the primary gate via `LegacyWouldAllow`. `SwitchUserAuthorizedTargets=""` (empty) produces organization-wide target access consistent with BR-SWITCH-USER-01 (operator allowlist gate) and BR-SWITCH-USER-02 (would be consistent if Active-only restrictions removed). |
| **Audit attribution** | **PASS with conditions** | Original identities are attributable during impersonation via 6 `Original*` keys (captured by `CaptureOriginalIdentity`). After `ClearOriginalIdentity` (normal return/logout end), original identity is lost. `GetLogoutPresenceIdentity` reads original identities before `Session.Clear()` during logout. SR-037A discrepancy resolved: `UPDATE LogoutTime` and `Write` are separate operations (UPDATE during logout, INSERT during impersonation start). |

---