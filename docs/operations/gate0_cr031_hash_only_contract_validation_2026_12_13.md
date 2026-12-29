# Gate 0 — CR-031 hash-only password contract validation

**Reference:** SR-2026Q4-033 · **Change:** CR-031 (B-02)  
**Date:** 2026-12-13  
**Mode:** Read-only investigation and documentation  
**Implementation:** NOT AUTHORIZED

**Approved decision (authoritative input — not re-decided here):**

1. Live `ats_erp` is the canonical production stored-procedure contract. UAT `atserp_uat` is drift/reference only.
2. Target: `LoginPassword` stores **only** the approved hash. Plaintext must **never** persist in `LoginPassword_Plain` or any other field.
3. Applies to every credential write path. Authentication must validate hash only. Plaintext fallback must not remain in the **final** target state.
4. Existing plaintext requires **controlled** remediation. Do not silently hash unknown stored values.
5. Hash algorithm is **not** changed in this task. Report current algorithm and compatibility only.

---

## Executive verdict

**Current state is NOT compatible with the approved hash-only contract.**

Live SPs persist caller-supplied `LoginPassword` (and Live insert also persists `LoginPassword_Plain`) **without hashing**. Application writers mix SHA-256 Base64, plaintext, and dual-column storage. Login still accepts stored plaintext and migrates `LoginPassword` only.

**Length-heuristic classification (not cryptographic proof):** Live has a large plaintext-like population in `LoginPassword` plus hundreds of populated `_Plain` values. Forced reset / controlled remediation is required for non-hash rows. Hashing stored plaintext without validating login semantics is **not** a safe shortcut.

**B-02:** OPEN pending ChatGPT adjudication of transition (writers, fallback removal, data remediation, `_Plain` retirement).  
**Implementation:** NOT AUTHORIZED.

---

## 1. Git baseline

| Item | Value |
| --- | --- |
| Branch | `Oct_to_Dec_2026_Support_N_Dev_Works` |
| HEAD | `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` |
| Pre-existing modified | `docs/operations/ticket-register-2026-Q4.md` |
| Pre-existing untracked | Hire-to-retire pack, prior Gate 0 reports, SR-036–038 |
| This task | Creates this file only (CR-032 report is separate) |

---

## 2. Database identity

| | Live (canonical) | UAT (drift) |
| --- | --- | --- |
| `DB_NAME()` | `ats_erp` | `atserp_uat` |
| `SERVERPROPERTY('ServerName')` | `AMINRUP\MSSQLSERVER2017` | Same |
| MCP | `user-ATS-LIVE-Reader` | `user-ATS-UAT-Reader` |

Procedures were **not** executed. No credential values or hashes were selected.

---

## 3. Current hash algorithm (compatibility — not a change)

| Item | Evidence |
| --- | --- |
| Algorithm | SHA-256 (`SHA256.Create()`) |
| Encoding | UTF-8 bytes → `Convert.ToBase64String` |
| Typical stored length | **44** characters |
| Locations | `Login.aspx.cs` `HashPassword` ~1047–1053; `emp_registration.aspx.cs` `HashPassword` ~417–424 |
| SQL `HASHBYTES` | **0** Live stored procedures |
| Comparison | String equality of Base64 (not constant-time for login password) |
| Decision for ChatGPT | Keep this algorithm unless a **separate** approved CR changes it |

---

## 4. Authentication sequence (`Login.aspx.cs` `PerformLogin`)

| Step | Behavior | Lines |
| --- | --- | --- |
| Lookup | `FetchEmployeeRowByLoginId` — `WHERE LoginID = @LoginID`; reads `LoginPassword`, not `_Plain` | ~147–157, ~245 |
| Hash input | `HashPassword(pass)` UTF-8 SHA-256 Base64 | ~244 |
| Compare hash | `storedPassword == inputHashedPass` | ~263 |
| Plaintext fallback | `else if (storedPassword == pass)` | ~264 |
| Fail | Audit `InvalidPassword`; no session | ~266–270 |
| Legacy migrate | `UPDATE … SET LoginPassword=@NewHash WHERE LoginID=@ID` — **does not** clear `_Plain` | ~275–278 |
| Active check | `WorkStatus != "Active"` → blocked **after** migrate | ~281–287 |
| Password expiry | Column **selected** in fetch; **never used** to deny login | ~152 vs no other `PasswordExpiry` in this file |
| MFA | If enabled, challenge **before** session | ~289–335 |
| Session | `GrantAuthenticatedSession` → `ApplySessionFromEmployeeRow` (`USERID` = `LoginID`) | ~337, ~825–904 |

**Verified:** Successful login **can** authenticate against **plaintext** stored in `LoginPassword`.  
**Verified:** Migration leaves `LoginPassword_Plain` unchanged.  
**Verified:** Login does **not** read `_Plain`.

---

## 5. Credential path inventory (source + Live DB)

