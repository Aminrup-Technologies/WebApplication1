# Gate 0 — CR-031 / CR-032 target contract transition design

**Reference:** SR-2026Q4-033  
**Date:** 2026-12-13  
**Mode:** Read-only documentation (no implementation)  
**Live (canonical):** `ats_erp` · **UAT (reference):** `atserp_uat`

---

## Approved decisions (fixed)

### CR-031

- Live `ats_erp` is the canonical production stored-procedure contract.
- UAT `atserp_uat` is reference-only (environment drift, not override).
- Password storage must be **hash-only**.
- No plaintext password may be stored in **any** database field.
- **Final** authentication must **not** accept plaintext database fallback.

### CR-032

- `WorkmanSL` is the **single employee business identifier**.
- `WorkmanSL` is used for **login and employee transactions**.
- `LoginID` is **not** a separate target business identifier.
- Existing `LoginID` values and references must be **preserved** until migration dependencies are established.
- `Id` **may** remain as an internal surrogate key.

These decisions are not reopened below.

---

## Executive status

This document is a **dependency-aware transition design**. It does **not** authorize implementation, schema change, hashing cutover, fallback removal, identifier rewrite, unique indexes, or Git commits.

**Hash algorithm for the target store is not approved.** Current SHA-256/UTF-8/Base64 is **as-is evidence only**. Section 4 compares options and **recommends PBKDF2 (BCL) with per-password salt** for ChatGPT adjudication.

**Identifier roles must stay distinct during transition:**

| Role | Current | Target |
| --- | --- | --- |
| Business identifier | `WorkmanSL` (transactions) + `LoginID` (ATS00 login) | **`WorkmanSL` only** |
| Authentication identifier | Typed `LoginID` | Typed **`WorkmanSL`** |
| Session identity | `USERID` = LoginID; `WORKMAN` = WorkmanSL | `WORKMAN` = WorkmanSL; `USERID` **pending ChatGPT** (see §8) |
| Internal surrogate | `Id` (IDENTITY, heap, no PK) | **Retain `Id`** |
| Historical reference | LoginID on audit/cookie; WorkmanSL on payroll/LMS | Preserve LoginID **until** deprecation register closes |

**B-02: OPEN.** **B-03: OPEN.** **Gate 0: OPEN.** **Gate 1: NO GO.** **Implementation: NOT AUTHORIZED.**

---

## Git baseline (this task)

| Item | Value |
| --- | --- |
| Branch | `Oct_to_Dec_2026_Support_N_Dev_Works` |
| HEAD (before) | `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` |
| Pre-existing modified | `docs/operations/ticket-register-2026-Q4.md` |
| Pre-existing untracked | Prior Gate 0 reports, `docs/hrms/`, SR-036–038 |
| This task | **Creates only this file** |

---

## Evidence references (do not rewrite)

| Document | Use |
| --- | --- |
| `docs/operations/gate0_cr031_uat_live_contract_comparison_2026_12_13.md` | Live vs UAT SP contracts |
| `docs/operations/gate0_cr031_hash_only_contract_validation_2026_12_13.md` | Writers, login sequence, length aggregates |
| `docs/operations/gate0_cr032_loginid_uniqueness_2026_12_13.md` | Indexes, generator, snapshot uniqueness |
| `docs/operations/gate0_cr032_workmansl_single_identifier_validation_2026_12_13.md` | Dual-id mapping, SP/column inventory |
| Agent pack (offline) | Full Live/UAT procedure SQL fingerprints |

Runtime: .NET Framework **4.8**. Language constraint for any future code: **C# 6**. Session identity must continue to use `login.ApplySessionFromEmployeeRow` (no second session builder). New allow/deny remains `AuthorizationService` only.

---

# A. CR-031 password transition

## A.1 Current credential-state classification

**Method:** `LEN(LoginPassword)` and `_Plain` NULL/blank/populated counts. **No** password or hash values exported. Length **44** = SHA-256 Base64 **heuristic**, not cryptographic proof.

| Class | Live `ats_erp` (n=4129) | UAT (n=3531, drift) |
| --- | ---: | ---: |
| Length 44 (hash-like) | 1,468 | 4 |
| Length ≠ 44 (likely plaintext / other) | 2,661 | 3,527 |
| `_Plain` populated | 391 | 0 |
| Length 44 **and** `_Plain` populated | 365 | 0 |
| NULL/blank `LoginPassword` | 0 | 0 |

