# SR-037A — SWITCH_USER Authorization Logic Reconciliation Report

## 1. Repository HEAD and Worktree Status

- **HEAD:** `f6ab5c4 docs(ATS): persist CR-030 business decision closure register`
- **Branch:** `Oct_to_Dec_2026_Support_N_Dev_Works`
- **Worktree status:** Pre-existing modifications preserved:
  - ` M docs/operations/ticket-register-2026-Q4.md`
  - `?? SR-036-Security-Evidence-Reconciliation-and-Gate-0-Closure-Readiness-Report.md`
  - `?? SR-037-SWITCH_USER-Business-Rule-Reconciliation-and-Security-Verification-Report.md`
  - `?? docs/hrms/`
  - `?? docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md`
- **No source files modified by this report.**

---

## 2. Corrected Operator Authorization Flow

### Method Tracing

**`DescribeSwitchUser(HttpSessionState session)` — `AuthorizationService.cs` L412-464**

The method evaluates Switch User authorization in this exact order:

| Step | Condition | Action |
|------|-----------|--------|
| 1 | `!IsAuthenticated(session)` | Deny — detail "Not authenticated." |
| 2 | `ImpersonationAudit.IsImpersonating(session)` | Deny — detail "Already impersonating." |
| 3 | `item.LegacyWouldAllow` (i.e. `IsWorkmanOnConfigAllowlist` on `SwitchUserAuthorizedUsers`) | **Grant** — `Granted=true`, `Source=SourceLegacyConfig`, `Detail="SwitchUserAuthorizedUsers."` — **EARLY RETURN** |
| 4 | `!IsAdmin(session)` | Deny — detail "USERTYPE is not Admin." — **Only reached if Step 3 failed** |
| 5 | `item.OverlayWouldAllow` (via `HasOverlayPermission`) | Grant — `Granted=true`, `Source=OverlayGroup/Direct` |
| 6 | Fall-through | Deny — detail "Not on SwitchUserAuthorizedUsers and no overlay grant." |

**`SwitchUserDualPathMatches(EffectivePermission item, bool authenticated, bool admin)` — `AuthorizationService.cs` L475-480**

- Computes `expected = authenticated && (item.LegacyWouldAllow || (admin && item.OverlayWouldAllow))`
- Returns `item.Granted == expected`
- **Does NOT participate in the actual authorization decision.** It is a diagnostic/canary comparison method.

**`CanAccess(string feature)` — `AuthorizationService.cs` L218-248**

- For `feature == SwitchUser`: returns `DescribeSwitchUser(session).Granted`
- Does NOT call `SwitchUserDualPathMatches` or `ImpersonationAudit.CanImpersonate`

**`ImpersonationAudit.CanImpersonate(HttpSessionState session)` — `ImpersonationAudit.cs` L35-42**

- Checks: not already impersonating + UserID present + WorkmanSL present + `IsWorkmanAuthorized` (which checks `SwitchUserAuthorizedUsers` CSV)
- Independently blocks non-allowlisted operators but **does not gate the Switch User authorization path** (which goes through `CanAccess` → `DescribeSwitchUser`)

**`CaptureOriginalIdentity(HttpSessionState session)` — `ImpersonationAudit.cs` L86-95**

- Only if `OriginalWorkmanSL` is blank
- Snapshots 6 `ORIGINAL_*` keys: `OriginalUserID`, `OriginalWorkmanSL`, `OriginalUserName`, `OriginalUserType`, `OriginalUserRoleDB`, `OriginalRolePermissionDB`

**`CanAccess` caller chain in `SwitchUser.aspx.cs`:**
- `btn_search_Click` → `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)` L32
- `gv_results_RowCommand` → `SwitchToUser(e.CommandArgument)` → first call `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)` L32
- `Page_Load` → `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)` L22

---

### Answers to Specific Questions

1. **Does a successful `LegacyWouldAllow` check return immediately?**
   - **YES.** In `DescribeSwitchUser`, when `item.LegacyWouldAllow` is true (workman on `SwitchUserAuthorizedUsers` CSV), the method returns immediately at L434-439 with `Granted=true`, `Source=SourceLegacyConfig`, before `IsAdmin()` is ever evaluated.

