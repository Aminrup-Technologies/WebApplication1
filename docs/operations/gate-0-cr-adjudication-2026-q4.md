# Gate 0 CR adjudication — 2026 Q4

**Date:** 2026-12-13  
**Branch:** `Oct_to_Dec_2026_Support_N_Dev_Works`  
**Evidence HEAD:** `f337ad323db02f4bacb0ae1831e0956351b323d6`  
**Authority:** User-approved definitions. ChatGPT is the architecture authority. No amendments in this record.  
**Effect:** Definition, verification planning, and documentation only. Not implementation, build, UAT, or closure.  
**Tickets:** Creation is deferred. No iTop child of R-000146. No ticket-register rows for CR-030 through CR-035. CR-029 is not a formal CR and has no ticket. This task does not modify `ticket-register-2026-Q4.md`.  
**Programme list:** [cr-2026q4-r2r-hrms-planning-pack.md](cr-2026q4-r2r-hrms-planning-pack.md)  
**Definition freeze:** [cr-2026q4-definition-freeze-2026-12-13.md](cr-2026q4-definition-freeze-2026-12-13.md) (ATS-CR-FREEZE-2026Q4-001) — controlled CR catalogue / readiness baseline; does not close Gate 0 and does not authorize implementation.  
**Status authority:** This file is the authoritative record for Gate 0 adjudication and status. The planning pack repeats operational NO GO markers. It does not replace this record. The definition freeze does not replace this Gate 0 adjudication.

Approval of a definition is not approval to write code, change schema, rotate keys, or close a release.

## Decisions

| ID | Priority | Status | Title |
| --- | --- | --- | --- |
| CR-2026Q4-030 | P0 | Approved definition; implementation gated | Employee Write Authorization and Record-Level Access Enforcement |
| CR-2026Q4-031 | Unassigned | HOLD | Registration database contract and plaintext persistence reconciliation |
| CR-2026Q4-032 | Unassigned | HOLD | LoginID generation and uniqueness protection |
| CR-2026Q4-033 | P1 | Approved definition; remediation preparation authorized | Preserve Employee Exit History During Ordinary Updates |
| CR-2026Q4-034 | Unassigned | Investigation only | Work Order validity, header/detail relationship and downstream consumers |
| CR-2026Q4-035 | P1 | Approved verification / remediation-planning definition | Machine-Key Exposure and Deployment Configuration Verification |

CR-001 architecture freeze stays **NO GO** until the Gate 0 exit list in this file is met. CR-031 and CR-032 stay HOLD. CR-034 stays investigation only. P0 and P1 are recorded only where the approved decision assigned them. CR-031, CR-032, and CR-034 have no approved priority.

## CR-030 — approved definition, implementation gated

Employee write authorization and record-level access enforcement.

Evidence used for the decision:

- Source-level authorization gaps are confirmed.
- Runtime exploitability was not demonstrated. Do not describe this as a proven runtime exploit.
- Reuse the existing `AuthorizationService` where it is suitable.
- `docs/modules/hr.md` already records that there is no `HR` permission code in `AuthorizationService`.

**Business policy (2026-12-13):** Adjudicated FINAL in [cr-030-business-policy-adjudication-2026-q4.md](cr-030-business-policy-adjudication-2026-q4.md) (ATS-CR030-BUSINESS-POLICY-2026Q4-001). HR access model GLOBAL_ALL; Department Manager employee-master read/write NONE; sensitive fields separately authorized HR-only; HR Administrator owns access and sensitive-field approval; cross-region exception interpretation confirmed. Business-policy clarifications: none outstanding. That policy record does **not** approve new permission codes, schema changes, or implementation.

Implementation stays blocked until architecture evidence and a **separate** implementation authorization exist. Gate 0 is **not** closed by the business-policy record alone.

## CR-031 — HOLD

Registration database contract and plaintext persistence reconciliation.

Evidence used for the decision:

- Single and bulk registration callers diverge.
- An additional plaintext persistence path is identified in `viewupdate_empmustertabledata_v2.aspx.cs`.
- Cursor reported differing UAT and Live procedure definitions.
- Freebuff could not independently reproduce those database definitions from the material available to that review.

Still required before any canonical contract:

- Re-read current procedure definitions in both databases.
- Trace every plaintext password read/write path.
- Establish the canonical contract by adjudication.
- Test callers and persistence behavior in non-production.

Do not select UAT or Live as canonical without that adjudication.

## CR-032 — HOLD

LoginID generation and uniqueness protection.

Evidence used for the decision:

- The existing LoginID generator is race-prone.
- WorkmanSL duplicate validation is UI-only.
- Current unique constraints and duplicate counts were not freshly reverified in the latest independent pass.

Still required:

- Verify current indexes and constraints in both databases.
- Recount duplicate LoginID and WorkmanSL values.
- Assess migration impact.
- Obtain separate approval before any schema or unique-constraint change.