Live non-44 lengths cluster at **6** (2,071 rows) — consistent with `GenerateLoginPassword` length 6.

**Implication:** Majority of Live rows cannot be treated as already-hashed. **Silent hashing of stored strings is not a remediation strategy** (unknown whether the stored bytes are the user’s password, a truncated value, or already some other encoding).

## A.2 Writer inventory (complete known paths)

| Writer | Writes | Target hash-only |
| --- | --- | --- |
| `emp_registration.aspx.cs` `Insert_EmplyeeMusterData` | SHA-256 Base64 → `LoginPassword`; **plain** → `@LoginPassword_Plain` | FAIL |
| `emp_bulkregistration.aspx.cs` | **Plain** `@LoginPassword`; `@PasswordExpiry` vs Live insert (no that param) | FAIL |
| Live `SP_InsertInto_EmployeeMusterTable` | Persists params as supplied; `_Plain` column; **no HASHBYTES** | FAIL |
| UAT insert SP | Drift: no `_Plain` param; `@PasswordExpiry` | Ignore for production contract |
| `view_emp_mastertbldata_v2.aspx.cs` + Live `USP_Update_Employee_Password_Reset` | **Plain** `LoginPassword = @NewPassword` | FAIL |
| `Login.aspx.cs` forgot-password OTP | Hash → `LoginPassword` | PASS write; `_Plain` uncleared |
| `Login.aspx.cs` `PerformLogin` migrate | Hash → `LoginPassword`; **not** `_Plain` | INCOMPLETE |
| `homepage_v2` / `homepage` / `manage_profile` / `emp_pwdchange` | **Plain** `txt_newpass2` | FAIL |
| `viewupdate_empmustertabledata_v2.aspx.cs` | **`LoginPassword_Plain` only** | FAIL |
| `SP_Update_EmployeeMusterTable` | No password columns | N/A |
| Muster triggers | No password columns | N/A |
| SQL `HASHBYTES` in Live SPs | **0 matches** | — |

Hash **comparison** today: `Login.aspx.cs` `PerformLogin` (~263–264) hash equality **then** plaintext equality.

Self-service **old-password** check compares typed password to **raw** `LoginPassword` (e.g. `homepage_v2` ~1340) — incompatible with hashed storage.

## A.3 Legacy plaintext and mixed-field remediation

**Do not** `HASHBYTES`/`HashPassword` existing `LoginPassword` values in bulk.

| Population | Strategy |
| --- | --- |
| Length ≠ 44 | **Forced reset** (admin USP after it hashes, or forgot-password after it hashes, or first-login with known temporary password issued out-of-band). User must set a new secret they know. |
| Length 44 only, `_Plain` empty | Treat as **candidate already-hashed**; verify by login in UAT on test accounts only. Keep until algorithm change (then **re-hash on next successful login** if new algorithm chosen). |
| Length 44 **and** `_Plain` populated | After hash-path verified: **NULL `_Plain`** (data wipe of plaintext column). Do not use `_Plain` to “help” login. |
| `_Plain` populated, length ≠ 44 | Forced reset **and** wipe `_Plain`. Do not copy `_Plain` into `LoginPassword`. |

**Operator recovery:** Length-6 generated passwords may still be known to HR **only if** `_Plain` or paper process still holds them — **must not** be used as a bulk hash source in production without a documented, time-boxed, access-controlled campaign (ChatGPT/ops). Default design: **ignore `_Plain` as a migration input**; treat it as **data to destroy**.

## A.4 Password reset and recovery

| Channel | Today | Target design |
| --- | --- | --- |
| Admin reset USP | Plaintext store; login via fallback | Caller hashes **before** SP **or** SP stores hash only (Live SP change). Prefer **hash in C#** so SPs remain pass-through (matches Live “store as supplied”). |
| Forgot-password OTP | Already hashes | Keep; clear `_Plain` on same UPDATE. Lookup currently **LoginID** (CR-032 changes identifier). |
| Self-service | Plain write | Hash write; old-password via **same verify function** as login (no raw equality). |
| Email of new password | Admin reset emails/copies plaintext to user | Allowed **in transit to the user**, never persisted. |