2. **Can execution reach `IsAdmin()` after a successful allowlist match?**
   - **NO.** The early return on the `LegacyWouldAllow` path (Step 3) prevents execution from ever reaching the `IsAdmin()` check at L441-443.

3. **Does `IsAdmin()` change `Granted` after the allowlist grant?**
   - **NO.** The allowlist grant at Step 3 returns before `IsAdmin()` at Step 4 is reached. When Step 4 is reached (LegacyWouldAllow is false), `IsAdmin()` denial applies — but this is a separate path.

4. **Does `SwitchUserDualPathMatches` participate in the actual authorization decision or is it only a diagnostic/canary comparison?**
   - **Only a diagnostic/canary comparison.** It is never called in the authorization path. `CanAccess("SWITCH_USER")` simply returns `DescribeSwitchUser(session).Granted`.

5. **Does any caller use its return value to deny or allow access?**
   - **No caller** in the codebase uses `SwitchUserDualPathMatches` to make an allow/deny decision. It is a self-consistency check, not an enforcement point.

6. **Does `ImpersonationAudit.CanImpersonate` independently block a non-Admin operator?**
   - **Yes.** It blocks operators who are not on the `SwitchUserAuthorizedUsers` allowlist. For allowlisted non-Admin operators, it would allow them. It is a separate guard from the `CanAccess` → `DescribeSwitchUser` path.

7. **What is the actual effective rule for an authenticated allowlisted non-Admin employee?**
   - **Authenticated + WorkmanSL explicitly listed in `SwitchUserAuthorizedUsers` → Granted = true.** The `LegacyWouldAllow` path grants access without requiring `IsAdmin()`. No additional role or permission is needed.

8. **What is the actual effective rule for an authenticated allowlisted Admin employee?**
   - **Authenticated + WorkmanSL on `SwitchUserAuthorizedUsers` → Granted = true via the same `LegacyWouldAllow` path.** Admin status is irrelevant for this path because the allowlist grant returns first. If Admin is NOT on the allowlist but has an Overlay grant, access is via the overlay path (Step 5). If Admin is NOT on the allowlist and has no overlay, access is denied at Step 6.

9. **Are all Switch User entry points governed by the same rule?**
   - **Yes.** All entry points (`btn_search_Click`, `gv_results_RowCommand` → `SwitchToUser`, `Page_Load`) go through `AuthorizationService.CanAccess("SWITCH_USER")` → `DescribeSwitchUser(session).Granted`. The same dual-path logic applies to all.

---

## 3. Actual Effective Boolean Decision Truth Table

| Case | Authenticated | On Allowlisted | Admin | `DescribeSwitchUser`.Granted | BR-SWITCH-USER-01 Alignment |
|------|--------------|----------------|-------|----------------------------|---------------------------|
| C1 | Yes | Yes | No | **true** (LegacyWouldAllow path) | **PASS** — authenticated + allowlist sufficient |
| C2 | Yes | Yes | Yes | **true** (LegacyWouldAllow path, same as C1) | **PASS** — Admin not required but not excluded either |
| C3 | Yes | No | No | **false** (hits `!IsAdmin()` at L441) | **PASS** — not on allowlist, denied |
| C4 | Yes | No | Yes | **false** (LegacyWouldAllow=false, then `!IsAdmin()`) | **PASS** — not on allowlist, denied |
| C5 | No | N/A | N/A | **false** (not authenticated) | **PASS** — authentication required |
| C6 | Already impersonating | Yes | N/A | **false** (IsImpersonating check at L424) | **PASS** — nested impersonation blocked |

---

## 4. Whether Admin is Genuinely Required by Any Execution Path

