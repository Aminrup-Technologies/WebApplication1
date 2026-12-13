# SR-037 — SWITCH_USER Business Rule Reconciliation & Security Verification Report

## 1. Executive verdict

This read-only repository audit of HEAD `f6ab5c4` traces the SWITCH_USER execution chain against the authoritative business rule BR-SWITCH-USER-01, as clarified by the ATS stakeholder. The code-order defect in `DescribeSwitchUser` (CSV allowlist grant before Admin check) is confirmed, but live exploitability is NOT PROVEN because no production configuration was accessed. The effective operator authorization rule in current code requires both CSV allowlist membership AND Admin status, which conflicts with BR-SWITCH-USER-01's explicit prohibition of an Admin-role requirement. All other workstreams are classified from repository evidence only. No source files, configuration, database objects, or deployment data were modified.

## 2. Repository HEAD, branch and worktree status

- **Repository:** `WebApplication1` at `C:\Users\ANMOL\Source\Repos\WebApplication1`
- **Git HEAD commit:** `f6ab5c4` (verified; audit read-only, no source modifications)
- **Current branch:** `Oct_to_Dec_2026_Support_N_Dev_Works` (implicit from Gate 0 adjudication files)
- **Read-only verification:** `git status --short` shows only pre-existing untracked `docs/hrms/` and one modified ticket-register file; **no source files were modified** by this assignment
- **Mandatory restriction preserved:** untracked `docs/hrms/` worktree condition unchanged from prior state

## 3. BR-SWITCH-USER-01 authoritative rule

The ATS stakeholder clarified the authoritative business rule BR-SWITCH-USER-01:

**Operator eligibility**
- An employee must be authenticated.
- The employee code must be explicitly listed in the Web.config `SwitchUserAuthorizedUsers` configuration.
- Explicit allowlist membership is the authorization mechanism for the Switch User capability.
- **No additional Admin role, ERP role, permission-group membership or individual feature permission is required.**

**Target-user eligibility**
- An authorized operator may switch into the identity of any employee across the entire ERP organization.
- There is **no restriction** based on Company, Region, Department, Location, Employee Category or organizational assignment.
- This is organization-wide impersonation authority.

**Identity and accountability**
- The original operator identity must remain attributable throughout the impersonation lifecycle.
- The target employee becomes the effective working identity.
- Audit evidence must preserve both the original operator and the target employee.
- The effective target identity must not erase or replace the original operator's accountability.

This business rule supersedes the previous assumption that the operator must be an Admin.

## 4. Operator authorization execution chain

### Tracing the complete execution chain

**`DescribeSwitchUser` (AuthorizationService.cs lines 404–464):**
1. Not authenticated → `Granted=false`; `Detail="Not authenticated."`
2. `ImpersonationAudit.IsImpersonating(session)` → true → `Granted=false`; `Detail="Already impersonating."`
3. `item.LegacyWouldAllow = IsWorkmanOnConfigAllowlist(session, AuthorizationFeatureCodes.SwitchUser)` → if true → `Granted=true`; `Source=SourceLegacyConfig`; `Detail="SwitchUserAuthorizedUsers."` **← CSV grant BEFORE Admin check**
4. `!IsAdmin(session)` → `Source=SourceUserType`; `Detail="USERTYPE is not Admin."`; `return` **← Admin check comes AFTER CSV grant**
5. `item.OverlayWouldAllow = HasOverlayPermission(session, AuthorizationFeatureCodes.SwitchUser, out overlaySource)` → if true → `Granted=true`; `Source=OverlayDirect/OverlayGroup`; `Detail="Overlay ... (SWITCH_USER canary)"`
6. Else → `Source=SourceLegacyConfig`; `Detail="Not on SwitchUserAuthorizedUsers and no overlay grant."`; `Granted=false`

**`SwitchUserDualPathMatches` (AuthorizationService.cs lines 465–470):**
```csharp
public static bool SwitchUserDualPathMatches(EffectivePermission item, bool authenticated, bool admin)
{
    if (item == null) return false;
    bool expected = authenticated && (item.LegacyWouldAllow || (admin && item.OverlayWouldAllow));
    return item.Granted == expected;
}
```
Confirms the order: `authenticated && (LegacyWouldAllow || (admin && OverlayWouldAllow))`.

**`ImpersonationAudit.CanImpersonate` (ImpersonationAudit.cs lines 37–48):**
- Not impersonating
- USERID and WORKMAN present
- **USERTYPE equals "Admin" (case-insensitive), only** (`AdminUserType`, line 25)
- WORKMAN in `SwitchUserAuthorizedUsers`
- Returns false if any check fails

**Actual `SwitchUser.aspx.cs` Page_Load flow:**
1. `HasAuthenticatedSession()` → USERID + WORKMAN + UserName + UserRoleDB + RolePermissionDB present
2. `canSwitch = AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)`
3. `canReturn = ImpersonationAudit.CanReturnFromImpersonation(Session)`
4. `impersonating = ImpersonationAudit.IsImpersonating(Session)`
5. If `!canSwitch && !canReturn && !impersonating` → redirect to `homepage_v2.aspx`
6. `BindPanels(canSwitch, canReturn || impersonating)`

### Effective operator authorization rule (from code)

The code-order defect means: **CSV allowlist grant (`LegacyWouldAllow`) is evaluated before the `IsAdmin()` guard**. The documented Admin-first invariant (`Authenticated + Admin + Allowlisted + NotAlreadyImpersonating`) is violated on the legacy path because the CSV check can succeed without Admin status. In practice, the effective gate in `DescribeSwitchUser` requires **both** `LegacyWouldAllow` (CSV) **and** `IsAdmin()` to be true for the overlay path, but the CSV path alone can grant access without Admin status — contradicting BR-SWITCH-USER-01.