Do not claim that database uniqueness has been freshly verified.

## CR-033 — approved definition, remediation preparation authorized

Preserve employee exit history during ordinary updates.

Affected fields: `DOR`, `DOE`, `DO_Relief`, `ExitType`, `ExitInitiatedByWrk`.

Evidence used for the decision:

- Ordinary employee maintenance can clear exit history.
- A separate reactivation path clears selected exit dates.

Required behavior:

- Ordinary updates preserve existing exit information.
- Explicit Permanent exit processing continues to persist the intended exit details.
- Reactivation preserves historical exit data according to the approved lifecycle policy.

Preparation may include evidence collection, field-semantic review, report-consumer identification, and non-production test design. That preparation is not application code remediation.

Still required before any code change is claimed:

- Confirm field semantics.
- Confirm report consumers.
- Prepare non-production before/after tests.

Application code remediation, Build PASS, UAT PASS, and closure are not authorized and are not complete.

## CR-034 — investigation only

Work Order validity, header/detail relationship, and downstream consumers.

Evidence used for the decision:

- Validity fields exist on `tlb_WO_Details`.
- They were not found on the `tlb_WO_Data` header.
- JOBID and expense references use the header.
- Repository search did not establish a payroll consumer of detail validity.
- Foreign keys, orphan rows, and external payroll consumers remain unverified.

Still required:

- Verify FK constraints and orphan state in both databases.
- Identify external payroll consumers.
- Establish the correct Work Order validity source and downstream contract.

Do not add validity fields to the header. Do not claim that payroll enforcement is established. CR-013 and CR-017 stay proposed and wait on this contract.

## CR-035 — approved verification and remediation-planning definition

Machine-key exposure and deployment configuration verification.

Evidence used for the decision:

- Tracked `Web.config.example` and the ignored local `Web.config` have matching machine-key fingerprints.
- Deployed UAT and Live configuration has not been verified.
- No production exposure conclusion is established.

Required behavior:

- Inventory deployed fingerprints securely.
- Remove real deployment key material from the tracked example configuration through an approved safe change.
- Preserve local development compatibility.
- Assess ViewState and authentication dependencies.

Production key rotation is not authorized. It needs verified exposure, a dependency assessment, a deployment plan, a rollback plan, and separate approval. If production exposure is confirmed, escalate to a P0 security-incident assessment.

## Gate 0 exit list

Gate 1 does not open while any item below is open. Closing an item is not implementation approval for Gate 1.

| Item | Exit condition |
| --- | --- |
| CR-030 | Business policy adjudicated FINAL ([policy record](cr-030-business-policy-adjudication-2026-q4.md)). Remaining exit work: architecture evidence of mechanisms/callers, provisioning boundaries under the policy, and separate implementation authorization. Gate 0 not closed by policy alone. |
| CR-031 | Both databases re-read, plaintext paths traced, canonical contract adjudicated, non-production caller tests prepared. Neither database is chosen as canonical inside this hold. |
| CR-032 | Indexes and constraints verified in both databases, duplicate LoginID and WorkmanSL values recounted, migration impact assessed, separate approval recorded before any uniqueness schema change. |
| CR-033 | Evidence collected, field semantics reviewed, report consumers identified, and non-production tests designed. Application code remediation, build, UAT, and closure remain unauthorized. |
| CR-034 | FK and orphan state checked in both databases. External payroll consumers identified. Validity source and downstream contract established. Header validity columns not added. |
| CR-035 | Deployed fingerprints inventoried. Safe removal of real key material from the tracked example is planned. ViewState and authentication dependencies assessed. Production rotation remains unauthorized unless a later exposure escalation says otherwise. |

## Release gate

This file does not sign application Build PASS or application UAT PASS. Release evidence still follows [RELEASE_GOVERNANCE.md](../RELEASE_GOVERNANCE.md): do not invent IIS or SQL results. Gate 1 / CR-001 architecture freeze is **NO GO**. The [definition freeze](cr-2026q4-definition-freeze-2026-12-13.md) keeps Gate 0 **OPEN** and records implementation authorization as **NOT GRANTED**.

## Evidence limits

- `Pasted text.txt` was not in the workspace when this record was written.
- No Freebuff Gate 0 report file was in the repository. The decision text above is the user-approved adjudication, not a fresh reproduction of that review.
- UAT and Live insert/update procedure text is not copied here and is not treated as canonical.
- No production machine-key exposure is claimed.
- No runtime exploit is claimed for CR-030.

## Register note

`ticket-register-2026-Q4.md` still titles CR-2026Q4-028 as tagging plus expense rollup. This pack keeps CR-028 as tagging only. Expense rollup has no approved CR identifier. No formal CR-029 definition or ticket has been approved. The register was not changed.

CR-009 offer/accept versus CR-012 finalization stays configurable. The Gate 2 planning list does not freeze that order.