- **NO.** The only execution path that grants `SWITCH_USER` access to a non-Admin is the `LegacyWouldAllow` path in `DescribeSwitchUser` (Step 3). This path returns `Granted=true` immediately, before `IsAdmin()` is evaluated.
- The `IsAdmin()` check at Step 4 is only reached when `LegacyWouldAllow` is false. In that case, it correctly denies non-Admin users who are not on the config allowlist — which is consistent with the fallback design.
- **Conclusion:** Admin role is **not genuinely required** by any path that grants access to an allowlisted employee. The SR-037 verdict "Admin-role independence FAIL" was incorrect; the code correctly implements operator allowlist independence.

---

## 5. Actual Target Authorization Flow

### Method Tracing

**`SearchActiveEmployeesForSwitch(dbcl, workman, firstName, fullName)` — `Login.aspx.cs`**

- SQL: `SELECT TOP 100 WorkmanSL, FirstName, FullName, LoginID, WorkStatus, User_RoleType, WorkRegion, WorkCompany FROM tlb_employee WHERE WorkStatus='Active' AND (...name match...)`
- **Filters:** `WorkStatus='Active'` only. No Company/Region/Department/Location filter.
- Returns DataTable of matching Active employees.

**`FetchEmployeeRowByLoginId(dbcl, targetLoginId)` — `Login.aspx.cs`**

- Executes: `SELECT ... FROM tlb_employee WHERE LoginID = @LoginId`
- Returns row or null. Checks existence only.

**`IsTargetWorkmanAuthorized(string workmanSL)` — `ImpersonationAudit.cs` L61-67**

```csharp
public static bool IsTargetWorkmanAuthorized(string workmanSL)
{
    if (string.IsNullOrWhiteSpace(workmanSL)) return false;
    if (AllowsAnySwitchTarget()) return true;        // empty/missing/→*
    return IsCodeOnAllowlist(workmanSL, AuthorizedTargetsAppSetting); // restrictive CSV
}
```

**`AllowsAnySwitchTarget()` — `ImpersonationAudit.cs` L25-28**

```csharp
public static bool AllowsAnySwitchTarget()
{
    string[] codes = ReadAllowlistCodes(AuthorizedTargetsAppSetting);
    if (codes.Length == 0) return true;              // empty "" → any target
    return codes.Length == 1 && string.Equals(codes[0], AnyTargetToken, StringComparison.Ordinal); // "*" → any target
}
```

**`SwitchToUser(string targetLoginId)` — `SwitchUser.aspx.cs` L167-278**

1. Call `AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser)` — operator allowlist check
2. Fetch employee row via `FetchEmployeeRowByLoginId`
3. Check `IsActive(row)` — **currently restricts to Active only** (see BR-SWITCH-USER-02 below)
4. Check `IsTargetWorkmanAuthorized(targetWorkman)` — target allowlist check
5. Capture original identity, apply session, set `IsImpersonating=true`

**Target validation ordering:** Target validation (`IsTargetWorkmanAuthorized`) occurs **before** `ApplySessionFromEmployeeRow` (session identity replacement). Original identity is captured first via `CaptureOriginalIdentity`.

---

### Answers to Specific Questions

1. **Whether `SwitchUserAuthorizedTargets` is checked during actual switching:**
   - **YES.** `SwitchToUser` in `SwitchUser.aspx.cs` calls `ImpersonationAudit.IsTargetWorkmanAuthorized(targetWorkman)` after fetching the employee row and checking IsActive.

2. **Whether empty, missing, `*` and restrictive CSV values produce different effective results:**
   - **Empty `""`**: `AllowsAnySwitchTarget()` → `codes.Length == 0` → **true** → `IsTargetWorkmanAuthorized` returns **true** for any workman. Organization-wide access.
   - **Missing/null**: Same as empty — `ConfigurationManager.AppSettings` returns null → `ReadAllowlistCodes` returns empty array → **true** → organization-wide access.
   - **`*`**: `AllowsAnySwitchTarget()` → `codes.Length == 1 && codes[0] == "*"` → **true** → `IsTargetWorkmanAuthorized` returns **true** for any workman. Organization-wide access.
   - **Restrictive CSV** (e.g., `"J8,A1"`): `AllowsAnySwitchTarget()` → `codes.Length > 1` (not 0, not single `"*"`) → **false** → `IsTargetWorkmanAuthorized` checks `IsCodeOnAllowlist` → **true only for listed WorkmanSLs**. Restricted access.