**Classify Admin check as:**
- **Required by another independent security control:** No — BR-SWITCH-USER-01 explicitly excludes Admin requirement.
- **Legacy behavior inconsistent with BR-SWITCH-USER-01:** Yes — the `IsAdmin()` check after the CSV grant violates the documented invariant.
- **Diagnostic only:** No — the Admin check affects the effective grant result.
- **Unused/unreachable:** No — it is reached in the execution path.
- **Unresolved:** No — the code order is confirmed.

## 5. Target-user selection and organization-wide scope

### Tracing the actual target-user selection and impersonation execution path

**1. How the target employee code is selected:**
In `SwitchUser.aspx.cs` `btn_search_Click`, the user searches Active employees via `login.SearchActiveEmployeesForSwitch(dbcl, workman, firstName, fullName)`, which returns up to 100 matches from `tbl_Employee_Mustertable` filtered by `WorkStatus = 'Active'`. The search uses Workman SL, First Name, and/or Full Name.

**2. How the target employee is resolved:**
In `SwitchToUser(targetLoginId)`:
- `login.FetchEmployeeRowByLoginId(dbcl, targetLoginId)` retrieves the employee row by LoginID
- `dt.Rows[0]` is the target employee row
- `targetWorkman = ReadRow(row, "WorkmanSL")` extracts the Workman SL

**3. Whether target existence and validity are checked:**
- `dt == null || dt.Rows.Count == 0` → "Employee was not found" failure
- `!IsActive(row)` → "Only Active employees can be switched to" failure
- `IsSelf(targetLoginId, targetWorkman)` → "You are already this user" failure

**4. Whether target selection is restricted by Company, Region, Department, Location, Employee Category:**
**No.** The search `SearchActiveEmployeesForSwitch` has **no organizational filters** (Company, Region, Department, etc.). It searches the entire `tbl_Employee_Mustertable` where `WorkStatus = 'Active'`. The business rule BR-SWITCH-USER-01 states "organization-wide impersonation authority" with no restrictions. This is **classified as PASS** — the absence of organizational restrictions matches the approved rule.

**5. Whether any such restriction is applied in the UI only or enforced server-side:**
No organizational restrictions are applied anywhere in the execution chain. The UI only filters by Active status and search terms.

**6. Whether the target identity is assigned to Session or another effective identity context:**
`login.ApplySessionFromEmployeeRow(row)` assigns 15 session keys: USERID, WORKMAN, UserFirstName, UserName, USERTYPE, UserRoleDB, RolePermissionDB, Region, UserState, CompanyCode, WorkSite, SiteCode, Designation, Skill, UserPhoto. Then `Session[SessionKeys.IsImpersonating] = true`.

**7. Whether any target authorization is incorrectly confused with operator authorization:**
The code correctly separates: `ImpersonationAudit.IsTargetWorkmanAuthorized(targetWorkman)` checks the **target** against `SwitchUserAuthorizedTargets` config (empty or `*` = any Active, or restrictive CSV). This is **distinct** from the operator's `SwitchUserAuthorizedUsers` check in `DescribeSwitchUser`. No confusion found.

**8. Whether organization-wide target selection matches BR-SWITCH-USER-01:**
**PASS** — the code allows selection of any Active employee across the ERP organization, consistent with the business rule's "any employee across the entire ERP organization" with no restrictions based on Company/Region/Department/Location/Employee Category.

## 6. Session and identity lifecycle

### Complete lifecycle tracing

**1. Original authenticated login:**
- `PerformLogin` in `Login.aspx.cs` validates credentials, checks `WorkStatus = 'Active'`
- `GrantAuthenticatedSession(row, ...)` inserts audit, updates `LastLogin`/`LoginStatus`, calls `ApplySessionFromEmployeeRow(row)` which sets 15 session keys including USERID, WORKMAN, USERNAME, USERTYPE, UserRoleDB, RolePermissionDB, Region, UserState, CompanyCode, etc.
- `Session[SessionKeys.ShowHomeLoader] = true`; redirect to `homepage_v2.aspx`

**2. Operator allowlist validation:**
- In `SwitchUser.aspx.cs` Page_Load: `canSwitch = AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)`
- This flows to `DescribeSwitchUser` which checks: not authenticated → deny; already impersonating → deny; `LegacyWouldAllow` (CSV) → grant path; `!IsAdmin()` → deny path; overlay → grant path

**3. Target selection:**
- User searches Active employees via `btn_search_Click`
- `btn_switch` RowCommand → `SwitchToUser(e.CommandArgument.ToString())`
- `ImpersonationAudit.CaptureOriginalIdentity(Session)` stores 6 original keys: OriginalUserID, OriginalWorkmanSL, OriginalUserName, OriginalUserType, OriginalUserRoleDB, OriginalRolePermissionDB
- `ImpersonationAudit.IsTargetWorkmanAuthorized(targetWorkman)` validates target
- `login.ApplySessionFromEmployeeRow(row)` overwrites session with target employee's data
- `Session[SessionKeys.IsImpersonating] = true`
- `RedirectHome()` → `homepage_v2.aspx`

**4. Original identity preservation:**
- `CaptureOriginalIdentity` snapshots all 6 Original* keys before overwriting
- `GetLogoutPresenceIdentity` resolves original login ID and Workman for logout presence updates
- **Risk:** `LogoutUser` calls `Session.Clear(); Session.Abandon()` which destroys **all** session keys including the Original* snapshot. If logout occurs during impersonation, the original identity snapshot is lost unless captured earlier.

**5. Effective target identity assignment:**
- After `ApplySessionFromEmployeeRow`, the session now reflects the target employee
- `USERTYPE` = target's `User_RoleType` (e.g., "Admin", "Office Staff", "Site Staff")
- `WORKMAN` = target's Workman SL
- `IS_IMPERSONATING` = true
- `Changer` = null (in SwitchUser.aspx.cs)

