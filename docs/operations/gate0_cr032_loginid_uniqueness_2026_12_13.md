# Gate 0 — CR-032 / B-03 LoginID and WorkmanSL uniqueness investigation

**Reference:** SR-2026Q4-033 · **Change:** CR-032 (B-03)  
**Report date:** 2026-12-13  
**Mode:** Read-only metadata and aggregate SELECT (no DDL/DML on business data)  
**Extraction timestamp:** 2026-12-13 (MCP `user-ATS-UAT-Reader` / `user-ATS-LIVE-Reader`)

---

## 1. Purpose and scope

Investigate database-side and application-side enforcement of uniqueness for `LoginID` and `WorkmanSL` on `dbo.tbl_Employee_Mustertable` in owner-confirmed UAT (`atserp_uat`) and Live (`ats_erp`). **No unique index or constraint may be added as part of this task.** **No LoginID generation logic changes.**

---

## 2. Git baseline

| Item | Value |
| --- | --- |
| Branch | `Oct_to_Dec_2026_Support_N_Dev_Works` |
| HEAD | `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` (unchanged) |
| Pre-existing working tree | Preserved — not staged or committed |

---

## 3. Owner-confirmed environment mapping

| Environment | Database | Instance (owner) |
| --- | --- | --- |
| UAT | `atserp_uat` | `AMINRUP\MSSQLSERVER2017` |
| Live | `ats_erp` | `AMINRUP\MSSQLSERVER2017` |

MCP `DB_NAME()` and `SERVERPROPERTY('ServerName')` matched this mapping on 2026-12-13.

---

## 4. Column metadata (`dbo.tbl_Employee_Mustertable`)

| Column | UAT | Live |
| --- | --- | --- |
| `LoginID` | `varchar(50)`, `NOT NULL`, no default | Same |
| `WorkmanSL` | `varchar(50)`, `NOT NULL`, no default | Same |
| `Id` | `int` **IDENTITY** (`is_identity = 1`) | Same (verified UAT; Live assumed same table) |

**Note:** No **PRIMARY KEY** constraint row was returned from `sys.indexes` where `is_primary_key = 1` for this table on UAT or Live at investigation time. Identity on `Id` exists without a declared PK in metadata.

---

## 5. Indexes and unique constraints

### 5.1 Unique constraints (`sys.key_constraints`)

| Environment | Unique constraints on `tbl_Employee_Mustertable` |
| --- | --- |
| UAT | **None** returned for any column |
| Live | **None** returned for any column |

There is **no** `UNIQUE` constraint on `LoginID` or `WorkmanSL` in either database.

### 5.2 Nonclustered indexes involving `LoginID` / `WorkmanSL`

| Index | UAT | Live |
| --- | --- | --- |
| `IX_LoginID` on `LoginID` | Yes · `is_unique = 0` | Yes · `is_unique = 0` |
| `IX_emp_WorkmanSL` on `WorkmanSL` | **No** | Yes · `is_unique = 0` |
| `IX_LoginPassword` on `LoginPassword` | Yes · non-unique | Yes · non-unique |
| Other Live-only indexes | — | `IX_emp_WorkRegion`, `IX_emp_WorksiteCode`, composite query indexes including `WorkmanSL` as included column (`key_ordinal = 0`) |

**Finding:** Indexes on `LoginID` and `WorkmanSL` are **non-unique** — they support lookup only, not enforcement.

### 5.3 Triggers and LoginID

Enabled triggers `after_employeeinsert` / `after_employeeupdate` backfill worksite/role codes and numeric defaults; **no** trigger logic assigns or deduplicates `LoginID`. Disabled triggers exist (`trg_AfterInsertEmployee`, `TRG_Employee_WorkStatus_DOR_Sync`) — not active for insert uniqueness.

---

## 6. Duplicate assessment (aggregate only — no PII)

### 6.1 Row counts and distinct values

| Metric | UAT | Live |
| --- | ---: | ---: |
| Total rows | 3,531 | 4,129 |
| `LoginID` NULL | 0 | 0 |
| `LoginID` blank (`LTRIM(RTRIM) = ''`) | 0 | 0 |
| Distinct `LoginID` | 3,531 | 4,129 |
| `WorkmanSL` NULL | 0 | 0 |
| `WorkmanSL` blank | 0 | 0 |
| Distinct `WorkmanSL` | 3,531 | 4,129 |

### 6.2 Duplicate groups (`HAVING COUNT(*) > 1`)

| Column | UAT duplicate value groups | UAT rows in duplicate groups | Live duplicate value groups | Live rows in duplicate groups |
| --- | ---: | ---: | ---: | ---: |
| `LoginID` | 0 | 0 | 0 | 0 |
| `WorkmanSL` | 0 | 0 | 0 | 0 |

### 6.3 Case-sensitive duplicates (`Latin1_General_BIN2`)

| Environment | Case-sensitive duplicate `LoginID` groups |
| --- | ---: |
| UAT | 0 |

(Live not re-queried separately; default DB collation is case-insensitive; **no** case-variant duplicates observed under standard `GROUP BY`.)

**Assessment:** **Current data** in both databases is unique on `LoginID` and `WorkmanSL` at the snapshot time. **Enforcement is not guaranteed** by schema.

---

## 7. Generator and caller analysis

### 7.1 `DB_Utility_OH4Y.GenerateLoginID`

Location: `WebApplication1/bussiness/production/DB_Utility_OH4Y.cs` (approx. lines 695–718).

Algorithm (evidence):

