# Gate 0 Evidence Acquisition — CR-035 / B-06 and CR-031 / B-02

**Task ID:** ATS-G0-EVIDENCE-CR035-CR031  
**Date:** 2026-12-13  
**Mode:** READ-ONLY INVESTIGATION  
**Authority:** ChatGPT — Architecture and Scope Authority  
**Implementation authorization:** NOT GRANTED  
**iTop ticket:** Not created (prohibited by task)  
**Q4 ticket (ops register):** SR-2026Q4-033  

**Baseline Gate 0:** [gate-0-cr-adjudication-2026-q4.md](gate-0-cr-adjudication-2026-q4.md)  
**Definition freeze:** [cr-2026q4-definition-freeze-2026-12-13.md](cr-2026q4-definition-freeze-2026-12-13.md)  

**Secrets policy:** No raw machineKey values, passwords, password hashes, or connection secrets are recorded in this report. Machine keys use SHA256 fingerprint prefix (16 hex). Procedure bodies are summarized by behavior and definition fingerprints only.

---

## 1. Repository baseline and Git state

| Item | Value |
| --- | --- |
| Branch | `Oct_to_Dec_2026_Support_N_Dev_Works` |
| HEAD | `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` |
| Remote tracking | ahead 2 of `origin/Oct_to_Dec_2026_Support_N_Dev_Works` (at investigation start) |
| Pre-existing dirty tree | Untracked `docs/hrms/` only |
| Modified tracked files (start) | None |
| Staged files (start) | None |
| Actions prohibited/observed | No reset/clean/checkout/stash/stage/commit; no app/config/SQL edits |

**Referenced paths existence**

| Path | Exists? |
| --- | --- |
| `WebApplication1/Web.config.example` | Yes |
| `WebApplication1/WebApplication1.csproj` | Yes |
| `WebApplication1/Web.Debug.config` | Yes |
| `WebApplication1/Web.Release.config` | Yes |
| `scripts/security-check.py` | Yes |
| `docs/security/threat-model.md` | Yes |
| `docs/appendix/configuration.md` | Yes |
| `docs/R0_PRODUCTION_DEPLOYMENT_RUNBOOK.md` | Yes |
| `docs/database/stored-procedure-call-contracts.md` | Yes |
| `docs/EVIDENCE_GAP_REGISTER.md` | Yes (EG-001 covers missing SP bodies in repo; no CR-031-named row) |
| `docs/hrms/hire-to-retire/01|02|05_*.md` | Yes |
| Freebuff Gate 0 report file in repo | **Not found** (matches Gate 0 evidence limits) |

---

## 2. CR-035 / B-06 — Repository findings

### 2.1 Evidence matrix