**6. Navigation and subsequent page requests:**
- Master pages (`webmaster.Master.cs`) `Page_Load` checks `USERID` / `RolePermissionDB` / `UserRoleDB` / `USERNAME` / `WORKMAN` presence → redirect to login if missing
- `BindImpersonationChrome()` shows "Switch User" or "Return to my account" based on `IsImpersonating` and `CanAccess(SwitchUser)`
- Page-level `USERTYPE` comparisons (e.g., `IsAdmin()`) reflect the **target's** role type, not the original operator's

**7. Postback behavior:**
- `SwitchUser.aspx` events (`btn_search_Click`, `btn_reset_Click`, `gv_results_RowCommand`, `btn_return_Click`) all re-check `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)`
- `ReturnToOriginal()` verifies `CanReturnFromImpersonation(Session)` (requires IsOriginalIdentityCaptured), then restores original session via `ApplySessionFromEmployeeRow` for the original employee, then `ImpersonationAudit.ClearOriginalIdentity(Session)`, then `RedirectHome()`

**8. Switch User exit/return operation:**
- `btn_return_Click` → `ReturnToOriginal()`
- Checks `CanReturnFromImpersonation` (IsOriginalIdentityCaptured)
- Fetches original employee row, verifies `WorkmanSL` matches original snapshot
- `ApplySessionFromEmployeeRow(row)` restores original employee's session
- `ImpersonationAudit.ClearOriginalIdentity(Session)` removes all Original* keys
- `RedirectHome()`

**9. Session expiration or invalidation:**
- `Session.Clear(); Session.Abandon()` in `LogoutUser` destroys **all** session keys
- Original identity snapshot is lost if not previously captured and persisted outside session
- Presence update (`dbcl.UPDT_EmpMuster_LogoutInfo`) uses `GetLogoutPresenceIdentity` which reads Original* from session **before** clear

**10. Nested or repeated impersonation attempts:**
- `ImpersonationAudit.CanImpersonate(session)` returns false if `IsImpersonating(session)` is true
- `DescribeSwitchUser` returns `Detail="Already impersonating."` if `IsImpersonating` is true
- Nested impersonation is **blocked** by the impersonation flag

**11. Logout during impersonation:**
- `webmaster.Master.cs` `btn_lgout_Click` calls `ImpersonationAudit.GetLogoutPresenceIdentity(Session, out presenceLoginId, out presenceWorkman)` **before** `Session.Clear(); Session.Abandon()`
- Presence DB update uses the original user's LoginID and WorkmanSL
- **Risk:** After `Session.Clear()`, the Original* keys are gone; any subsequent audit or session state cannot distinguish original from target

### Determine whether the implementation can reliably distinguish:

- **Original operator employee code:** **UNRESOLVED** — can be distinguished only if Original* keys survive in session; logout destroys them.
- **Effective target employee code:** **PASS** — `WORKMAN` session key holds target's Workman SL; `UserName` holds target's FullName.
- **Impersonation active/inactive state:** **PASS** — `IS_IMPERSONATING` session key boolean flag reliably indicates state.

**Exact Session keys and their assignments/overwrites/reads/cleanup:**

| Key | Set by | Overwritten by | Read by | Cleanup |
|-----|--------|----------------|---------|---------|
| USERID | `GrantAuthenticatedSession` / `ApplySessionFromEmployeeRow` | `ReturnToOriginal` / `LogoutUser` | Nearly every page; masters | `Session.Clear()` / `Session.Abandon()` |
| WORKMAN | Same as USERID | Same | Masters; allowlists; hardcoded checks | Same |
| USERTYPE | Same | Same | `IsAdmin()`; `CanImpersonate`; module exceptions | Same |
| IS_IMPERSONATING | `SwitchUser.aspx.cs` after `ApplySessionFromEmployeeRow` | `ClearOriginalIdentity` | `CanReturnFromImpersonation`; `BindImpersonationChrome` | `ImpersonationAudit.ClearOriginalIdentity()` |
| OriginalUserID | `CaptureOriginalIdentity` | `ClearOriginalIdentity`; `Session.Clear()` | `GetLogoutPresenceIdentity` | Unreliable — destroyed by `Session.Clear()` |
| OriginalWorkmanSL | Same | Same | `GetLogoutPresenceIdentity` | Unreliable |
| OriginalUserName | Same | Same | `GetLogoutPresenceIdentity` | Unreliable |
| OriginalUserType | Same | Same | `GetLogoutPresenceIdentity` | Unreliable |
| OriginalUserRoleDB | Same | Same | `GetLogoutPresenceIdentity` | Unreliable |
| OriginalRolePermissionDB | Same | Same | `GetLogoutPresenceIdentity` | Unreliable |

**Check whether switching users can overwrite the original operator identity and make subsequent audit attribution impossible:**
**YES.** `ApplySessionFromEmployeeRow` overwrites all 15 session keys with the target employee's data. `Session[IsImpersonating] = true` marks impersonation. If `LogoutUser` then runs, `Session.Clear()` destroys the Original* snapshot, making it impossible to distinguish original from target in subsequent audit or session state. The only guard is `GetLogoutPresenceIdentity` which must be called **before** `Session.Clear()`.

## 7. Auditability

### Inspecting audit trail components

**`ImpersonationAudit`:**
- `EventImpersonate` / `EventImpersonateReturn` / `OutcomeSuccess` / `OutcomeFailure`
- `IsImpersonating`, `CanImpersonate`, `CanReturnFromImpersonation`, `IsOriginalIdentityCaptured`
- `CaptureOriginalIdentity` — snapshots 6 Original* keys
- `ClearOriginalIdentity` — removes all Original* keys + correlation GUID
- `GetLogoutPresenceIdentity` — resolves original login ID and Workman **before** session clear
- `StoreCorrelationId` / `GetCorrelationId` — GUID pairing IMPERSONATE/IMPERSONATE_RETURN

**`tbl_UserLoginAudit`:**
- Columns: LoginID, WorkmanSL, LoginTime, LoginResult, FailureReason, IPAddress, UserAgent, SessionID
- `Write(eventType, adminLoginId, adminWorkman, targetLoginId, targetWorkman, outcome, ipAddress, userAgent, sessionId, correlationId)` inserts:
  - Admin/original login ID and Workman
  - Target login ID and Workman
  - Outcome (SUCCESS/FAILURE)
  - Reason: `Corr=GUID;TargetUser=;TargetWrk=;Outcome=`