1. `SELECT Id, LoginID FROM tbl_Employee_Mustertable WHERE Id = (SELECT MAX(Id) FROM tbl_Employee_Mustertable)`
2. Parse `LoginID.Substring(5)` as integer, add 1, format `uniqueid = "ATS00" + k`
3. If no row: `uniqueid = "ATS001"`

**Properties:**

| Topic | Assessment |
| --- | --- |
| Uniqueness check before insert | **None** — does not `SELECT` by `LoginID` |
| Transaction / isolation | **None** — read outside insert transaction |
| Coupling to `Id` vs `LoginID` | Uses **latest `Id` row’s `LoginID`**, not `MAX(LoginID)` numerically |
| Format assumption | Fixed prefix length; `Substring(5)` requires `ATS00####` pattern |
| Concurrency | **Two concurrent registrations** can read the same `MAX(Id)` row and emit the **same** `LoginID` before either insert commits — **duplicate possible** without DB unique constraint |
| Failure mode on duplicate insert | Would succeed unless a future unique index exists; today **no** unique index |

### 7.2 Callers that invoke `GenerateLoginID`

| Caller | Flow |
| --- | --- |
| `emp_registration.aspx.cs` | `GenerateLoginID` → insert SP |
| `emp_bulkregistration.aspx.cs` | `GenerateLoginID` per grid row → insert SP (sequential in page loop, not parallel threads, but still no DB lock) |

### 7.3 WorkmanSL availability

| Method | Behavior |
| --- | --- |
| `CheckWorkmanAvailabilty` / `FetchWorkman` | Compares entered workman to existing row — **application-level** check for **WorkmanSL**, not `LoginID` |
| Insert SPs | No duplicate guard on `LoginID` or `WorkmanSL` in procedure body |

### 7.4 Other LoginID writers

`LoginID` is **read-only** on `viewupdate_empmustertabledata_v2.aspx` UI. Login and profile flows use `LoginID` in `WHERE` clauses but do not generate new IDs. No database-side generator function was found for `LoginID` in this investigation scope.

---

## 8. UAT vs Live comparison

| Dimension | UAT | Live | Notes |
| --- | --- | --- | --- |
| Column types/nullability | Identical for `LoginID` / `WorkmanSL` | Same | — |
| Unique enforcement | None | None | Aligns |
| `IX_emp_WorkmanSL` | Absent | Present (non-unique) | Metadata drift only |
| Duplicate data at snapshot | 0 groups | 0 groups | Both clean **today** |
| Row count | 3,531 | 4,129 | Expected env difference |

---

## 9. Risks (P1 / P2)

| ID | Sev | Risk |
| --- | --- | --- |
| R-B03-01 | **P1** | Adding a **UNIQUE** constraint on `LoginID` or `WorkmanSL` without remediation is **low immediate risk** on current counts (0 duplicates) but requires DBA review of edge cases (blank already 0, case sensitivity policy) |
| R-B03-02 | **P1** | **Concurrent registration** can duplicate `LoginID` under current generator — latent until load or double-submit |
| R-B03-03 | **P1** | Generator tied to `MAX(Id)` not canonical numeric `LoginID` sequence — manual rows or restores could desynchronize sequence vs max login code |
| R-B03-04 | **P2** | No PK on muster table — duplicate full rows (different `Id`) theoretically possible for same business keys if app bypasses checks |
| R-B03-05 | **P2** | Bulk registration issues sequential IDs in one request; parallel users or sessions remain unprotected |

---

## 10. Evidence limitations

- Point-in-time SELECT only; no historical duplicate analysis (deleted/repurposed IDs).
- No load test or concurrent insert simulation (prohibited).
- Live case-sensitive duplicate query not run (UAT BIN2 check = 0; expectation same).
- IIS-to-database binding not independently verified (owner mapping).
- Other tables referencing `LoginID` / `WorkmanSL` (child FKs) — **not** fully mapped in this pass.

---

## 11. ChatGPT adjudication requirements

1. Decide target uniqueness enforcement (**LoginID**, **WorkmanSL**, or both) and whether uniqueness is case-sensitive.
2. Approve remediation order: data cleanse (if ever needed) → generator hardening → constraint/index → caller changes.
3. Reconcile `GenerateLoginID` algorithm with desired format and gap-free sequence policy.
4. Confirm CR-032 implementation scope vs CR-031 password contract work (separate CR).
5. DBA sign-off on metadata findings and any future DDL.

**DBA sign-off:** **PENDING** (unsigned).

---

## 12. Gate 0 B-03 status

| Checkpoint | Status |
| --- | --- |
| Database identity | **PASS** |
| Metadata / index evidence | **PASS** (no unique enforcement found) |
| Duplicate data snapshot | **PASS** (0 duplicate groups both envs) |
| Generator / concurrency analysis | **COMPLETE** (design gap documented) |
| **B-03** | **READY FOR CHATGPT ADJUDICATION** |

---

## 13. Verification queries (read-only)

Representative queries executed via MCP (abbreviated):

```sql
-- Column metadata
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'tbl_Employee_Mustertable'
  AND COLUMN_NAME IN (N'LoginID', N'WorkmanSL');

-- Duplicate groups
SELECT COUNT(*) AS duplicate_value_groups
FROM (
  SELECT LoginID FROM dbo.tbl_Employee_Mustertable
  GROUP BY LoginID HAVING COUNT(*) > 1
) d;
```

No `INSERT`/`UPDATE`/`DELETE`/DDL executed.