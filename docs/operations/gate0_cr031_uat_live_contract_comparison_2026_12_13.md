# Gate 0 — CR-031 / B-02 UAT vs Live registration password contract comparison

**Reference:** SR-2026Q4-033 · **Change:** CR-031 (B-02)  
**Report date:** 2026-12-13  
**Mode:** Read-only verification and permanent evidence (no implementation)  
**Extraction timestamps:** Procedure pack `2026-12-13T21:25:05+05:30`; this report assembly `2026-12-13` (Cursor session)

---

## 1. Purpose and scope

Document independently verified UAT (`atserp_uat`) and Live (`ats_erp`) definitions and behavior for:

1. `dbo.SP_InsertInto_EmployeeMusterTable`
2. `dbo.SP_Update_EmployeeMusterTable`
3. `dbo.USP_Update_Employee_Password_Reset`

Cross-check against application callers cited in the CR-031 scope. **No canonical password contract is selected.** No procedures were executed. No application or database changes were made.

---

## 2. Git baseline

| Item | Value |
| --- | --- |
| Branch | `Oct_to_Dec_2026_Support_N_Dev_Works` |
| HEAD (start/end) | `f6ab5c4ffffecfe7c29f4d0c079bed66ad47e32e` |
| Pre-existing dirty tree | Preserved (not staged/committed) |
| Modified | `docs/operations/ticket-register-2026-Q4.md` |
| Untracked (unchanged) | `docs/hrms/`, `docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md`, SR-036/037/037A/038 reports |
| Files created by this task | This file only (CR-032 report is separate) |

---

## 3. Owner-confirmed environment mapping

| Environment | Database | SQL Server instance (owner-confirmed) |
| --- | --- | --- |
| UAT | `atserp_uat` | `AMINRUP\MSSQLSERVER2017` |
| Live / Production | `ats_erp` | `AMINRUP\MSSQLSERVER2017` |

**Note:** Owner confirmation ties each database to the respective UAT/Live IIS application. This report does **not** include independent IIS `connectionStrings` or `appcmd` evidence (elevated access not available in prior sessions).

---

## 4. Independently verified database identity

| Check | UAT | Live | Status |
| --- | --- | --- | --- |
| MCP reader namespace | `user-ATS-UAT-Reader` | `user-ATS-LIVE-Reader` | — |
| `DB_NAME()` | `atserp_uat` | `ats_erp` | **PASS** |
| `@@SERVERNAME` | `WIN-8H6JMQBVGP2\MSSQLSERVER2017` | Same | **PASS** |
| `SERVERPROPERTY('ServerName')` | `AMINRUP\MSSQLSERVER2017` | Same | **PASS** |
| Edition | Express Edition (64-bit) 14.0.2037.2 | Same | **PASS** |
| DBA instance identity sign-off | — | — | **PENDING** |

**Overall database identity:** **PASS** (MCP + owner mapping); **DBA instance sign-off INCOMPLETE**.