## A.5 Authentication transition

**Phase T0 (current):** hash match OR plaintext match; migrate hash; leave `_Plain`.

**Phase T1 (writers only):** New writes hash-only; **keep** fallback so existing plaintext accounts still log in; migration **also** `LoginPassword_Plain = NULL`.

**Phase T2 (campaign):** Forced reset for remaining non-hash (re-measure length / verifier prefix — **no value dumps**).

**Phase T3 (final):** Remove plaintext branch (~264). Failed store that is not a valid hash → `InvalidPassword`.

**MFA:** Unchanged order (password success → MFA → `GrantAuthenticatedSession`). MFA OTP hashing is **separate** (`HashPassword` on OTP) — do not conflate with password algorithm change.

**PasswordExpiry:** Selected at login, **not enforced**. Out of CR-031 unless ChatGPT expands scope.

## A.6 Removal criteria — plaintext fallback

Remove `storedPassword == pass` **only when all** are true:

1. ChatGPT + DBA sign-off that Live writers no longer persist plaintext.
2. Safe aggregate: remaining non-hash `LoginPassword` count = **0** (or explicitly excepted test IDs).
3. UAT: hash-only accounts login; plaintext-stored account **fails**; MFA still works.
4. Self-service old-password works against hash.
5. Admin reset then login **without** fallback.

## A.7 Removal criteria — `LoginPassword_Plain`

1. All C#/SP writers stop sending `_Plain`.
2. Live insert SP no longer inserts `_Plain` (drop param **or** insert NULL only — DBA).
3. v2 employee edit removes `_Plain` from SELECT/UPDATE/UI.
4. Aggregate: `_Plain` NULL or blank = 100%.
5. Column drop is **optional later CR**; not required to meet “no plaintext stored” if column is all NULL and unwritable.

## A.8 Regression (password)

| Workflow | Risk if unordered |
| --- | --- |
| Single registration | Extra `_Plain` or UAT param mismatch if wrong SP |
| Bulk registration | Live param error (`@PasswordExpiry`) **and** plaintext |
| Login | Removing fallback too early → mass lockout (~64% Live) |
| MFA / Session | Break if login lookup changes in same drop as hash (CR-032 cross) |
| Password expiry UI | Homepage notifications; login gate unchanged |
| Self-service | Hash users **already** cannot verify old password |
| Switch User | Uses session after login; no password write |

## A.9 Password hashing options (.NET 4.8) — **not approved**

Repo today: `SHA256.Create` + Base64 in `Login.aspx.cs` and `emp_registration.aspx.cs`. **No** Identity `PasswordHasher`, **no** BCrypt package. `packages.config` has BouncyCastle (iText), not a password API.

| Approach | Security | Salt | Work factor | Verify / upgrade | Framework 4.8 | Operational complexity |
| --- | --- | --- | --- | --- | --- | --- |
| **SHA-256 + Base64 (current)** | Fast, unsalted, rainbow-vulnerable | None | None | Equality only; no version prefix | Native | Lowest; **column varchar(50) fits 44 chars** |
| **PBKDF2 `Rfc2898DeriveBytes` (BCL)** | Industry baseline; slow by design | Per-password, store with hash | Iteration count (configurable) | Version prefix enables later iteration bump | Native, C# 6 | Medium; **needs wider `LoginPassword` column** (Live insert param already `varchar(200)`; **table column previously documented varchar(50)** — DBA must confirm/alter) |
| **ASP.NET Identity `PasswordHasher`** | PBKDF2 wrapper, versioned | Embedded | Default iterations | Built-in upgrade on verify | Extra NuGet **not present** | Higher (new dependency) |
| **bcrypt / Argon2** | Stronger memory-hard (Argon2) | Embedded | Tunable | Library-specific | **New package**; Argon2 awkward on 4.8 | Highest; Ponytail: last resort |
| **SQL `HASHBYTES`** | Unsalted if SHA2 | None unless custom | None | Server-side | Native SQL | Splits hashing across app/DB; **rejected as primary** (app already hashes; SPs currently pass-through) |