| Workflow | Source | Lines | DB object | R/W | Representation | Target | Regression |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Single registration | `emp_registration.aspx.cs` `Insert_EmplyeeMusterData` | ~427–452 | Live `SP_InsertInto_EmployeeMusterTable` | Insert | Hash → `LoginPassword`; **plain** → `@LoginPassword_Plain` | **FAIL** | New employees keep plaintext in `_Plain` |
| Bulk registration | `emp_bulkregistration.aspx.cs` `Insert_EmplyeeMusterData` | ~475–549 | Same Live insert SP | Insert | **Plain** → `@LoginPassword`; no `_Plain`; sends `@PasswordExpiry` (Live SP has no that param) | **FAIL** | Runtime param error **or** plaintext in `LoginPassword` |
| Login | `Login.aspx.cs` `PerformLogin` | ~240–278 | Direct SQL | Compare + update | Hash **or** plain; migrate hash | **FAIL** vs target (fallback present) | Removing fallback without remediating data **locks** plaintext accounts |
| Admin reset | `view_emp_mastertbldata_v2.aspx.cs` `UpdatePasswordInDB` | ~529, 592–605 | Live `USP_Update_Employee_Password_Reset` | Update | Generated **plain** `@NewPassword`; SP assigns `LoginPassword = @NewPassword` | **FAIL** | Reset then login via fallback |
| Self-service change | `homepage_v2` `UpdateLoginCredentials`; also `homepage`, `manage_profile`, `emp_pwdchange` | v2 ~1466–1472 | Direct SQL | Update | **Plain** `txt_newpass2` | **FAIL** | Old-password check is `UserPass == typed` (~1340) — **fails** if DB already hashed |
| Forgot-password | `Login.aspx.cs` OTP verify | ~1022–1035 | Direct SQL | Update | **Hash** → `LoginPassword` only | **PASS** (write) | Does not clear `_Plain` |
| Legacy migration | `PerformLogin` | ~275–278 | Direct SQL | Update | Hash only | **INCOMPLETE** vs “controlled remediation” | Leaves `_Plain` |
| Employee update v2 | `viewupdate_empmustertabledata_v2.aspx.cs` | ~263, 685, 764 | Ad-hoc `UPDATE` | Update | Writes **`LoginPassword_Plain` only** | **FAIL** | HR UI displays/edits plaintext |
| Update SP | `SP_Update_EmployeeMusterTable` | Live | No password params | — | — | N/A | — |
| Triggers | `after_employeeinsert` / `after_employeeupdate` | Live | No password columns | — | — | N/A | Prior CR-031 pack |

**Live SP search:** `LoginPassword` appears in **2** procedures: `SP_InsertInto_EmployeeMusterTable`, `USP_Update_Employee_Password_Reset`. **HASHBYTES:** 0.

**UAT drift (not governing):** UAT insert SP has no `@LoginPassword_Plain`, `@LoginPassword varchar(50)`, has `@PasswordExpiry`. Documented in `docs/operations/gate0_cr031_uat_live_contract_comparison_2026_12_13.md`.

---

## 6. Approved target compatibility matrix

| Workflow | Current behavior | Approved target | Gap | Evidence |
| --- | --- | --- | --- | --- |
| Single registration | Hash + plaintext `_Plain` via Live insert SP | Hash-only | Persist `_Plain`; SP accepts it | `emp_registration` ~451–452; Live insert definition |
| Bulk registration | Plaintext `@LoginPassword`; param shape vs Live SP | Hash-only | No hash; extra `@PasswordExpiry` | `emp_bulkregistration` ~492, 549 |
| Login | Hash **or** plaintext; migrate hash | Hash verification only | Fallback + no `_Plain` clear | `PerformLogin` ~263–278 |
| Administrator reset | Plaintext store | Hash-only | C# + USP | `UpdatePasswordInDB`; USP body |
| Self-service change | Plaintext store; old-password vs raw DB | Hash-only | Four pages | `homepage_v2` ~1340, 1472 + siblings |
| Forgot-password reset | Hash store | Hash-only | `_Plain` not cleared | `Login.aspx.cs` ~1022–1035 |
| Legacy migration | Opportunistic on login | Controlled remediation | Not inventory-based; no `_Plain` wipe | ~273–278 |
| Employee update | `_Plain` from UI | No plaintext persistence | Direct `_Plain` update | v2 ~685 |

---

## 7. Existing credential data (safe aggregates)

**Method:** `LEN(LoginPassword)` and NULL/blank counts on `_Plain`. **No** values, hashes, names, or LoginIDs retrieved.  
**Heuristic:** SHA-256 Base64 from this app is length **44**. Other lengths are **classified as unknown / likely plaintext**, not proven.

### Live `ats_erp` (n = 4,129)

| Class (heuristic) | Count | % |
| --- | ---: | ---: |
| `LoginPassword` length 44 (hash-like) | 1,468 | 35.6% |
| `LoginPassword` length ≠ 44 (likely plaintext / other) | 2,661 | 64.4% |
| `LoginPassword` NULL or blank | 0 | 0% |
| `_Plain` NULL | 3,413 | 82.7% |
| `_Plain` blank | 325 | 7.9% |
| `_Plain` populated | 391 | 9.5% |
| Length 44 **and** `_Plain` populated | 365 | 8.8% |
| Length ≠ 44 **and** `_Plain` populated | 26 | 0.6% |