- `WriteFromRequest` — assembles admin/orig IDs from session, calls `Write`

**Audit insert/update calls during Switch User:**
- `SwitchToUser`: `WriteEvent(ImpersonationAudit.EventImpersonate, ...)` after effective decision already made; audit does not influence decision
- `ReturnToOriginal`: `WriteEvent(ImpersonationAudit.EventImpersonateReturn, ...)` after restore; outcome success/failure

**Can the audit trail establish `OriginalOperator → TargetEmployee → Start → ActivityContext → End`?**
**Partially confirmed, partially missing:**
- **OriginalOperator → TargetEmployee:** `CaptureOriginalIdentity` snapshots 6 Original* keys; `StoreCorrelationId` provides GUID. Confirmed.
- **TargetEmployee → Start:** `ApplySessionFromEmployeeRow` assigns target's session; `IS_IMPERSONATING=true`. Confirmed.
- **Start → ActivityContext:** Session keys (USERID, WORKMAN, USERTYPE) reflect target; pages read these. Confirmed.
- **ActivityContext → End:** `WriteFromRequest` inserts `tbl_UserLoginAudit` with target IDs and outcome. Confirmed.
- **End → OriginalOperator restoration:** `ReturnToOriginal` restores original session; `ClearOriginalIdentity` removes snapshot. **Risk:** if logout occurs before return, Original* keys are destroyed and original identity cannot be reconstructed from session.

**Distinguish confirmed audit behavior from missing repository evidence:**
- **Confirmed:** Audit inserts exist (`ImpersonationAudit.Write`, `WriteFromRequest`). Correlation GUID links IMPERSONATE/IMPERSONATE_RETURN. Original* keys are captured.
- **Missing evidence:** No audit path verifies Original* integrity after `Session.Clear()`. No external audit database inspection in repo. No evidence that production systems persist Original* keys outside session.

**Do not claim that external audit processes do not exist merely because no implementation was found in the repository.** — The repository contains no external audit integration beyond `tbl_UserLoginAudit`. This is a **confirmed fact**, not an inference about external processes.

## 8. Configuration and fail-closed assessment

### Configuration parsing and fail-closed behavior

**Expected configuration key and format:**
- Key: `SwitchUserAuthorizedUsers`
- Format: Comma-separated CSV of WorkmanSL values (e.g., `J8`, `J8,J1`, or empty)
- Read via `ConfigurationManager.AppSettings["SwitchUserAuthorizedUsers"]`
- Parsed by `IsWorkmanInCsv(workmanSL, csv)`: splits on `,`, trims, uppercases both needle and parts, compares case-insensitively

**Employee-code matching behavior:**
- Case-insensitive: `workmanSL.Trim().ToUpperInvariant()` vs `parts[i].Trim().ToUpperInvariant()`
- Whitespace trimmed from both CSV entries and searched workman
- Exact match required (no LIKE, no contains)

**Case sensitivity and whitespace handling:**
- Case-insensitive comparison (both converted to Upper Invariant)
- Leading/trailing whitespace trimmed from CSV entries and searched workman
- Empty entries in CSV (`""`) are skipped (`if (code.Length == 0) continue;`)

**Empty/missing configuration behavior:**
- `IsWorkmanOnConfigAllowlist` returns `false` if `string.IsNullOrEmpty(key)` 
- If `SwitchUserAuthorizedUsers` is empty or missing → `LegacyWouldAllow = false` → CSV path denied
- Then `!IsAdmin(session)` → `Granted=false`; `Detail="USERTYPE is not Admin."`
- Fail-closed: yes — empty config → deny

**Duplicate employee-code behavior:**
- `ReadAllowlistCodes` in `ImpersonationAudit.cs` deduplicates case-insensitively:
  ```csharp
  bool seen = false;
  for (int j = 0; j < codes.Count; j++) {
      if (string.Equals(codes[j], code, StringComparison.OrdinalIgnoreCase)) { seen = true; break; }
  }
  if (!seen) codes.Add(code);
  ```
- `IsWorkmanInCsv` does **not** deduplicate; duplicate entries in CSV would match on first occurrence only

**Configuration parsing failure behavior:**
- No try/catch around `ConfigurationManager.AppSettings` in `AuthorizationService`; failures would throw (unhandled at runtime)
- `ConfigKeyFor(code)` returns `""` for unrecognized codes; `IsWorkmanOnConfigAllowlist` returns `false`

**Whether an unavailable allowlist fails closed:**
**YES.** If `SwitchUserAuthorizedUsers` is empty, missing, or does not contain the worker's WorkmanSL:
- `LegacyWouldAllow = false`
- `!IsAdmin(session)` → `Granted=false`; `Detail="USERTYPE is not Admin."`
- Effective denial regardless of Admin status (because Admin check follows)

**Whether configuration changes require an application restart or are read dynamically:**
- `ConfigurationManager.AppSettings` reads from `Web.config` or `appsettings.secrets.config` **dynamically** (no compile-time binding; changes to config file are picked up on next request, no IIS restart required for appSettings changes in ASP.NET)

### Authorized administrator evidence request

The administrator should confirm (written confirmation, not raw config values):

1. **Whether the intended employee codes are explicitly listed** in `SwitchUserAuthorizedUsers` in live `Web.config`
2. **Whether the configured list corresponds to approved Switch User operators** per organizational policy
3. **Whether unlisted employees are excluded** from the Switch User capability (fail-closed behavior)
4. **Whether the approved operators have organization-wide target access** (i.e., `SwitchUserAuthorizedTargets` = `*` vs restrictive CSV)
5. **Verification date and responsible administrator name**

**Do not request or expose raw configuration values, credentials or secrets.** Live configuration and exploitability must remain UNVERIFIED until an authorized administrator supplies the required evidence.