| Evidence ID | Environment | Requirement | Source | Verification | Result | Limitation |
| --- | --- | --- | --- | --- | --- | --- |
| E-035-01 | Repo | Tracked machineKey declaration | `WebApplication1/Web.config.example` L63; csproj None include ~5287 | Present; fps dk=`a8c2df988847fb37` vk=`ead665b03a6a3d57` | **FAIL** (real key material tracked) | Rotation not authorized by this task |
| E-035-02 | Local | Ignored local Web.config vs example | `Web.config` gitignored (`.gitignore`); fps match example | Match True | **PASS** (local/example match — known Gate 0 fact) | Local ≠ deployed |
| E-035-03 | Build | EnsureLocalConfigFiles copy | csproj Target `EnsureLocalConfigFiles` BeforeBuild | Copies example→Web.config if missing | **PASS** (behavior verified) | Propagates tracked keys to new clones |
| E-035-04 | Build | Debug/Release transforms strip keys | `Web.Debug.config`, `Web.Release.config` | No machineKey transform | **FAIL** (no transform protection) | — |
| E-035-05 | Publish | Publish profiles prove deployed keys | `Properties/PublishProfiles/*.pubxml` | MSDeploy endpoints for UAT/Live hostnames present; no key transform | **INCOMPLETE** for deployed keys | Profiles ≠ server config |
| E-035-06 | CI/tooling | security-check covers current keys | `scripts/security-check.py` | Scans old encoded pair only; `*.config.example` not in `.config` extension scan; current fps not deny-listed | **FAIL** (coverage gap) | — |
| E-035-07 | Docs | Residual risk documented | threat-model / configuration / R0 runbook | Warn not to ship example keys to production | **PASS** (docs warn) | Does not prove servers |
| E-035-08 | Runtime config | ViewState MAC / sessionState | example + local Web.config | `enableViewStateMac` unset (framework default typically on); Session InProc; Forms auth declared but Session identity used | **PASS** (deps assessed at config level) | Deployed session mode unknown |
| E-035-09 | History | Tracked exposure history | git history of example + former Web.config | Old fps `5316980ccab38ed9`/`cf4b425202850298` once in tracked Web.config; current fps continuous in example since introduction | **FAIL** (history contains key material) | History rewrite not in scope |
| E-035-10 | UAT IIS | Deployed fingerprint inventory | Local appcmd present; no UAT site Web.config readable here | Not obtained | **INCOMPLETE** | Needs Infrastructure Administrator |
| E-035-11 | Live IIS | Deployed fingerprint inventory | Same | Not obtained | **INCOMPLETE** | Needs Infrastructure Administrator |
| E-035-12 | Infra | Web garden / LB / shared key deps | Not available locally | — | **INCOMPLETE** | Needs Infrastructure Administrator |
| E-035-13 | Infra | Backup/archive key evidence | Not available | — | **INCOMPLETE** | Needs Infrastructure Administrator |

### 2.2 Classification notes (CR-035)

- **No P0 declared for production exposure** — deployed fingerprints were **not** obtained. Per Gate 0: a confirmed deployed match to tracked/example material requires P0 security-incident assessment; that condition is **not verified** here.
- Tracked example keys + history + EnsureLocalConfigFiles seeding = **P1** verification/remediation planning items under CR-035 (already approved definition; implementation still unauthorized).
- security-check gap = **P1** tooling related to CR-035 (or park as P2 if ChatGPT prefers tooling separate) — recorded as **P1** because it fails to detect the currently tracked residual.

---

## 3. CR-035 — Infrastructure evidence availability

| Artifact | Available locally? | Status |
| --- | --- | --- |
| UAT deployed `Web.config` machineKey fingerprint | No | INCOMPLETE |
| Live deployed `Web.config` machineKey fingerprint | No | INCOMPLETE |
| IIS site / app-pool config | Not inspected against UAT/Live sites | INCOMPLETE |
| Web-garden / load-balancer shared-key settings | No | INCOMPLETE |
| Deployed sessionState mode | No | INCOMPLETE |
| Backup/archive configs | No | INCOMPLETE |
| Shared-key application dependencies beyond this ERP | No | INCOMPLETE |

**Exact artifacts required from Infrastructure Administrator (read-only):**

1. SHA256 fingerprints (not raw keys) of `machineKey` decryptionKey and validationKey from **UAT** site physical/path `Web.config` (and any transform/parent config that supplies it).  
2. Same fingerprints from **Live** site.  
3. Confirmation of site names / app-pool identity / whether multiple workers share the key.  
4. Deployed `sessionState` mode and any out-of-process providers.  
5. Statement whether example/local fps `a8c2df988847fb37` / `ead665b03a6a3d57` appear on either environment (Yes/No only).  
6. If Yes on Live or UAT → escalate **P0 security-incident assessment** (no rotation in this task).

---

## 4. CR-031 / B-02 — Application caller inventory

### 4.1 Named SP callers (C# verified)