Live length buckets (count only): 4–17 (2,661 rows) and 44 (1,468). Dominant non-44 length is **6** (2,071) — matches `GenerateLoginPassword` length 6.

### UAT `atserp_uat` (n = 3,531) — drift snapshot

Length 44: **4**. Length ≠ 44: **3,527**. `_Plain` populated: **0**.

### Remediation implications

| Question | Assessment |
| --- | --- |
| Hash unknown stored plaintext in place? | **Unsafe** without proving those bytes are the user’s password and that login fallback would match; length-6 generator passwords are recoverable **only** if still valid and known to operators — **not** assumed |
| Forced reset required? | **Yes** for heuristic non-44 Live rows (~2,661) and any dual-column risk (~391 `_Plain` populated) — **ChatGPT/ops** to approve campaign |
| Stale `_Plain` | Separate disclosure risk even when `LoginPassword` is hash-like (365 rows) |
| Login migration during transition | Can convert **plaintext `LoginPassword`** to hash **when user logs in with that password**; does **not** clear `_Plain`; does **not** convert accounts that never log in |
| Password expiry / MFA | Expiry **not** enforced at login; MFA runs after password success — does not replace credential remediation |

---

## 8. Findings

| ID | Sev | Problem | Evidence | Smallest future remediation (not authorized) | Regression | Acceptance | Remaining evidence |
| --- | --- | --- | --- | --- | --- | --- | --- |
| H031-01 | **P1** | Live insert SP + single registration persist `_Plain` | Live SP; `emp_registration` ~452 | Stop `_Plain` param/column writes after approval | Registration | No `_Plain` writes; hash-only `LoginPassword` | DBA deploy of Live SP change |
| H031-02 | **P1** | Bulk registration writes plaintext and mismatches Live insert params | `emp_bulkregistration` ~492, 549 | Hash + Live param set | Bulk import | Bulk rows hash-only; no extra params | Runtime test in UAT after approval |
| H031-03 | **P1** | Admin reset USP stores plaintext | USP + `UpdatePasswordInDB` | Hash in caller **or** SP after approval | Admin reset + login | Reset then login **without** plaintext fallback | Non-prod test accounts |
| H031-04 | **P1** | Self-service writes plaintext; old-password vs raw DB | Four pages | Hash write + hash old-password check | Change-password | Works for hash accounts | Same |
| H031-05 | **P1** | Login plaintext fallback | `PerformLogin` ~264 | Remove **after** data remediation | Login | Hash-only success; plaintext store fails | Inventory of remaining non-44 |
| H031-06 | **P1** | ~64% Live `LoginPassword` not length-44; 391 `_Plain` populated | Aggregates §7 | Controlled reset + `_Plain` wipe | Workforce login | Aggregates: len 44; `_Plain` empty | Operator campaign |
| H031-07 | **P2** | PasswordExpiry unused at login | `Login.aspx.cs` select only | Out of CR-031 unless scoped | Login | N/A | — |

**P0:** None claimed (no unauthenticated bypass found). Dual storage and plaintext-at-rest are **P1** under the approved contract.

---

## 9. Smallest safe remediation recommendation (design only)

**Ponytail:** Reuse existing `HashPassword` and Live insert SP surface; do not add new auth services.

Suggested **future** order (requires ChatGPT + DBA + implementation authorization):

1. Align **all writers** to hash `LoginPassword` and stop `_Plain` writes (Live SP + C#).  
2. Remediate existing non-hash and `_Plain` data via **forced reset / first-login**, not silent hash of unknown strings.  
3. Remove login plaintext fallback **last**.  
4. Keep SHA-256 UTF-8 Base64 unless a new CR approves otherwise.

---

## 10. Acceptance criteria (objective — not met)

- Live insert/reset SPs do not persist plaintext.  
- No C# writer sends plaintext to `LoginPassword` or `_Plain`.  
- Login compares hash only.  
- Safe aggregates: `_Plain` empty; `LoginPassword` length consistent with chosen hash encoding.  
- DBA sign-off on Live objects.

---

## 11. Questions for ChatGPT

1. Transition: keep login fallback until forced-reset complete, or cut over with freeze?  
2. Retire `LoginPassword_Plain` column vs leave unused?  
3. Forced-reset channel (admin USP vs forgot-password vs both)?  
4. Confirm **no** algorithm change (SHA-256 Base64)?  
5. UAT SP alignment to Live **after** Live is hash-only?

---

## 12. Evidence gaps

- IIS connection-string proof (not this session).  
- External jobs/scripts writing passwords (repo SQL scripts: no `LoginPassword` writers found except comments).  
- Length-44 is heuristic, not hash verification.  
- No live login tests (prohibited).

---

## 13. Authorization

**Implementation: NOT AUTHORIZED.**  
**Gate 0: OPEN.** **Gate 1: NO GO.**  
**B-02: OPEN pending ChatGPT adjudication.**