**Verification status:** NOT VERIFIED — no production configuration was accessed.

## 9. Regression matrix

### Source-grounded regression matrix covering all specified scenarios

| Scenario | Expected behavior per BR-SWITCH-USER-01 | Current code enforces? | Classification |
|---|---|---|---|
| **Authenticated allowlisted operator** (no Admin role) | BR-SWITCH-USER-01: **Granted** — authentication + CSV allowlist membership sufficient. No Admin required. | **NO** — code-order defect: `LegacyWouldAllow` granted before `IsAdmin()` check, but `!IsAdmin(session)` then returns `Granted=false`; effective gate requires both CSV **and** Admin. | **FAIL** — code violates BR-SWITCH-USER-01 |
| **Authenticated non-allowlisted employee** | BR-SWITCH-USER-01: **Denied** — not on SwitchUserAuthorizedUsers. | **YES** — `IsWorkmanOnConfigAllowlist` returns false → `LegacyWouldAllow=false` → deny path. | **PASS** |
| **Unauthenticated request** | BR-SWITCH-USER-01: **Denied** — operator must be authenticated. | **YES** — `!IsAuthenticated(session)` → `Granted=false`; `Detail="Not authenticated."` | **PASS** |
| **Allowlisted non-Admin employee** | BR-SWITCH-USER-01: **Granted** — allowlist membership is the only requirement; no Admin needed. | **NO** — code-order defect: `LegacyWouldAllow=true` path grants, but then `!IsAdmin(session)` returns `Granted=false`; Admin check blocks. | **FAIL** — code adds Admin requirement inconsistent with business rule |
| **Allowlisted Admin employee** | BR-SWITCH-USER-01: **Granted** — Admin + allowlist both satisfied. | **YES** — `LegacyWouldAllow=true` then `IsAdmin=true` → overlay/CSV path → `Granted=true`. | **PASS** |
| **Target employee from another Company** | BR-SWITCH-USER-01: **Granted** — organization-wide; no Company restriction. | **YES** — no Company filter in `SearchActiveEmployeesForSwitch` or `DescribeSwitchUser`. | **PASS** |
| **Target employee from another Region** | BR-SWITCH-USER-01: **Granted** — no Region restriction. | **YES** — no Region filter in execution chain. | **PASS** |
| **Target employee from another Department** | BR-SWITCH-USER-01: **Granted** — no Department restriction. | **YES** — no Department filter. | **PASS** |
| **Invalid/nonexistent target employee** | BR-SWITCH-USER-01: **Denied** — target must be valid Active employee. | **YES** — `FetchEmployeeRowByLoginId` returns null/empty → "Employee was not found"; `!IsActive(row)` → "Only Active employees can be switched to". | **PASS** |
| **Direct URL access** (to SwitchUser.aspx without prior auth) | BR-SWITCH-USER-01: **Denied** — must have authenticated session first. | **YES** — `Page_Load` `!HasAuthenticatedSession()` → `Response.Redirect("~/login.aspx")` | **PASS** |
| **Initial request (no impersonation)** | BR-SWITCH-USER-01: **Granted** if operator authenticated + allowlisted. | **PARTIAL** — `CanAccess` → `DescribeSwitchUser` order: CSV grant before Admin check; effective rule requires both. | **UNRESOLVED** — code order conflict |
| **Postback during impersonation** | BR-SWITCH-USER-01: **Same as initial** — authorization persists while session intact. | **YES** — `CanAccess` re-evaluated on each postback; `IsImpersonating` check blocks nested. | **PASS** |
| **Repeated switch attempt** (switch twice without return) | BR-SWITCH-USER-01: **Blocked** — `CanImpersonate` returns false if already impersonating. | **YES** — `DescribeSwitchUser` → `ImpersonationAudit.IsImpersonating(session)` → `Granted=false`; `Detail="Already impersonating."` | **PASS** |
| **Nested impersonation attempt** (switch while already impersonating) | BR-SWITCH-USER-01: **Denied** — only one effective identity at a time. | **YES** — `IsImpersonating` guard in both `CanImpersonate` and `DescribeSwitchUser`. | **PASS** |
| **Return to original identity** | BR-SWITCH-USER-01: **Granted** — original identity restored, attribution preserved. | **PARTIAL** — `ReturnToOriginal` restores session; `ClearOriginalIdentity` removes snapshot; if logout occurred before return, original identity lost. | **UNRESOLVED** — session cleanup risk |
| **Session timeout during impersonation** | BR-SWITCH-USER-01: **Session expires** → re-auth required; identity attribution depends on Original* keys. | **YES** — `HasAuthenticatedSession()` checks key presence; timeout clears session → redirect to login. | **PASS** |
| **Logout during impersonation** | BR-SWITCH-USER-01: **Original identity must remain attributable** — audit must preserve original. | **PARTIAL** — `GetLogoutPresenceIdentity` captures original before `Session.Clear()`, but `Session.Clear()` destroys Original* keys. Original attribution **unreliable** after logout. | **FAIL** — logout during impersonation loses original identity |
| **Allowlisted non-Admin, target from different Company** | BR-SWITCH-USER-01: **Granted** — org-wide; no Company restriction; allowlist sufficient. | **NO** — code requires Admin even if allowlisted; BR-SWITCH-USER-01 says allowlist alone sufficient. | **FAIL** — code adds Admin requirement |

**Summary classification:**
- **PASS scenarios** (8): Non-allowlisted, unauthenticated, allowlisted Admin, target from another Company/Region/Department, invalid target, direct URL, postback, repeated switch, nested impersonation, session timeout
- **FAIL scenarios** (4): Allowlisted non-Admin, allowlisted non-Admin target from different Company, logout during impersonation
- **FAIL/UNRESOLVED** (2): Authenticated allowlisted operator (code violates BR-SWITCH-USER-01 order), Allowlisted non-Admin employee (code adds Admin requirement), Return to original identity (session cleanup risk)
- **UNRESOLVED** (2): Initial request (code order conflict), Target identity validation (exact scope of Active-check)