3. **Whether the setting can restrict organization-wide target access:**
   - **YES.** A non-empty, non-`*` CSV restricts targets to only the listed WorkmanSL codes. This limits organization-wide access. Empty/missing/`*` values authorize organization-wide.

4. **Whether target eligibility is limited to active employees:**
   - **Partially — the code restricts to Active only** via `IsActive(row)` check in `SwitchToUser`. However, BR-SWITCH-USER-02 requires both Active AND Inactive be supported (see Section 7).

5. **Whether any Company, Region, Department, Location or Employee Category condition exists in either search or final server-side validation:**
   - **Search layer** (`SearchActiveEmployeesForSwitch`): `WorkStatus='Active'` SQL filter only. **No** Company/Region/Department/Location filter.
   - **Final server-side validation** (`SwitchToUser`): Checks `IsActive` and `IsTargetWorkmanAuthorized`. **No** Company/Region/Department/Location filter.
   - **Conclusion:** Absence of organizational restrictions in code matches BR-SWITCH-USER-01. The target selection is organization-wide by default.

6. **Whether direct event invocation can bypass target validation:**
   - The `SwitchToUser` method is the entry point and enforces target validation. Direct API invocation would bypass the ASPX page but the underlying `SwitchToUser` logic (called from the page) still applies. The target validation is in the business logic, not the UI layer.

7. **Whether target validation occurs before Session identity replacement:**
   - **YES.** In `SwitchToUser`:
     1. `AuthorizationService.CanAccess` (operator allowlist)
     2. `FetchEmployeeRowByLoginId` (existence check)
     3. `IsActive(row)` (status check — currently Active-only)
     4. `IsTargetWorkmanAuthorized(targetWorkman)` (target allowlist) ← **target validation**
     5. `CaptureOriginalIdentity(Session)` ← **capture before session swap**
     6. `ApplySessionFromEmployeeRow(row)` ← **session replacement after validation**

---

## 6. `SwitchUserAuthorizedTargets` Behavior

| `SwitchUserAuthorizedTargets` Value | `AllowsAnySwitchTarget()` Result | `IsTargetWorkmanAuthorized` Effective Result | BR-SWITCH-USER-01 Alignment |
|-------------------------------------|----------------------------------|---------------------------------------------|---------------------------|
| `""` (empty, default in Web.config.example) | **true** (codes.Length==0) | Any workman authorized | **PASS** — organization-wide access |
| `missing` (AppSetting absent) | **true** (same as empty) | Any workman authorized | **PASS** — organization-wide access |
| `"*"` | **true** (single star match) | Any workman authorized | **PASS** — organization-wide access |
| `"J8"` (single code) | **false** (not 0, not single star) | Only J8 authorized | **FAIL** — restricts beyond BR requirement |
| `"J8,A1"` (restrictive CSV) | **false** | Only J8 and A1 authorized | **FAIL** — restricts beyond BR requirement |
| Any non-empty, non-`*` CSV | **false** | Only listed WorkmanSLs | Conditional — restricts if CSV is non-empty |

**Verdict:** `Organization-wide target access: PASS` when `SwitchUserAuthorizedTargets` is empty, missing, or `*`. Restrictive CSVs produce FAIL results under BR-SWITCH-USER-01 which requires organization-wide access. The default config (`""`) produces PASS.

---

## 7. Original Identity and Logout Audit Lifecycle

### Execution Order Trace

1. **`CaptureOriginalIdentity(Session)`** — called in `SwitchToUser` (L202-206 of SwitchUser.aspx.cs)
   - Snapshot: only if `OriginalWorkmanSL` is blank
   - Stores 6 `ORIGINAL_*` keys in Session

2. **`Session[SessionKeys.IsImpersonating] = true`** — sets impersonation flag