| Caller | File / symbol | Procedure / SQL | Password handling (C# verified) | Authz |
| --- | --- | --- | --- | --- |
| Single registration | `emp_registration.aspx.cs` `Insert_EmplyeeMusterData` | `SP_InsertInto_EmployeeMusterTable` | `@LoginPassword` = SHA256 Base64 hash; `@LoginPassword_Plain` = plaintext | Session presence only |
| Bulk registration | `emp_bulkregistration.aspx.cs` `Insert_EmplyeeMusterData` | same | `@LoginPassword` = **plaintext**; **no** `@LoginPassword_Plain`; **no** HashPassword | **No Session check** on Page_Load |
| Master update v2 | `viewupdate_empmustertabledata_v2.aspx.cs` `btn_SaveAll_Click` | Ad-hoc `UPDATE` (not update SP) | Writes `LoginPassword_Plain` from UI; does **not** update `LoginPassword` | Session; `CanAccess(PayrollOverride)` for payroll tab only |
| Legacy update SP | `viewupdate_empmustertabledata.aspx.cs` (sibling) | `SP_Update_EmployeeMusterTable` | **No password parameters** | Session |
| Admin password reset | `view_emp_mastertbldata_v2.aspx.cs` `UpdatePasswordInDB` | `USP_Update_Employee_Password_Reset` | `@NewPassword` = plaintext; no C# hash | Session only |
| Login verify / migrate | `Login.aspx.cs` `PerformLogin` | Ad-hoc UPDATE | Compares hash **or** legacy plaintext; migrates to hash in `LoginPassword`; does **not** clear `_Plain` | Public |
| Login forgot-password | `Login.aspx.cs` `btn_verify_reset_Click` | Ad-hoc UPDATE | Writes **hash** to `LoginPassword` only | Public OTP |

### 4.2 Additional plaintext write paths (Gate 0 “trace every path”; outside primary five)

C# paths that UPDATE `LoginPassword` with **plaintext** UI values (verified by prior grep inventory): `homepage_v2.aspx.cs`, `homepage.aspx.cs`, `manage_profile.aspx.cs`, `emp_pwdchange.aspx.cs` — relevant to Login legacy plaintext match. Exact line audit retained as dependency for full plaintext inventory; not expanded into remediation here.

**SqlDbType:** Callers use `AddWithValue` — sizes not specified in C#.  
**Transactions:** None around these password operations.  
**CR-032 note:** LoginID uniqueness remains a **separate** HOLD; not expanded. Duplicate `WorkmanSL` UI check on single registration is not LoginID uniqueness.

---

## 5. CR-031 — Procedure evidence availability

### 5.1 Connection identity (MCP read-only)

| MCP namespace | `server_name` | `database_name` | SQL edition observed |
| --- | --- | --- | --- |
| `user-ATS-UAT-Reader` | `WIN-8H6JMQBVGP2\MSSQLSERVER2017` | `atserp_uat` | SQL Server 2017 Express |
| `user-ATS-LIVE-Reader` | `WIN-8H6JMQBVGP2\MSSQLSERVER2017` | `ats_erp` | SQL Server 2017 Express |

**Identity caution:** Both MCP readers resolve to the **same SQL instance** with different database names. Labels “UAT” / “LIVE” are namespace names plus `database_name`. This investigation does **not** independently prove that `ats_erp` is the production IIS-backed Live database versus a co-hosted copy. ChatGPT / Infrastructure / DBA must accept or challenge this identity before treating results as production-canonical.

Repo `.sql` files: **no** definitions of the three procedures (EG-001).

### 5.2 Procedure contract matrix

| Procedure | Environment | Definition available | Parameters verified (credential-related) | Credential behavior (DB verified) | Result |
| --- | --- | --- | --- | --- | --- |
| `SP_InsertInto_EmployeeMusterTable` | UAT `atserp_uat` | Yes (def fps `70b5eb26d2741ed2`) | `@LoginPassword varchar(50)`; **no** `@LoginPassword_Plain`; has `@PasswordExpiry` | INSERT maps `@LoginPassword` as supplied; **no HASHBYTES**; does **not** persist `_Plain` | **DIVERGES from Live** |
| `SP_InsertInto_EmployeeMusterTable` | LIVE `ats_erp` | Yes (def fps `b8da5ecc81263ffd`) | `@LoginPassword VARCHAR(200)`; `@LoginPassword_Plain VARCHAR(100)`; **no** `@PasswordExpiry` | INSERT maps both password params as supplied; **no HASHBYTES** | **DIVERGES from UAT** |
| `SP_Update_EmployeeMusterTable` | UAT | Yes (fps `242cac722b8cd301`) | No password params | UPDATE does not touch password columns | Compatible with legacy C# (no pwd params) |
| `SP_Update_EmployeeMusterTable` | LIVE | Yes (fps `5bddfdc8183f9a75`) | No password params | Same class of behavior; definition fps differs | Minor def drift; no pwd surface |
| `USP_Update_Employee_Password_Reset` | UAT | Yes (fps `e5ce586bd7e322be`) | `@NewPassword NVARCHAR(255)` | `LoginPassword = @NewPassword` (**plaintext store**); no HASHBYTES; no `_Plain` update | **Verified plaintext write to LoginPassword** |
| `USP_Update_Employee_Password_Reset` | LIVE | Yes (fps `49ed364b86e36b17`) | `@NewPassword NVARCHAR(255)` | Same assignment pattern; fps differs (body not byte-identical) | Same credential class |

### 5.3 Table column metadata (both DBs)

| Column | UAT | LIVE |
| --- | --- | --- |
| `LoginPassword` | varchar(50) NOT NULL | varchar(50) NOT NULL |
| `LoginPassword_Plain` | varchar(100) NULL | varchar(100) NULL |
| Index | `IX_LoginPassword` present | `IX_LoginPassword` present |

**Note:** LIVE insert SP declares `@LoginPassword VARCHAR(200)` while column is varchar(50) — truncation risk if longer values are sent (Base64 SHA256 hash length 44 fits).

---

## 6. Application caller compatibility matrix

| Caller | Against UAT insert SP | Against LIVE insert SP | Notes |
| --- | --- | --- | --- |
| Single registration (hash + `_Plain`) | **INCOMPATIBLE / RISK** — C# sends `@LoginPassword_Plain` but UAT SP has no such parameter (SQL “too many arguments” risk if this build hits this DB) | Compatible at param presence — both columns accepted; SP stores values as sent (hash + plain) | Confirms Gate 0 “callers diverge / contracts diverge” |
| Bulk registration (plain `@LoginPassword` only) | Compatible param-wise; stores **plaintext in LoginPassword** | Compatible; stores plaintext in LoginPassword; `_Plain` not set by SP | Diverges from single-registration hashing |
| Update SP callers | Compatible (no pwd) | Compatible | Password changes not via this SP |
| Update v2 ad-hoc | Bypasses SP; writes `_Plain` only | Same | Verified C#; not SP contract |
| Admin reset USP | Compatible; **DB stores plaintext in LoginPassword** | Same | C# does not hash; SP does not hash |

**Canonical contract:** **NOT SELECTED** by this investigation (Gate 0 HOLD requirement).

---

## 7. Credential data-flow matrix

| Operation | Source | Application transformation | Database target | Verified behavior |
| --- | --- | --- | --- | --- |
| Single register | Generated password | SHA256→Base64 → `@LoginPassword`; raw → `@LoginPassword_Plain` | Insert SP | C# verified; **LIVE SP persists both**; **UAT SP has no `_Plain` param** |
| Bulk register | Generated password | None (plaintext) → `@LoginPassword` | Insert SP | C# verified; SP persists `@LoginPassword` as supplied (**plaintext** if C# sent plain) |
| Master update v2 | UI `txt_plain_pass` | None | Ad-hoc UPDATE `LoginPassword_Plain` | C# verified |
| Admin reset | Generated password | None → `@NewPassword` | USP → `LoginPassword` | **C# + DB verified: plaintext stored in LoginPassword** |
| Login success migrate | Typed password | Hash compared; on legacy plain match, UPDATE hash | `LoginPassword` | C# verified; `_Plain` not cleared |
| Login forgot reset | New password | Hash → UPDATE `LoginPassword` | `LoginPassword` | C# verified; `_Plain` not touched |

---

## 8. P0 / P1 / P2 finding register

### P0 — Immediate escalation

| ID | Finding | Status |
| --- | --- | --- |
| — | Deployed UAT/Live machineKey fingerprint match to tracked/example material | **Not established** — no P0 escalation from this pass |
| — | Confirmed production data corruption from registration SP mismatch | **Not established** (compatibility risk recorded as P1) |

### P1 — Required for CR-031 / CR-035 Gate 0 progress

| ID | Problem | Evidence | File/symbol or env | Callers/deps | Risk | Smallest safe remediation recommendation | Regression | Acceptance |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| F-035-1 | Real machineKey material tracked in example + seeded by EnsureLocalConfigFiles | fps match local; git history | `Web.config.example`; csproj Target | All ViewState MAC consumers | Residual secret in VCS; clone seeding | Plan safe placeholder in example + local-only real keys (**no prod rotation** without Infra evidence) | Dev onboarding must keep EnsureLocalConfigFiles working with placeholders | Example has no real keys; security-check fails if reintroduced; local ignored config still works |
| F-035-2 | Deployed fingerprints unknown | E-035-10/11 INCOMPLETE | UAT/Live IIS | Session/ViewState | Cannot close B-06; unknown shared-key exposure | Infra Admin supplies fingerprints Yes/No vs known fps | None (read-only) | Inventory recorded; if match → P0 assessment |
| F-035-3 | security-check misses current example keys / `.config.example` | Script scan rules | `scripts/security-check.py` | CI | Silent regression of tracked keys | Extend deny-list/fingerprint checks after ChatGPT auth | CI noise | Current tracked fps would fail check |
| F-031-1 | UAT vs LIVE insert SP contracts diverge (`_Plain`, `@LoginPassword` size, `@PasswordExpiry`) | Def fps differ; param metadata | `atserp_uat` vs `ats_erp` | `emp_registration`, `emp_bulkregistration` | Wrong-env deploy breaks or silently differs | DBA provide reconciled definitions; ChatGPT adjudicate canonical contract — **do not pick here** | Registration insert | Dual-env definitions + caller matrix signed |
| F-031-2 | Single vs bulk C# credential paths diverge | Code | registration vs bulkregistration | Login | Bulk may store plaintext in `LoginPassword` | After canonical contract: align callers in non-prod first | Bulk + single hire | Both paths match adjudicated contract |
| F-031-3 | Admin reset stores plaintext in `LoginPassword` | USP assignment + C# | `USP_Update_Employee_Password_Reset`; `view_emp_mastertbldata_v2.UpdatePasswordInDB` | Login hash/plain dual path | Credential at rest weakness | Include in canonical contract adjudication; non-prod tests | Admin reset + login | Reset leaves LoginPassword in adjudicated form only |
| F-031-4 | Update v2 persists/edits `LoginPassword_Plain` via ad-hoc SQL | Code | `viewupdate_empmustertabledata_v2` | Audit/UI | Plaintext column maintained independently of hash | Include in plaintext path inventory for adjudication | Master update | Documented allow/deny of `_Plain` maintenance |
| F-031-5 | Non-production caller tests not prepared | Gate 0 exit list | — | All callers above | Cannot exit CR-031 HOLD | Prepare non-prod test matrix after contract adjudication | — | Test plan exists (execution still needs separate auth) |

### P2 — Parked

| ID | Finding |
| --- | --- |
| F-P2-1 | Forms authentication declared while Session identity used (architecture known; not CR-031/035 remediation by itself) |
| F-P2-2 | `AddWithValue` without SqlDbType sizes on registration callers |
| F-P2-3 | No transactions around password updates |
| F-P2-4 | Additional homepage/profile plaintext password UPDATE paths (inventory dependency; park until CR-031 contract) |
| F-P2-5 | Update SP definition fps differs UAT vs LIVE without password surface |

**CR-032:** Remains separate Gate 0 HOLD. Not expanded. LoginID uniqueness evidence not collected in this task.

---

## 9. Gate 0 completion matrix — B-06 and B-02

| Gate 0 exit criterion (from adjudication) | Status | Notes |
| --- | --- | --- |
| **CR-035 / B-06:** Deployed fingerprints inventoried | **INCOMPLETE** | Repo/local done; UAT/Live IIS missing |
| **CR-035 / B-06:** Safe removal of real key material from tracked example planned | **PARTIAL** | Recommendation drafted; not authorized to implement |
| **CR-035 / B-06:** ViewState and authentication dependencies assessed | **PASS** (config-level) | Deployed session mode still INCOMPLETE |
| **CR-035 / B-06:** Production rotation unauthorized unless exposure escalation | **PASS** (constraint observed) | No rotation performed |
| **CR-031 / B-02:** Both databases re-read | **PASS** (MCP DBs as identified) | Identity caveat on “Live” label |
| **CR-031 / B-02:** Plaintext paths traced | **PASS** (primary + noted extras) | Full line-by-line for every profile page may still deepen |
| **CR-031 / B-02:** Canonical contract adjudicated | **INCOMPLETE** | Reserved to ChatGPT — not selected here |
| **CR-031 / B-02:** Non-production caller tests prepared | **INCOMPLETE** | Not prepared in this task |
| **CR-031 / B-02:** Neither DB chosen as canonical inside HOLD | **PASS** | Observed |

---

## 10. Missing evidence and responsible owner

| Missing evidence | Owner role |
| --- | --- |
| UAT/Live IIS machineKey fingerprints (Yes/No vs repo fps) | Infrastructure Administrator |
| Confirmation `ats_erp` on shared instance is production Live | Infrastructure Administrator + DBA |
| Deployed sessionState / web-garden / LB shared-key statement | Infrastructure Administrator |
| Signed canonical registration password contract (hash vs plain vs dual-column) | ChatGPT (Architecture) after DBA pack |
| Scripted non-prod caller test plan execution pack | QA / Dev (after adjudication) — prep only |
| Freebuff independent report file in repo | Freebuff / Documentation (optional persistence) |

---

## 11. ChatGPT adjudication queue

1. Accept or reject MCP identity: is `ats_erp` on `WIN-8H6JMQBVGP2\MSSQLSERVER2017` authoritative Live for Gate 0 CR-031?  
2. Do **not** select UAT or Live insert SP as canonical without explicit adjudication (HOLD intact).  
3. Order Infra fingerprint collection for CR-035 before any example-key scrub commit authorization.  
4. If Infra reports deployed fps match tracked example → open **P0 security-incident assessment** (still no automatic rotation).  
5. Keep CR-032 separate.  
6. Gate 0 remains **OPEN**; Gate 1 remains **NO GO**; implementation remains **NOT GRANTED**.

---

## 12. Integrity confirmation (this task)

| Check | Result |
| --- | --- |
| Application `.cs` / `.aspx` / `.config` / `.sql` / csproj modified by this task | **No** |
| Database writes | **No** (definitions/describe only) |
| Machine keys changed | **No** |
| Secrets printed in this report | **No** (fingerprints / behavior only) |
| Pre-existing `docs/hrms/` untracked tree preserved | **Yes** |
| New file created | This investigation report only (+ Q4 register row for SR-2026Q4-033) |

---

**Final declaration:** Investigation only. ChatGPT retains all architecture, scope, remediation, Gate 0 and Gate 1 decision authority.