**Verification method:** MCP `execute_query` / `describe_stored_procedure`; definitions via `sys.sql_modules` retrieved into offline pack `C:\Users\ANMOL\.cursor\projects\c-Users-ANMOL-Source-Repos-WebApplication1\agent-tools\CR031-DBA-EvidencePack-2026-12-13\`.

---

## 5. Procedure comparisons (UAT vs Live)

### 5.1 Summary matrix

| Procedure | UAT modify_date | Live modify_date | Param count | SHA-256 (normalized def) | Match? |
| --- | --- | --- | ---: | --- | --- |
| `SP_InsertInto_EmployeeMusterTable` | 2022-07-21 | 2026-02-12 | 44 vs 48 | `f11104ea…` vs `6634053a…` | **NO** |
| `SP_Update_EmployeeMusterTable` | 2026-02-12 | 2026-02-12 | 29 vs 29 | `374fb7a8…` vs `c31f2f8f…` | **NO** |
| `USP_Update_Employee_Password_Reset` | 2026-02-15 | 2026-02-13 | 3 vs 3 | `d83f9804…` (identical) | **YES** |

Full fingerprints and parameter catalogs: see evidence pack `MANIFEST.md`.

**Overall procedure comparison:** **FAIL** (material divergence on insert and update; reset aligned).

---

### 5.2 `SP_InsertInto_EmployeeMusterTable`

#### Identity

| | UAT | Live |
| --- | --- | --- |
| Server (property) | `AMINRUP\MSSQLSERVER2017` | Same |
| Database | `atserp_uat` | `ats_erp` |
| Object | `dbo.SP_InsertInto_EmployeeMusterTable` | Same |

#### Password-related reconciliation

| Topic | UAT | Live |
| --- | --- | --- |
| `@LoginPassword` | `varchar(50)` | `varchar(200)` |
| `@LoginPassword_Plain` | **Absent** | `varchar(100)` — inserted to `LoginPassword_Plain` |
| `@PasswordExpiry` | **Input parameter** (`smalldatetime`) | **No parameter** — set in INSERT as `DATEADD(DAY, 90, GETDATE())` |
| Hashing in SP | None — stores `@LoginPassword` as supplied | None — stores `@LoginPassword` and `@LoginPassword_Plain` as supplied |
| `HASHBYTES` / encryption | Not used | Not used |
| Transaction / error handling | Single `INSERT`; no `TRY/CATCH` | `BEGIN TRY` / `TRAN` / post-insert `UPDATE`s / `COMMIT`; `CATCH` rolls back and `RAISERROR` |
| Post-insert logic | None in SP | Default numeric fields; `OTMultiplier` case on `FixedSalary_YesNo` |
| Extra params (Live only) | — | `@SkillCategoryDB`, `@SkillDesignationDB`, `@UserRoleDB`, `@RolePermissionDB` (`varchar(50)`) |
| Result sets | None (`SET NOCOUNT ON`) | None on success; error via `RAISERROR` |
| Tables touched | `tbl_Employee_Mustertable` INSERT | Same + conditional UPDATEs on same table by `@WorkmanSL` |

#### Referenced columns (insert)

Shared core employee columns; Live additionally writes `LoginPassword_Plain`, `SkillCategoryDB`, `SkillDesignationDB`, `UserRoleDB`, `RolePermissionDB`, and computes `PasswordExpiry` in SQL.

#### Enabled triggers (password columns not targeted)

`after_employeeinsert` / `after_employeeupdate` on `tbl_Employee_Mustertable` backfill worksite/role codes and defaults — **no** `LoginPassword` / `LoginPassword_Plain` updates. Bodies and per-env SHA-256 in evidence pack `triggers/`.

#### Complete definitions

See **Appendix A** (UAT) and **Appendix B** (Live).

---

### 5.3 `SP_Update_EmployeeMusterTable`

#### Password behavior

Neither environment exposes password parameters. Updates are keyed by `@WorkmanSL` only.

#### Material parameter difference

| Parameter | UAT type | Live type |
| --- | --- | --- |
| `@UserRoleDB` | `int` | `varchar(50)` |
| `@RolePermissionDB` | `int` | `varchar(50)` |

All other listed parameters match in name and scalar types per MCP metadata.

#### Behavior

Single `UPDATE tbl_Employee_Mustertable … WHERE WorkmanSL = @WorkmanSL`; `TRY/CATCH` + transaction on both; no result set on success.

#### Complete definitions

See **Appendix C** (UAT) and **Appendix D** (Live).

---

### 5.4 `USP_Update_Employee_Password_Reset`

#### Identity and parity

Definitions are **byte-identical** (normalized SHA-256 `d83f9804c76e141260e31a5cfa649ec4dfee487b599cce1a76b952bb060e72b5` on both databases).

#### Parameters

| # | Name | Type | Direction | Default |
| ---: | --- | --- | --- | --- |
| 1 | `@WorkmanSL` | `varchar(50)` | IN | — |
| 2 | `@NewPassword` | `nvarchar(255)` | IN | — |
| 3 | `@UpdatedBy` | `varchar(50)` | IN | `'ADMIN'` |

#### Password persistence

`LoginPassword = @NewPassword` (direct assignment, **no hashing**). Also sets `PasswordExpiry = DATEADD(DAY, 90, GETDATE())`, `LastLogin = NULL`, `LoginStatus = 0`.

#### Results

On success: `SELECT 1 AS Result, 'Password has been reset successfully.' AS Message`. On failure: `SELECT 0 AS Result, ERROR_MESSAGE() AS Message`. Transactional `TRY/CATCH`.

#### Complete definition

See **Appendix E** (same on UAT and Live).

---

## 6. Application caller compatibility matrix

| Caller | SP / path | Password / expiry behavior | UAT insert SP | Live insert SP | UAT update SP | Live update SP | Reset USP |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `emp_registration.aspx.cs` | Insert SP | SHA-256 Base64 → `@LoginPassword`; plain → `@LoginPassword_Plain`; **no** `@PasswordExpiry` | **FAIL** — extra Live params; missing UAT `@PasswordExpiry` | **PASS** (shape) if DB has columns | N/A | N/A | N/A |
| `emp_bulkregistration.aspx.cs` | Insert SP | Plaintext `@LoginPassword`; `@PasswordExpiry` supplied; **no** `_Plain` / DB role params | **PASS** (shape) | **FAIL** — missing `_Plain`, DB params, `@PasswordExpiry` | N/A | N/A | N/A |
| `viewupdate_empmustertabledata_v2.aspx.cs` | Ad-hoc `UPDATE` | Sets `LoginPassword_Plain` only (`@LPP`); not insert/update SP | N/A | N/A | N/A | N/A | N/A |
| `viewupdate_empmustertabledata.aspx.cs` (v1) | Update SP | No password params; `@UserRoleDB` / `@RolePermissionDB` as **string** from dropdown | N/A | N/A | **RISK** — UAT SP expects **INT** | **PASS** (varchar) | N/A |
| `view_emp_mastertbldata_v2.aspx.cs` | Reset USP | Plaintext `@NewPassword` (generated prefix + random) | N/A | N/A | N/A | N/A | **PASS** (contract) — **conflicts** with `Login.aspx.cs` hash login for same column |
| `Login.aspx.cs` | Direct SQL | Compares hash vs `LoginPassword`; legacy plain migrate to hash | N/A | N/A | N/A | N/A | N/A (different path than reset USP) |

**Overall caller compatibility:** **FAIL** — repository simultaneously encodes Live-oriented single registration, UAT-oriented bulk registration, plaintext reset USP, and hashed login/self-service updates.

---

## 7. Definition fingerprints and verification method

| Artifact | Method |
| --- | --- |
| Normalized SHA-256 | Definition text from `sys.sql_modules` / MCP describe; normalized per evidence pack (line endings / trim) — see `MANIFEST.md` |
| Parameter metadata | `describe_stored_procedure` JSON in `raw-json/` |
| Procedures not executed | Confirmed — metadata and static analysis only |
| Offline copies | `agent-tools/CR031-DBA-EvidencePack-2026-12-13/procedures/*.sql` |

---

## 8. P1 / P2 findings and risks

| ID | Sev | Finding | Risk |
| --- | --- | --- | --- |
| F-B02-01 | **P1** | Insert SP contract diverges: password column lengths, plain-text param, expiry param vs computed expiry, Live-only DB key params, transactional post-updates | Wrong-environment deployment causes runtime parameter errors or silent wrong password storage |
| F-B02-02 | **P1** | No hashing in any of the three SPs; reset USP writes plaintext to `LoginPassword` while `Login.aspx.cs` validates hashed values | Password reset may break login until manual fix; inconsistent credential semantics |
| F-B02-03 | **P1** | `emp_registration` vs `emp_bulkregistration` target different insert contracts | Same repo build cannot be correct for both UAT and Live insert SPs without environment-specific branching (not adjudicated here) |
| F-B02-04 | **P2** | Update SP `@UserRoleDB` / `@RolePermissionDB` **INT (UAT)** vs **varchar (Live)** vs v1 caller sending strings | Type coercion or failed updates on v1 path depending on environment |
| F-B02-05 | **P2** | v2 employee edit updates `LoginPassword_Plain` only via ad-hoc SQL | Drift between plain and hashed `LoginPassword` depending on edit/reset/login paths |
| F-B02-06 | **P2** | Enabled insert/update triggers differ by environment (fingerprints differ Live vs UAT) | Ancillary column backfill may diverge after registration (not password columns) |

---

## 9. Missing evidence and limitations

- DBA **instance** identity sign-off (`AMINRUP\MSSQLSERVER2017` vs `@@SERVERNAME`) — **PENDING**.
- IIS / deployed `Web.config` connection string proof per environment — **not collected** (permission).
- Which IIS site(s) were actually exercised against each DB at runtime — **not verified** here (owner mapping only).
- Dynamic SQL / linked-server paths bypassing these SPs — **not exhaustively traced** beyond cited callers.
- Procedure execution plans, runtime truncation of `varchar(50)` hash into Live `varchar(200)` column — **not executed**.
- Canonical contract decision — **explicitly out of scope** (ChatGPT adjudication).

---

## 10. DBA review and sign-off

| Field | Value |
| --- | --- |
| Reviewer | _Unsigned_ |
| Role | DBA / database owner |
| Instance confirmation (`AMINRUP\MSSQLSERVER2017`) | **PENDING** |
| Procedure definitions reviewed | **PENDING** |
| UAT/Live drift acknowledged | **PENDING** |
| Signature / date | **PENDING** |

**DBA sign-off status:** **PENDING** (do not treat as approved).

---

## 11. Gate 0 B-02 status

| Checkpoint | Status |
| --- | --- |
| Database identity | **PASS** (MCP); DBA instance **INCOMPLETE** |
| Procedure comparison | **FAIL** (insert/update diverge) |
| Caller compatibility | **FAIL** |
| DBA sign-off | **PENDING** |
| **B-02** | **READY FOR CHATGPT ADJUDICATION** |

---

## 12. Evidence references

| Reference | Location |
| --- | --- |
| DBA evidence pack manifest | `agent-tools/CR031-DBA-EvidencePack-2026-12-13/MANIFEST.md` |
| Procedure SQL artifacts | Same folder `procedures/` |
| Trigger SQL artifacts | Same folder `triggers/` |
| Prior combined Gate 0 note (not modified) | `docs/operations/gate0-evidence-cr035-cr031-2026-12-13.md` |
| Application callers | `WebApplication1/bussiness/production/*.aspx.cs`, `WebApplication1/Login.aspx.cs` |

---

## Appendix A — UAT `SP_InsertInto_EmployeeMusterTable` (full definition)

Retrieved from `atserp_uat` · `modify_date` 2022-07-21 · SHA-256 `f11104eab7784d7167a1125f85ca8cd46a3117dee782b716fadbbce6d9d23001`

```sql
-- =============================================
-- Author:		Kaushik
-- Create date: 24-04-2021
-- Description:	This SP will be used to Insert Data into the Employee Muster Table -- Bulk Upload
-- =============================================
CREATE PROCEDURE [dbo].[SP_InsertInto_EmployeeMusterTable] 
	-- Add the parameters for the stored procedure here
	@WorkStatus varchar(50),
	@LoginID varchar(50),
	@LoginPassword varchar(50),
	@WorkCountry varchar(50),
	@WorkState varchar(50),
	@WorkRegion varchar(50),
	@WorkCompany varchar(50),
	@WorkmanSL varchar(50),
	@FirstName varchar(50),
	@MiddleName varchar(50),
	@LastName varchar(50),
	@FullName varchar(100),
	@Fathername varchar(50),
	@BloodGroup varchar(5),
	@MobileNo varchar(10),
	@DOB date,
	@Qualification varchar(100),
	@DOJ date,
	@WorkSite varchar(50),
	@Worksite_Code varchar(50),
	@SkillCategory varchar(50),
	@SkillDesignation varchar(50),
	@User_RoleType varchar(50),
	@Role_Permission varchar(50),
	@WorkHours int,
	@OTFactor int,
	@SafetyPassNo varchar(50),
	@SafetyPassExpiry date,
	@GatePassNo varchar(50),
	@GatePassExpiry date,
	@PVExpiry date,
	@UANNo varchar(50),
	@ESICNo varchar(50),
	@Payment_Bank varchar(50),
	@Payment_Account varchar(50),
	@Payment_IFSC varchar(50),
	@BankBranch varchar(50),
	@RegistrationType varchar(50),
	@Registered_ByName varchar(50),
	@Registered_ByWRK varchar(5),
	@LoginStatus int,
	@LastLogin smalldatetime,
	@LastLogout smalldatetime,
	@PasswordExpiry smalldatetime
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	INSERT INTO tbl_Employee_Mustertable(WorkStatus,LoginID,LoginPassword,WorkCountry,WorkState,WorkRegion,WorkCompany,WorkmanSL,FirstName,MiddleName,LastName,FullName,Fathername,BloodGroup,MobileNo,DOB,Qualification,DOJ,WorkSite,Worksite_Code,SkillCategory,SkillDesignation,User_RoleType,Role_Permission,WorkHours,OTFactor,SafetyPassNo,SafetyPassExpiry,GatePassNo,GatePassExpiry,PVExpiry,UANNo,ESICNo,Payment_Bank,Payment_Account,Payment_IFSC,BankBranch,RegistrationType,Registered_ByName,Registered_ByWRK,LoginStatus,LastLogin,LastLogout,PasswordExpiry)
	VALUES (@WorkStatus, @LoginID, @LoginPassword, @WorkCountry, @WorkState, @WorkRegion, @WorkCompany, @WorkmanSL, @FirstName, @MiddleName, @LastName, @FullName, @Fathername, @BloodGroup, @MobileNo, @DOB, @Qualification, @DOJ, @WorkSite, @Worksite_Code, @SkillCategory, @SkillDesignation, @User_RoleType, @Role_Permission, @WorkHours, @OTFactor, @SafetyPassNo, @SafetyPassExpiry, @GatePassNo, @GatePassExpiry, @PVExpiry, @UANNo, @ESICNo, @Payment_Bank, @Payment_Account, @Payment_IFSC,@BankBranch, @RegistrationType, @Registered_ByName, @Registered_ByWRK,@LoginStatus,@LastLogin,@LastLogout,@PasswordExpiry)
END
```

---

## Appendix B — Live `SP_InsertInto_EmployeeMusterTable` (full definition)

Retrieved from `ats_erp` · `modify_date` 2026-02-12 · SHA-256 `6634053a2e7fcaf18a1c8d67e0b9f6a33d14e26f0990a497e8a40d3ddb4875ec`

```sql
CREATE PROCEDURE [dbo].[SP_InsertInto_EmployeeMusterTable] 
(
    -- 1. STANDARD FIELDS
    @WorkStatus VARCHAR(50),
    @LoginID VARCHAR(50),
    @LoginPassword VARCHAR(200),
    @LoginPassword_Plain VARCHAR(100),
    @WorkCountry VARCHAR(50),
    @WorkState VARCHAR(50),
    @WorkRegion VARCHAR(50),
    @WorkCompany VARCHAR(50),
    @WorkmanSL VARCHAR(50),
    @FirstName VARCHAR(50),
    @MiddleName VARCHAR(50),
    @LastName VARCHAR(50),
    @FullName VARCHAR(100),
    @Fathername VARCHAR(50),
    @BloodGroup VARCHAR(5),
    @MobileNo VARCHAR(10),
    @DOB DATE,
    @Qualification VARCHAR(100),
    @DOJ DATE,
    @WorkSite VARCHAR(50),
    @Worksite_Code VARCHAR(50),
    
    -- 2. TEXT VALUES (For Display/History)
    @SkillCategory VARCHAR(50),
    @SkillDesignation VARCHAR(50),
    @User_RoleType VARCHAR(50),
    @Role_Permission VARCHAR(50),

    -- 3. [NEW] ID VALUES (Passed directly from Code Behind)
    @SkillCategoryDB VARCHAR(50),     -- From ddlSkillCategory.SelectedValue
    @SkillDesignationDB VARCHAR(50),  -- From ddlSkillDesignation.SelectedValue
    @UserRoleDB VARCHAR(50),                  -- From ddlEmployeeType.SelectedValue
    @RolePermissionDB VARCHAR(50),            -- From ddlRolePermissions.SelectedValue

    -- 4. OTHER FIELDS
    @WorkHours INT,
    @OTFactor INT,
    @SafetyPassNo VARCHAR(50),
    @SafetyPassExpiry DATE,
    @GatePassNo VARCHAR(50),
    @GatePassExpiry DATE,
    @PVExpiry DATE,
    @UANNo VARCHAR(50),
    @ESICNo VARCHAR(50),
    @Payment_Bank VARCHAR(50),
    @Payment_Account VARCHAR(50),
    @Payment_IFSC VARCHAR(50),
    @BankBranch VARCHAR(50),
    @RegistrationType VARCHAR(50),
    @Registered_ByName VARCHAR(50),
    @Registered_ByWRK VARCHAR(5),
    @LoginStatus INT,
    @LastLogin SMALLDATETIME,
    @LastLogout SMALLDATETIME
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- SINGLE INSERT STATEMENT (Optimized)
        INSERT INTO tbl_Employee_Mustertable
        (
            WorkStatus, LoginID, LoginPassword, LoginPassword_Plain,
            WorkCountry, WorkState, WorkRegion, WorkCompany,
            WorkmanSL, FirstName, MiddleName, LastName, FullName,
            Fathername, BloodGroup, MobileNo, DOB, Qualification, DOJ,
            WorkSite, Worksite_Code, SkillCategory, SkillDesignation,
            User_RoleType, Role_Permission,
            
            -- [NEW] Mapped Columns
            SkillCategoryDB, SkillDesignationDB, UserRoleDB, RolePermissionDB,

            WorkHours, OTFactor,
            SafetyPassNo, SafetyPassExpiry,
            GatePassNo, GatePassExpiry, PVExpiry,
            UANNo, ESICNo,
            Payment_Bank, Payment_Account, Payment_IFSC, BankBranch,
            RegistrationType, Registered_ByName, Registered_ByWRK,
            LoginStatus, LastLogin, LastLogout,
            PasswordExpiry
        )
        VALUES
        (
            @WorkStatus, @LoginID, @LoginPassword, @LoginPassword_Plain,
            @WorkCountry, @WorkState, @WorkRegion, @WorkCompany,
            @WorkmanSL, @FirstName, @MiddleName, @LastName, @FullName,
            @Fathername, @BloodGroup, @MobileNo, @DOB, @Qualification, @DOJ,
            @WorkSite, @Worksite_Code, @SkillCategory, @SkillDesignation,
            @User_RoleType, @Role_Permission,

            -- [NEW] Direct Insert of IDs
            @SkillCategoryDB, @SkillDesignationDB, @UserRoleDB, @RolePermissionDB,

            @WorkHours, @OTFactor,
            @SafetyPassNo, @SafetyPassExpiry,
            @GatePassNo, @GatePassExpiry, @PVExpiry,
            @UANNo, @ESICNo,
            @Payment_Bank, @Payment_Account, @Payment_IFSC, @BankBranch,
            @RegistrationType, @Registered_ByName, @Registered_ByWRK,
            @LoginStatus, @LastLogin, @LastLogout,
            DATEADD(DAY, 90, GETDATE()) -- Password Expiry
        );

        ----------------------------------------------------
        -- DEFAULT NUMERIC FIELDS (Handling NULLs)
        ----------------------------------------------------
        UPDATE tbl_Employee_Mustertable
        SET
            Advance = ISNULL(Advance,0),
            Rem_Advance = ISNULL(Rem_Advance,0),
            Cur_Advance = ISNULL(Cur_Advance,0),
            Fines = ISNULL(Fines,0),
            Rem_Fines = ISNULL(Rem_Fines,0),
            Cur_Fines = ISNULL(Cur_Fines,0),
            Others = ISNULL(Others,0),
            Rem_Others = ISNULL(Rem_Others,0),
            Cur_Others = ISNULL(Cur_Others,0)
        WHERE WorkmanSL = @WorkmanSL;

        ----------------------------------------------------
        -- OT MULTIPLIER LOGIC
        ----------------------------------------------------
        -- Note: If FixedSalary_YesNo is not passed, this defaults to 'Basic'
        UPDATE tbl_Employee_Mustertable
        SET OTMultiplier =
            CASE 
                WHEN ISNULL(FixedSalary_YesNo, 'No') = 'No' THEN 'Basic'
                WHEN FixedSalary_YesNo = 'Yes' THEN 'Gross'
                ELSE 'Basic'
            END
        WHERE WorkmanSL = @WorkmanSL;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH
END
```

---

## Appendix C — UAT `SP_Update_EmployeeMusterTable`

Retrieved from `atserp_uat` · SHA-256 `374fb7a845ac12d32dc74939981cc82b224573c6fd6baad1a42b2b3bc5c1c078` · `@UserRoleDB` / `@RolePermissionDB` are **`int`**.

```sql
CREATE   PROCEDURE [dbo].[SP_Update_EmployeeMusterTable]
(
    @WorkmanSL VARCHAR(50),
    @FirstName VARCHAR(50),
    @MiddleName VARCHAR(50),
    @LastName VARCHAR(50),
    @FullName VARCHAR(100),
    @Fathername VARCHAR(50),
    @BloodGroup VARCHAR(5),
    @MobileNo VARCHAR(10),
    @DOB DATE,
    @Qualification VARCHAR(100),
    @QualificationDB VARCHAR(50),
    @DOJ DATE,
    @WorkSite VARCHAR(50),
    @Worksite_Code VARCHAR(50),
    @SkillCategory VARCHAR(50),
    @SkillCategoryDB VARCHAR(50),
    @SkillDesignation VARCHAR(50),
    @SkillDesignationDB VARCHAR(50),
    @User_RoleType VARCHAR(50),
    @UserRoleDB INT,
    @Role_Permission VARCHAR(50),
    @RolePermissionDB INT,
    @WorkHours INT,
    @OTFactor INT,
    @UANNo VARCHAR(50),
    @ESICNo VARCHAR(50),
    @LastModifiedDate VARCHAR(50),
    @LastModifiedByName VARCHAR(50),
    @LastModifiedByWrk VARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE tbl_Employee_Mustertable
        SET
            FirstName = @FirstName,
            MiddleName = @MiddleName,
            LastName = @LastName,
            FullName = @FullName,
            Fathername = @Fathername,
            BloodGroup = @BloodGroup,
            MobileNo = @MobileNo,
            DOB = @DOB,
            Qualification = @Qualification,
            DOJ = @DOJ,
            WorkSite = @WorkSite,
            Worksite_Code = @Worksite_Code,
            SkillCategory = @SkillCategory,
            SkillCategoryDB = @SkillCategoryDB,
            SkillDesignation = @SkillDesignation,
            SkillDesignationDB = @SkillDesignationDB,
            User_RoleType = @User_RoleType,
            UserRoleDB = @UserRoleDB,
            Role_Permission = @Role_Permission,
            RolePermissionDB = @RolePermissionDB,
            WorkHours = @WorkHours,
            OTFactor = @OTFactor,
            UANNo = @UANNo,
            ESICNo = @ESICNo,
            LastModifiedDate = CAST(@LastModifiedDate AS DATETIME), 
            LastModifiedByName = @LastModifiedByName,
            LastModifiedByWrk = @LastModifiedByWrk
        WHERE WorkmanSL = @WorkmanSL;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH
END
```

---

## Appendix D — Live `SP_Update_EmployeeMusterTable`

Retrieved from `ats_erp` · SHA-256 `c31f2f8f4d2312fbbe2045f293c2afa036cb3bdb65789a17d9c115f2edcf2ff1` · `@UserRoleDB` / `@RolePermissionDB` are **`varchar(50)`**.

```sql
CREATE   PROCEDURE [dbo].[SP_Update_EmployeeMusterTable]
(
    @WorkmanSL VARCHAR(50),
    @FirstName VARCHAR(50),
    @MiddleName VARCHAR(50),
    @LastName VARCHAR(50),
    @FullName VARCHAR(100),
    @Fathername VARCHAR(50),
    @BloodGroup VARCHAR(5),
    @MobileNo VARCHAR(10),
    @DOB DATE,
    @Qualification VARCHAR(100),
    @QualificationDB VARCHAR(50),
    @DOJ DATE,
    @WorkSite VARCHAR(50),
    @Worksite_Code VARCHAR(50),
    @SkillCategory VARCHAR(50),
    @SkillCategoryDB VARCHAR(50),
    @SkillDesignation VARCHAR(50),
    @SkillDesignationDB VARCHAR(50),
    @User_RoleType VARCHAR(50),
    @UserRoleDB VARCHAR(50),
    @Role_Permission VARCHAR(50),
    @RolePermissionDB VARCHAR(50),
    @WorkHours INT,
    @OTFactor INT,
    @UANNo VARCHAR(50),
    @ESICNo VARCHAR(50),
    @LastModifiedDate VARCHAR(50),
    @LastModifiedByName VARCHAR(50),
    @LastModifiedByWrk VARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE tbl_Employee_Mustertable
        SET
            FirstName = @FirstName,
            MiddleName = @MiddleName,
            LastName = @LastName,
            FullName = @FullName,
            Fathername = @Fathername,
            BloodGroup = @BloodGroup,
            MobileNo = @MobileNo,
            DOB = @DOB,
            Qualification = @Qualification,
            DOJ = @DOJ,
            WorkSite = @WorkSite,
            Worksite_Code = @Worksite_Code,
            SkillCategory = @SkillCategory,
            SkillCategoryDB = @SkillCategoryDB,
            SkillDesignation = @SkillDesignation,
            SkillDesignationDB = @SkillDesignationDB,
            User_RoleType = @User_RoleType,
            UserRoleDB = @UserRoleDB,
            Role_Permission = @Role_Permission,
            RolePermissionDB = @RolePermissionDB,
            WorkHours = @WorkHours,
            OTFactor = @OTFactor,
            UANNo = @UANNo,
            ESICNo = @ESICNo,
            LastModifiedDate = CAST(@LastModifiedDate AS DATETIME), 
            LastModifiedByName = @LastModifiedByName,
            LastModifiedByWrk = @LastModifiedByWrk
        WHERE WorkmanSL = @WorkmanSL;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH
END
```

---

## Appendix E — `USP_Update_Employee_Password_Reset` (UAT = Live)

SHA-256 `d83f9804c76e141260e31a5cfa649ec4dfee487b599cce1a76b952bb060e72b5` on both databases.

```sql
/*
================================================================================
NAME:       USP_Update_Employee_Password_Reset
WHEN:       2026-02-13
WHY:        Allows Admin to reset an employee's password using their WorkmanSL.
WHAT:       Updates LoginPassword, resets PasswordExpiry, and logs the action.
AUTHOR:     [System Admin]
================================================================================
*/

CREATE   PROCEDURE USP_Update_Employee_Password_Reset
    @WorkmanSL      VARCHAR(50),
    @NewPassword    NVARCHAR(255),
    @UpdatedBy      VARCHAR(50) = 'ADMIN'
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

            UPDATE tbl_Employee_Mustertable
            SET 
                LoginPassword = @NewPassword,
                PasswordExpiry = DATEADD(DAY, 90, GETDATE()),
                LastLogin = NULL,
                LoginStatus = 0
            WHERE 
                WorkmanSL = @WorkmanSL;

            SELECT 
                1 AS Result, 
                'Password has been reset successfully.' AS Message;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 
            0 AS Result, 
            ERROR_MESSAGE() AS Message;
    END CATCH
END
```