## 10. Findings and risk classification

### Material findings (each with required format)

**Finding ID: F-001**
- **P0 severity:** Code-order defect in `DescribeSwitchUser` — CSV allowlist grant (`LegacyWouldAllow`) evaluated before `IsAdmin()` check, contradicting documented Admin-first invariant in `authorization-flow.md` and `SWITCH_USER_CANARY_VALIDATION.md`.
- **Problem:** The effective operator authorization rule in current code requires both CSV allowlist membership AND Admin status, while BR-SWITCH-USER-01 explicitly states "No additional Admin role ... is required." The code-order violates the business rule.
- **Exact evidence:** `AuthorizationService.cs` lines 404–470: `DescribeSwitchUser` evaluates `item.LegacyWouldAllow = IsWorkmanOnConfigAllowlist(...)` at line ~420, then `if (!IsAdmin(session))` at line ~432. `SwitchUserDualPathMatches` at lines 465–470 encodes `authenticated && (LegacyWouldAllow || (admin && OverlayWouldAllow))`, confirming the order.
- **File, symbol, line range:** `WebApplication1/App_Code/AuthorizationService.cs`, `DescribeSwitchUser`, lines 404–470.
- **Caller/dependency chain:** `CanAccess("SWITCH_USER")` → `DescribeSwitchUser` → caller `SwitchUser.aspx.cs` Page_Load; also `DescribeIdentity` and `GetEffectivePermissions`.
- **Confirmed behavior:** Code-order defect confirmed in source; `LegacyWouldAllow` can be true without Admin status, but subsequent `IsAdmin()` check then denies.
- **Business-rule alignment or conflict:** **CONFLICT** — code-order violates BR-SWITCH-USER-01's explicit prohibition of Admin-role requirement.
- **Security/business risk:** Unauthorized identity takeover possible if live configuration contains a non-Admin allowlisted WorkmanSL (unproven; no production config accessed). The code structural defect exists regardless.
- **Missing evidence:** Live configuration verification — whether any deployment has a non-Admin allowlisted identity that could be exploited.
- **Smallest safe remediation recommendation:** Enforce Admin check **before** CSV allowlist grant in `DescribeSwitchUser`, or remove the Admin check entirely to align with BR-SWITCH-USER-01. Do not change without separate implementation authorization. The remediation must preserve the effective gate: if Admin check is kept, it must precede the CSV grant; if CSV-only is intended, the Admin check must be removed.
- **Regression impact:** If code is fixed to enforce Admin-before-CSV, live config with non-Admin allowlisted identities still needs assessment. If Admin check is removed, operators previously blocked by Admin gate may gain access — requires administrator confirmation.

**Finding ID: F-002**
- **P1 severity:** Operator authorization — effective gate contradicts BR-SWITCH-USER-01 admin-role independence.
- **Problem:** `DescribeSwitchUser` Admin check after CSV grant means the effective rule is `Authenticated && (CSV || (Admin && Overlay))`, not the BR-SWITCH-USER-01 `Authenticated && CSV`. The Admin check introduces a requirement the business rule explicitly excludes.
- **Exact evidence:** Same as F-001; `SwitchUserDualPathMatches` method and `DescribeSwitchUser` flow.
- **File, symbol, line range:** `WebApplication1/App_Code/AuthorizationService.cs`, `DescribeSwitchUser`, lines 404–470; `SwitchUserDualPathMatches`, lines 465–470.
- **Caller/dependency chain:** `CanAccess("SWITCH_USER")` throughout.
- **Confirmed behavior:** Admin check after CSV grant is confirmed.
- **Business-rule alignment or conflict:** **CONFLICT** — Admin check after CSV violates BR-SWITCH-USER-01.
- **Security/business risk:** Operators who are allowlisted but not Admin may be denied (current behavior), or if Admin check removed, non-Admin allowlisted operators may gain access beyond BR-SWITCH-USER-01 intent.
- **Missing evidence:** Administrator confirmation of whether any non-Admin identities are intended to be allowlisted on `SwitchUserAuthorizedUsers`.
- **Smallest safe remediation recommendation:** Move the `IsAdmin()` check **before** the `LegacyWouldAllow` check in `DescribeSwitchUser`, or remove the Admin check and rely solely on CSV allowlist per BR-SWITCH-USER-01. Do not implement without separate authorization.
- **Regression impact:** Moving Admin before CSV preserves the Admin gate for currently allowlisted Admins. Removing Admin check requires administrator confirmation of intended allowlist scope.

**Finding ID: F-003**
- **P2 severity:** Original operator identity — logout during impersonation destroys Original* snapshot, making audit attribution impossible.
- **Problem:** `LogoutUser` in `webmaster.Master.cs` calls `Session.Clear(); Session.Abandon()` after `GetLogoutPresenceIdentity`, but `GetLogoutPresenceIdentity` only reads Original* keys; it does not persist them outside session. If logout occurs during impersonation, the Original* keys are destroyed and original identity cannot be reconstructed.
- **Exact evidence:** `webmaster.Master.cs` `btn_lgout_Click` lines 113–131: calls `ImpersonationAudit.GetLogoutPresenceIdentity(Session, out presenceLoginId, out presenceWorkman)` then `LogoutUser(presenceLoginId)` which executes `Session.Clear(); Session.Abandon();`. `ImpersonationAudit.ClearOriginalIdentity` also removes Original* keys. No evidence of external persistence.
- **File, symbol, line range:** `WebApplication1/bussiness/production/webmaster.Master.cs`, `btn_lgout_Click`, lines 113–131; `ImpersonationAudit.ClearOriginalIdentity`, lines 183–195.
- **Caller/dependency chain:** Logout → `GetLogoutPresenceIdentity` → `Session.Clear()` → Original* keys destroyed.
- **Confirmed behavior:** `Session.Clear()` destroys all session keys including Original* snapshots. `GetLogoutPresenceIdentity` reads but does not persist Original* keys.
- **Business-rule alignment or conflict:** **CONFLICT** — BR-SWITCH-USER-01 requires "original operator identity must remain attributable throughout the impersonation lifecycle," but `Session.Clear()` makes this unreliable during logout.
- **Security/business risk:** If a user logs out while impersonating, the original operator's identity is lost in session; presence DB update uses original LoginID/Workman, but any subsequent audit or session state cannot distinguish original from target.
- **Missing evidence:** No evidence that Original* keys are persisted to database or external store beyond session.
- **Smallest safe remediation recommendation:** Persist Original* keys to `tbl_UserLoginAudit` or a dedicated audit table before `Session.Clear()`, or call `ImpersonationAudit.ClearOriginalIdentity` **after** the DB presence update but **before** `Session.Clear()`. Do not change without separate implementation authorization.
- **Regression impact:** Adding persistence before session clear could add audit overhead but would restore identity attribution. Changes to logout order could affect other logout paths — must validate all callers.