**Recommendation (for ChatGPT — not selected):** Prefer **PBKDF2 via `Rfc2898DeriveBytes`** with a **versioned stored string** (iterations + salt + hash), **one** hash/verify pair reused by login, registration, reset, and self-service. No new DI/service layer. Do **not** keep unsalted SHA-256 as the **target** store if a password-specific KDF is approved.

**If ChatGPT retains SHA-256 Base64 as target:** still hash-only and no `_Plain`; weaker but smallest column/app delta. Must be an **explicit** adjudication.

**If ChatGPT selects PBKDF2:** existing length-44 SHA-256 rows need **on-login upgrade** (verify old SHA-256 **or** plaintext during T1, rewrite PBKDF2) **or** forced reset of **all** accounts. Dual-verifier during T1 is a security window — keep short.

---

# B. CR-032 WorkmanSL transition

## B.1 Caller inventory (condensed)

| Area | LoginID | WorkmanSL |
| --- | --- | --- |
| Login fetch / MFA / LastLogin / cookie `ATS_SavedID` / forgot-password | **Yes** | Session after auth |
| `ApplySessionFromEmployeeRow` | `USERID` | `WORKMAN` |
| Impersonation | `ORIGINAL_USERID` | `ORIGINAL_WORKMAN` |
| `GenerateLoginID` + insert SP | Generated ATS00 | User/bulk entered |
| Homepage password/profile SQL | **AND** both | **AND** both |
| Payroll, F29, bank, attendance lists | Rare | **Primary join** |
| Live SPs | 3 names (`GetEmployeeHomepageData` has **both** params; insert; reset keyed by WorkmanSL) | **32** procedures |
| Live columns named LoginID | muster, `tbl_UserLoginAudit`, view | — |
| Live columns named WorkmanSL | — | 11 tables + view (no FK) |
| JOB | — | App punch uses WorkmanSL; `tbl_jobs.Creator_Workman` |

Full file lists: prior CR-032 reports. **External ATS00 consumers: UNVERIFIED.**

## B.2 Existing record mapping

Live and UAT: **`LoginID = WorkmanSL` on 0 rows.** All LoginID `ATS%`; 0 WorkmanSL `ATS%`.

**Cannot rewrite LoginID to WorkmanSL in place** without:

- Unique WorkmanSL (snapshot OK),
- Updating **every** LoginID consumer (session, cookie, audit history policy, homepage dual-key updates),
- Communicating that the login **string users type** changes.

Historical `tbl_UserLoginAudit.LoginID` should **remain historical** (do not backfill).

## B.3 Uniqueness and generation

| Identifier | Today | Target design |
| --- | --- | --- |
| WorkmanSL | User-entered; app COUNT check; **no UNIQUE** | **Business unique** (case-insensitive per current collation unless ChatGPT says otherwise). Unique **constraint/index is implementation** — not created here. |
| LoginID | `GenerateLoginID` `MAX(Id)` + `Substring(5)` → `ATS00`+n; no lock | **Stop emitting a second business id** for **new** rows only after login accepts WorkmanSL. Options for ChatGPT: (a) store WorkmanSL also in LoginID column for new rows; (b) leave ATS00 but unused for login; (c) NULL LoginID — **likely NOT NULL today**, so (c) needs DBA. |
| Gaps | Possible | Not a business requirement unless ChatGPT adds one |

**Do not assume** restored rows can reuse WorkmanSL safely without unique enforcement.

## B.4 Login authentication transition

**T0:** `WHERE LoginID = @typed`.

**T1 (compatibility):** Resolve employee by **WorkmanSL first**, else **LoginID** (ATS00). Same password pipeline (CR-031). Prevents lockout for users who still type ATS00.

**T2:** WorkmanSL **only** after comms + UAT + measure of ATS00 logins (audit table has LoginID — may still be ATS00 until T1 writes WorkmanSL into audit **as typed or as resolved** — policy for ChatGPT).

## B.5 Forgot-password transition

Today: `txt_reset_code` treated as **LoginID**.

Target: accept **WorkmanSL**; T1 also ATS00. Email templates that print “Login ID” must switch to WorkmanSL **when** T2 starts.

## B.6 Session `USERID` transition