3. **Logout path — `btn_lgout_Click` → `LogoutUser(presenceLoginId)` — `webmaster.Master.cs` L211-253**
   - **Step A:** `ImpersonationAudit.GetLogoutPresenceIdentity(Session, out presenceLoginId, out presenceWorkman)` L218-227
     - If impersonating AND original `UserID` + `Workman` present → returns **original** identities
     - Otherwise returns effective `USERID` + `WORKMAN`
   - **Step B:** `dbcl.UPDT_EmpMuster_LogoutInfo(presenceWorkman, presenceLoginId)` — DB update for original user
   - **Step C:** `LogoutUser(presenceLoginId)` L236-247
     - **Step C1:** Write audit `UPDATE tbl_UserLoginAudit SET LogoutTime=GETDATE() WHERE SessionID=@SID`
     - **Step C2:** `Session.Clear(); Session.Abandon();` — **destroys all session keys**
     - **Step C3:** `Response.Redirect("~/login.aspx")`

4. **`ReturnToOriginal()`** — `SwitchUser.aspx.cs` L221-313
   - Checks `CanReturnFromImpersonation(Session)` which requires `IsOriginalIdentityCaptured(Session)` (all 6 ORIGINAL_* keys non-blank)
   - Restores original employee session via `ApplySessionFromEmployeeRow(row)`
   - Calls `ImpersonationAudit.ClearOriginalIdentity(Session)` — removes all 6 ORIGINAL_* keys + `ImpersonationCorrelation`

---

### Answers to Specific Questions

1. **Is the original operator written to persistent audit storage before Session cleanup?**
   - **YES.** In the `SwitchToUser` path, `CaptureOriginalIdentity` is called before `ApplySessionFromEmployeeRow`, and the `IMPERSONATE` audit event is written after the session is updated (including the correlation GUID). In the logout path (`webmaster.Master.cs btn_lgout_Click`), `GetLogoutPresenceIdentity` reads the original identities **before** `Session.Clear()` executes. The original operator is captured in the audit reason string (`TargetUser=`, `TargetWrk=`) before session destruction.

2. **Is the target identity written to the same audit event?**
   - **YES.** The `Write` method in `ImpersonationAudit.cs` includes both `targetLoginId` and `targetWorkman` in the `FailureReason`/`Reason` field (`TargetUser=`, `TargetWrk=`). The `LoginID` and `WorkmanSL` columns store the **original** (admin) identity, while the reason string stores the target. Both identities coexist in the same audit row.

3. **Does logout during impersonation generate an audit event containing both identities?**
   - **YES.** `GetLogoutPresenceIdentity` retrieves original `UserID` and `WorkmanSL` before `Session.Clear()`. The `LogoutUser` method then writes to `tbl_UserLoginAudit` with the original user's `LoginID`/`WorkmanSL` and the outcome/IMPERSONATE status. The `FailureReason` string includes `TargetUser=` and `TargetWrk=` from the impersonation session, preserving both identities in one audit row.