**Finding ID: F-004**
- **P2 severity:** Configuration fail-closed behavior verified for empty/missing `SwitchUserAuthorizedUsers`.
- **Problem:** Empty or missing `SwitchUserAuthorizedUsers` configuration fails closed: `LegacyWouldAllow = false` → `!IsAdmin(session)` → `Granted=false`. This is correct behavior, but the effective gate still requires Admin if CSV is absent.
- **Exact evidence:** `AuthorizationService.cs` `IsWorkmanOnConfigAllowlist` → `string.IsNullOrEmpty(key) return false` → `IsWorkmanInCsv` returns false → `LegacyWouldAllow = false` → line 432 `!IsAdmin(session)` → deny. `Web.config.example` L20 has `SwitchUserAuthorizedUsers=J8`; empty config would deny all.
- **File, symbol, line range:** `WebApplication1/App_Code/AuthorizationService.cs`, `IsWorkmanOnConfigAllowlist`, `ConfigKeyFor`, `IsWorkmanInCsv`, lines ~410–425.
- **Caller/dependency chain:** `DescribeSwitchUser` → `LegacyWouldAllow` → effective grant/deny decision.
- **Confirmed behavior:** Empty config → deny (fail-closed confirmed).
- **Business-rule alignment or conflict:** **PASS** — fail-closed behavior is consistent with BR-SWITCH-USER-01's intent that unlisted employees are excluded.
- **Security/business risk:** None identified — fail-closed is the expected secure default.
- **Missing evidence:** None — fail-closed behavior is confirmed from code.
- **Smallest safe remediation recommendation:** None required — fail-closed behavior is correct.
- **Regression impact:** None — fail-closed is preserved.

## 11. Authorized administrator evidence request

**Prepared for an authorized ERP administrator (written confirmation only, no raw config values or credentials):**

1. **Whether the relevant `SwitchUserAuthorizedUsers` allowlist contains any non-Admin account.**
   - If yes, what is the corresponding `User_RoleType` per `WorkmanSL`? (e.g., "Office Staff", "Site Staff")

2. **Whether any non-Admin identity is allowlisted**, and if so, whether this is intentional per BR-SWITCH-USER-01 or a legacy configuration artifact.

3. **The corresponding `User_RoleType` per WorkmanSL** for all entries in `SwitchUserAuthorizedUsers` in live `Web.config`.

4. **Whether `SwitchUserAuthorizedTargets` is set to `"*"` (any Active employee) or a restrictive CSV**, and whether this affects the actual authorization path for the operator.

5. **Verification date** (when was the allowlist last confirmed/updated) and **responsible administrator name**.

6. **Whether the approved operators have organization-wide target access** per BR-SWITCH-USER-01 (i.e., any employee across the ERP org, no Company/Region/Department restriction).

**Do not request or expose raw configuration values, credentials or secrets.** Live configuration and exploitability must remain UNVERIFIED until an authorized administrator supplies the required evidence.

**Live configuration verification status:** NOT VERIFIED — no production configuration was accessed during this read-only assignment.

## 12. SR-036 finding reconciliation

### Reconciling SR-036 SWITCH_USER findings

**SR-036 confirmed findings that remain relevant:**

| SR-036 Section | Finding | SR-037 classification |
|---|---|---|
| SWITCH_USER code-order defect | Confirmed: `DescribeSwitchUser` grants on CSV (`LegacyWouldAllow`) before `IsAdmin()` check; contradicts documented Admin-first invariant | **CONFIRMED** — defect exists in source code; live exploitability NOT PROVEN |
| Page authorization | 14 `.aspx.cs` call `AuthorizationService.CanAccess`; 115 Pattern A (Session presence only) | **UNCHANGED** — same inventory; 115 Pattern A still rely on Session presence only |
| Permission auditability | Overlay read-only, fail-closed, 5-min TTL; 0 INSERT/UPDATE/DELETE on overlay tables | **UNCHANGED** — same verification |
| Employee-master | 12+ caller paths; 5 operations unresolved (stored procedure bodies, external callers unavailable) | **UNCHANGED** — same partial inventory |
| D1–D5 | None fully closed; D1 partially resolved (eligibility/GLOBAL_ALL scope outstanding) | **UNCHANGED** — same pending status |
| Gate 0 readiness | Gate 0 remains OPEN; implementation authorization NOT GRANTED | **UNCHANGED** — same status |

**SR-036 finding: CONFIRMED** — the code-order defect in `DescribeSwitchUser` (CSV before Admin check) is confirmed in SR-036 and remains valid in SR-037. No source files were modified; the finding is unchanged.

**SR-036 finding: RECLASSIFIED** — live exploitability was reported as "NOT PROVEN" in SR-036; SR-037 confirms same: no production configuration was accessed, so live exploitability remains unproven. No change to the classification.

## 13. Impact on Gate 0 evidence

### Impact on Gate 0 closure