| Option | Meaning | Impact |
| --- | --- | --- |
| **S1 (recommended for design)** | Keep `USERID` = **LoginID column value** during dual-key window; `WORKMAN` = WorkmanSL (already) | Minimizes 150+ `Session["USERID"]` gates; login identifier can still be WorkmanSL **input** |
| **S2** | Set `USERID` = WorkmanSL | Aligns names; **breaks** any SQL `WHERE LoginID = Session USERID` until those queries switch to WorkmanSL |
| **S3** | Add no new session keys (Ponytail). Prefer S1 then later change homepage SQL to WorkmanSL-only **before** S2 |

**ChatGPT must choose S1 vs S2.** Design default pending adjudication: **S1 until LoginID column deprecation**, because homepage/profile updates use **both** keys.

## B.7 Cookie and authorization

| Item | Transition |
| --- | --- |
| `ATS_SavedID` | Today LoginID. T1: store **WorkmanSL** for new cookies; still resolve both on read. |
| `AuthorizationService` | Workman allowlists already use **WorkmanSL** — **aligned**. Do not add `WORKMAN == "J…"` page gates. |
| Impersonation | `ORIGINAL_USERID` / `ORIGINAL_WORKMAN` — keep both until S2. |

## B.8 Stored procedures and reports

- Align **Live** insert/update: still accept `@LoginID` until column remains.
- `GetEmployeeHomepageData`: keep both params until homepage callers pass WorkmanSL for both or ChatGPT drops `@LoginID`.
- Payroll/F29 already WorkmanSL — **low change**.
- Reports showing LoginID: change labels in a **later** UI CR.

## B.9 External ATS00 evidence requirements

Before T2 (WorkmanSL-only login):

1. Search mail templates, Excel, desktop shortcuts, SOPs.
2. Confirm no SSO/IdP bound to ATS00.
3. Confirm bank/contractor portals do not use LoginID.
4. If any found: compatibility window **or** mapping table (LoginID column **is** that mapping — **do not drop**).

**Until that register is complete, LoginID column stays.**

## B.10 Legacy LoginID deprecation

| Stage | LoginID column | Login input |
| --- | --- | --- |
| Now | Required NOT NULL, unique-in-practice | ATS00 |
| Dual-accept | Preserved | WorkmanSL or ATS00 |
| WorkmanSL-only login | Preserved (mapping + audit) | WorkmanSL |
| Deprecate UI | Hidden | WorkmanSL |
| Drop column | **Only after** inventory closed — **not** this CR’s implementation |

## B.11 `Id` surrogate retention

**Retain.** Used for IDENTITY, `ORDER BY Id`, `GenerateLoginID` (until generator retired). No child FKs on `Id`. Not the business identifier. PK/clustered index on `Id` is **optional DBA** work, not required for CR-032 business model.

---

# C. Proposed implementation sequence

**No code or SQL scripts.** Separate workstreams. Shared file: `Login.aspx.cs`.

## Cross-dependencies

1. **Do not** combine hash cutover **and** login-identifier cutover in one production drop.
2. Recommended order: **CR-031 T1 writers + `_Plain` stop** → **CR-031 T2 forced reset** → **CR-031 T3 fallback removal** → **CR-032 dual-accept login** → **CR-032 WorkmanSL-only** after ATS00 evidence.  
   Rationale: identifier change on a workforce still using plaintext fallback **amplifies lockout**.
3. Alternate (if ChatGPT prioritizes identity): dual-accept login **first** but **keep** password fallback until CR-031 T3.

## C.1 CR-031 sequence

| Step | Prerequisites | Affected (future) | Data | Rollback | UAT | Production | Acceptance |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 0 | ChatGPT **algorithm** + column length | DBA `LoginPassword` length if PBKDF2 | None | N/A | Confirm column | Same | Adjudication recorded |
| 1 | Step 0 | Hash/verify helpers **in existing pages** (or one existing utility class **only if** ChatGPT allows extract); all writers in A.2; Live insert/reset SPs pass-through hash | Stop new plaintext | Revert app/SP | Register, bulk, reset, self-service, forgot | After UAT | New rows hash-only; `_Plain` not written |
| 2 | Step 1 | Admin reset process | Forced reset non-hash; NULL `_Plain` | Restore from backup **only** if campaign fails — last resort | Sample accounts | Staged cohorts | Aggregates: non-hash → 0; `_Plain` empty |
| 3 | Step 2 criteria A.6 | `PerformLogin` remove plaintext | None | Redeploy previous login | Plain store fails; hash works; MFA | Same | A.6 |