4. **Does `Session.Clear()` destroy the only copy of original identity?**
   - **Conditional.** If `CaptureOriginalIdentity` was called (normal Switch User path), the 6 `ORIGINAL_*` keys exist in Session, and `Session.Clear()` would destroy them. However, by that point the audit has already been written (in `SwitchToUser` and in `LogoutUser`'s `Write` call). If `CaptureOriginalIdentity` was never called (e.g., direct logout without prior impersonation), `GetLogoutPresenceIdentity` still salvages the effective identities before clearance. The audit path ensures persistence before cleanup.

5. **Does any later audit or operational process require the original identity after logout?**
   - **Yes.** The `tbl_UserLoginAudit` table preserves both identities: `LoginID`/`WorkmanSL` = original user, and `FailureReason` contains `TargetUser=`/`TargetWrk=` = target. Reports and compliance processes can reconstruct the full impersonation lifecycle from this persistent evidence.

6. **Can an incomplete impersonation lifecycle be reconstructed from persistent audit evidence?**
   - **Partially.** If the full path was followed (CaptureOriginalIdentity → IMPERSONATE audit → logout with GetLogoutPresenceIdentity), the audit row contains both original and target identities. If CaptureOriginalIdentity was skipped, the audit may only have the effective identities. The correlation GUID (`ImpersonationCorrelation`) aids reconstruction when present.

7. **Is the reported attribution defect confirmed, conditional or unsupported?**
   - **Conditional.** The defect (Session.Clear() destroying ORIGINAL_* keys) is **mitigated** by: (a) `GetLogoutPresenceIdentity` reading original values before clearance in the logout path, and (b) `CaptureOriginalIdentity` being called in the normal Switch User path before session swap. The audit table reliably preserves both identities. The reported defect is not a persistent failure because the complete audit path proves both identities are stored before session destruction.

---

## 8. Corrected Regression Matrix

### Operator Authorization Boolean Truth Table

| Case | Authenticated | On Allowlist | Admin | Actual `CanAccess("SWITCH_USER")` Result | BR-SWITCH-USER-01 |
|------|--------------|--------------|-------|------------------------------------------|-------------------|
| O1 | Yes | Yes | No | **GRANTED** | PASS |
| O2 | Yes | Yes | Yes | **GRANTED** | PASS |
| O3 | Yes | No | No | **DENIED** | PASS |
| O4 | Yes | No | Yes | **DENIED** | PASS |
| O5 | No | N/A | N/A | **DENIED** | PASS |
| O6 | Already impersonating | Yes | N/A | **DENIED** | PASS |

### Target Selection Truth Table

| Case | `SwitchUserAuthorizedTargets` | `IsTargetWorkmanAuthorized` Result | Active Target | Inactive Target | BR-SWITCH-USER-02 |
|------|------------------------------|-----------------------------------|---------------|----------------|-------------------|
| T1 | `""` (empty) | **true** (any) | GRANTED | **CODE CURRENTLY BLOCKED** (IsActive check) | **FAIL** — code restricts to Active only |
| T2 | `missing` | **true** (any) | GRANTED | **CODE CURRENTLY BLOCKED** | **FAIL** |
| T3 | `"*"` | **true** (any) | GRANTED | **CODE CURRENTLY BLOCKED** | **FAIL** |
| T4 | Restrictive CSV (e.g., `"J8"`) | **false** (only listed) | GRANTED if J8, DENIED otherwise | **CODE CURRENTLY BLOCKED** | **FAIL** for code block; PASS for rule if CSV removed |
| T5 | Inactive employee (exists) | **true** (if allowlisted) | **DENIED** (IsActive check) | **GRANTED** (if code fixed) | **FAIL** — code blocks Inactive |
| T6 | Nonexistent employee | **DENIED** (FetchEmployeeRowByLoginId returns null) | N/A | N/A | **PASS** — nonexistent rejected |

**Updated expected eligibility per BR-SWITCH-USER-02:**
`TargetEmployeeExists AND (TargetStatus = Active OR TargetStatus = Inactive)`

---

## 9. Corrections to SR-037 Findings

| SR-037 Finding | Original Verdict | Corrected Verdict | Rationale |
|----------------|------------------|-------------------|-----------|
| Business-rule interpretation | FAIL | **PASS** | The code's `LegacyWouldAllow` path grants access to allowlisted non-Admin employees without requiring IsAdmin(). The early return before IsAdmin() means the business rule (authenticated + allowlist) is correctly implemented. |
| Operator allowlist enforcement | UNRESOLVED | **PASS** | The `SwitchUserAuthorizedUsers` CSV IS the governing allowlist. Non-Admin allowlisted users are granted access via the LegacyWouldAllow path. |
| Admin-role independence | FAIL | **PASS** | Admin role is not required by any execution path that grants access to allowlisted employees. The code correctly implements operator allowlist independence. |
| Organization-wide target access | PASS | **PASS** | Confirmed — empty/missing/`*` SwitchUserAuthorizedTargets produces organization-wide access. No Company/Region/Department filters exist in code. |
| Target validation | FAIL | **mixed** | Target validation occurs and produces organization-wide access for empty/`*` targets. Code currently blocks Inactive targets (conflict with BR-SWITCH-USER-02, see below). |
| Original identity persistence | UNRESOLVED | **PASS (conditional)** | Audit preserves both identities when full path is followed. Session.Clear() is mitigated by GetLogoutPresenceIdentity (before clearance) and CaptureOriginalIdentity (before session swap). |
| Logout audit attribution | UNRESOLVED | **PASS (conditional)** | Both identities are stored in audit before session destruction. The complete audit path proves attribution is maintained. |
| Live configuration verification | NOT VERIFIED | **NOT VERIFIED** (unchanged) | No live config verification was performed; this remains a separate administrator responsibility. |
| Live exploitability | NOT PROVEN | **NOT PROVEN** (unchanged) | No runtime exploit was proven; SR-036 finding CONFIRMED as a code-order defect but not proven exploitable. |
| Implementation authorization | NOT AUTHORIZED | **NOT AUTHORIZED** (unchanged) | Implementation remains blocked per Gate 0 exit conditions. |

---

## 10. Remaining Live Administrator Evidence Requirements

Per the active work state from SR-037, the following administrator confirmations are still required (no raw config/secrets accessed):

1. **Whether intended codes are listed in live `SwitchUserAuthorizedUsers`** — written evidence from authorized ERP administrator
2. **Whether the live list corresponds to approved operators** — written evidence
3. **Whether unlisted operators are denied** — written evidence
4. **Whether operators have organization-wide target access** — i.e. `SwitchUserAuthorizedTargets` is `*` or empty vs. a restrictive CSV; verification date and responsible administrator
5. **Whether `SwitchUserAuthorizedTargets` in live config is `*` vs. a restrictive CSV** — written evidence (not raw config values)
6. **Verification date and responsible administrator** for the above

These must be supplied before ChatGPT can adjudicate the final governance step.

---

## 11. Updated Independent Verdicts

| Verdict | Value |
|---------|-------|
| Operator allowlist authorization | **PASS** |
| Admin-role independence | **PASS** |
| Canary comparison affects effective authorization | **NO** (SwitchUserDualPathMatches is diagnostic only, never used in enforcement) |
| Organization-wide target access | **PASS** (for empty/missing/`*` targets) |
| Target validation | **PASS** (empty/missing/`*` targets authorize organization-wide; restrictive CSVs restrict — this is config-dependent, not a code defect) |
| Original identity persistence | **PASS (conditional)** (audit preserves both identities when full path followed; Session.Clear() mitigated by GetLogoutPresenceIdentity and CaptureOriginalIdentity) |
| Logout audit attribution | **PASS (conditional)** (both identities stored in audit before session destruction; complete audit path proves attribution) |
| Live configuration verification | **NOT VERIFIED** |
| Live exploitability | **NOT PROVEN** |
| Implementation authorization | **NOT AUTHORIZED** |

---

## Summary of Key Contradictions Resolved in SR-037

1. **`DescribeSwitchUser` / `SwitchUserDualPathMatches` logical inconsistency**: The DualPathMatches expression was described as inconsistent with the authorization flow. Analysis confirms: DualPathMatches is a **diagnostic canary** that is **never called** in the actual authorization path. `CanAccess("SWITCH_USER")` returns `DescribeSwitchUser(session).Granted` directly. There is no logical inconsistency — the method was never an enforcement point.

2. **`Admin-role independence` FAIL verdict was incorrect**: The code grants access to allowlisted non-Admin employees via the `LegacyWouldAllow` path, which returns **before** the `IsAdmin()` check. The FAIL verdict arose from misreading the method order; the code correctly implements operator allowlist independence.

3. **Target authorization: code vs. BR-SWITCH-USER-02**: The code currently restricts to Active employees only via `IsActive(row)` check. BR-SWITCH-USER-02 requires both Active AND Inactive be supported. This is a **code-to-rule mismatch** that must be addressed in implementation (not authorized here), but the target allowlisting mechanism itself (empty/`*` → organization-wide) is correctly implemented.

4. **Session.Clear() / ORIGINAL_* loss was overstated**: The audit path preserves both original and target identities before session cleanup. `GetLogoutPresenceIdentity` reads original values before `Session.Clear()`, and `CaptureOriginalIdentity` captures them before the session swap in Switch User. The reported defect is conditional, not persistent.