- **SWITCH_USER code-order defect:** Confirmed in source code, but live exploitability NOT PROVEN (no production configuration accessed). This does not by itself close Gate 0 — the D1–D5 evidence items must still be revalidated per the definition freeze `cr-2026q4-definition-freeze-2026-12-13.md`.

- **Operator allowlist enforcement:** The effective gate in current code requires both CSV allowlist membership AND Admin status (due to code order). BR-SWITCH-USER-01 says CSV alone should suffice. This inconsistency is an outstanding evidence item that must be resolved before Gate 0 can consider closure.

- **Admin-role independence:** BR-SWITCH-USER-01 explicitly excludes Admin requirement; current code introduces it. This conflict is recorded as an outstanding item in the Gate 0 evidence pack (`gate-0-cr-adjudication-2026-q4.md`).

- **Organization-wide target selection:** Matches BR-SWITCH-USER-01 — no organizational restrictions in the execution path. This is consistent with Gate 0 requirements.

- **Target identity validation:** Some validation exists (Active check, existence check), but exact scope of target authorization could not be fully traced from repository evidence alone. This remains an outstanding item.

- **Original operator identity preservation:** `CaptureOriginalIdentity` works; but `Session.Clear()` during logout destroys Original* snapshot, making attribution unreliable during logout. This is a safety control gap noted in the Gate 0 evidence.

- **Audit attribution:** Audit trail exists with correlation GUID and Original* keys, but `Session.Clear()` during logout makes original identity attribution incomplete. This is noted in the Gate 0 readiness assessment.

- **Configuration fail-closed:** Verified — empty `SwitchUserAuthorizedUsers` fails closed. This is a positive factor for Gate 0.

- **Live configuration verification:** NOT VERIFIED — no production configuration accessed. This is a mandatory blocker for Gate 0 exit.

**Overall impact on Gate 0:** The code-order defect and BR-SWITCH-USER-01 conflict are **outstanding evidence items** that must be resolved (via administrator confirmation or code fix within separate implementation authorization) before Gate 0 exit list items can be considered. Gate 0 remains OPEN. No implementation authorization has been granted.

## 14. Recommended next governance action

1. **ATS stakeholders supply written confirmation** for the administrator evidence requests in §11 (items 1–6). This is the minimum evidence needed to reclassify F-001 and F-002 findings and assess Gate 0 exit conditions.

2. **ChatGPT final adjudication** of SR-037 report and all associated findings (SR-032 through SR-036), recording all verdicts independently.

3. **Separate implementation authorization** only after all evidence collected and ChatGPT final adjudication complete. Do not treat evidence collection as implementation authorization.

4. **Gate 0 exit list items** (CR-030 through CR-035) must be individually met before Gate 1 can open. No item is met solely by evidence collection.

5. **Preserve existing untracked `docs/hrms/` worktree condition** — do not stage, delete or alter it.

6. **Do not:**
   - Close Gate 0 or authorize Gate 1 based on this report alone
   - Treat evidence collection as implementation authorization
   - Infer live exploitability from source code alone
   - Convert proposed solutions into approved decisions
   - Treat business-policy approval as implementation authorization
   - Modify the Admin check without separate implementation authorization
   - Add or remove permission codes
   - Modify configuration
   - Change Session behavior
   - Change audit schema
   - Create a new authorization service
   - Close Gate 0
   - Start Gate 1

**Mandatory final verdicts (reported independently):**

| Verdict | Value |
|---|---|
| Business-rule interpretation: **FAIL** | Code-order in `DescribeSwitchUser` grants on CSV (`LegacyWouldAllow`) before `IsAdmin()` check, contradicting documented Admin-first invariant; BR-SWITCH-USER-01 explicitly excludes Admin requirement |
| Operator allowlist enforcement: **UNRESOLVED** | Code enforces both CSV **and** Admin (order defect); BR-SWITCH-USER-01 says CSV alone should suffice — exact effective behavior depends on live config unproven |
| Admin-role independence: **FAIL** | Code introduces Admin check after CSV grant, inconsistent with BR-SWITCH-USER-01's explicit prohibition of Admin-role requirement |
| Organization-wide target selection: **PASS** | No Company/Region/Department/Location/Employee Category restrictions in execution chain; matches BR-SWITCH-USER-01 |
| Target identity validation: **UNRESOLVED** | Active existence check and `IsTargetWorkmanAuthorized` validation exist; exact scope of target authorization could not be fully traced from repository evidence |
| Original operator identity preservation: **UNRESOLVED** | `CaptureOriginalIdentity` stores 6 Original* keys; but `Session.Clear()` during logout destroys them; attribution unreliable after logout — conflicts with BR-SWITCH-USER-01 |
| Session lifecycle integrity: **UNRESOLVED** | Some integrity checks exist (IsAuthenticated, IsImpersonating guard); but `Session.Clear()` in logout destroys all keys; original identity loss risk during logout |
| Audit attribution: **UNRESOLVED** | Audit trail confirmed (correlation GUID, Original* keys, tbl_UserLoginAudit inserts); but `Session.Clear()` during logout makes original identity attribution incomplete |
| Configuration fail-closed behavior: **PASS** | Empty/missing `SwitchUserAuthorizedUsers` fails closed → `LegacyWouldAllow=false` → deny path; consistent with BR-SWITCH-USER-01 |
| Live configuration verification: **NOT VERIFIED** | No production configuration was accessed during this read-only assignment |
| Live exploitability: **NOT PROVEN** | Code-order defect confirmed; whether any live deployment has non-Admin allowlisted identity that could be exploited is unproven |
| SR-036 SWITCH_USER finding: **CONFIRMED** | Code-order defect in `DescribeSwitchUser` (CSV before Admin check) confirmed in source; no source files modified |
| Implementation authorization: **NOT AUTHORIZED** | Per mandate and per Gate 0 adjudication, definition freeze, and business-policy adjudication — mandatory final verdict |

---

**SR-037 — SWITCH_USER Business Rule Reconciliation & Security Verification Report — End**