## C.2 CR-032 sequence

| Step | Prerequisites | Affected (future) | Data | Rollback | UAT | Production | Acceptance |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 0 | ChatGPT unique case policy; S1 vs S2 | DBA unique on WorkmanSL **when authorized** | Snapshot recheck 0 dupes | Drop index | Insert duplicate fails | Same | Uniqueness enforced |
| 1 | Dual-accept policy | `FetchEmployeeRowByLoginId` / forgot-password / cookie read | No rewrite of LoginID | Revert login lookup | Login with WorkmanSL and ATS00 | Comms | Both succeed |
| 2 | ATS00 consumer register | Login WorkmanSL-only; cookie write WorkmanSL | No LoginID rewrite | Dual-accept binary | ATS00 fails (expected) | Same | WorkmanSL login only |
| 3 | Step 2 stable | Stop `GenerateLoginID` as second business id (new rows) | New rows only | Restore generator | New hire logs in with WorkmanSL | Same | No new ATS00-only logins |
| 4 | Full inventory | Hide LoginID UI | Column remains | UI revert | HR screens | Same | Column not dropped |

## C.3 UAT test requirements (both)

- Registration single + bulk against **Live-shaped** SPs in UAT (UAT SP drift must be **aligned to Live** before production-like UAT — DBA; UAT is reference-only for **current** drift).
- Login: hash, MFA email/TOTP, inactive account, Switch User.
- Admin reset + forgot-password + self-service.
- Payroll smoke (WorkmanSL joins) after identity change.
- **No** production credential tests on real plaintext.

## C.4 Production considerations

- Change freeze on registration during CR-031 Step 2.
- DBA: Live SP deploy **with** app deploy for insert/reset.
- Do not `ev_close` iTop; implementation tickets only after Gate 1.
- Machine keys / MFA secrets: **out of scope**.

---

# D. Risks and rollback

| Risk | Mitigation | Rollback |
| --- | --- | --- |
| Mass login failure | Fallback until A.6; dual-accept until B.9 | Previous app + SP |
| PBKDF2 vs varchar(50) truncation | Confirm column length **before** algorithm | Do not deploy hash until length OK |
| Dual LoginID/WorkmanSL confusion | Comms; T1 both | Keep ATS00 login |
| Unique WorkmanSL blocks bad data | Snapshot 0 dupes; still recheck | Don’t add index until recheck |
| Homepage `USERID` vs LoginID | Prefer session S1 | Don’t set USERID=WorkmanSL early |

---

# E. Outstanding decisions for ChatGPT

1. **Password KDF:** PBKDF2 (recommended) vs retain SHA-256 Base64 vs Identity hasher vs other.  
2. **Upgrade path** if KDF ≠ SHA-256: on-login rehash vs force-reset everyone.  
3. **`LoginPassword` column length** (DBA confirm Live/UAT).  
4. **CR-031 vs CR-032 drop order** (this design: password T3 before identity T2).  
5. **Session USERID:** S1 (keep LoginID value) vs S2 (WorkmanSL).  
6. **New-row LoginID:** copy WorkmanSL vs keep generating ATS00 unused.  
7. **WorkmanSL uniqueness** case-sensitivity.  
8. **Drop `_Plain` column** vs leave NULL.  
9. **Forced-reset owner** and cohort size.  
10. **UAT SP alignment** to Live hash-only contract (when to update UAT).

---

# F. Authorization

- **No** C#, ASPX, SQL, schema, data, config, or Git operations were performed by this task beyond creating this file.
- **B-02: OPEN.**  
- **B-03: OPEN.**  
- **Gate 0: OPEN.**  
- **Gate 1: NO GO.**  
- **Implementation: NOT AUTHORIZED.**

---

## Git after this task

| Item | Expected |
| --- | --- |
| HEAD | Unchanged `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` |
| New file | `docs/operations/gate0_cr031_cr032_transition_design_2026_12_13.md` |
| Pre-existing changes | Preserved |
