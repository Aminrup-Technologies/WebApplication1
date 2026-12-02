# eLMS Module Documentation

**Status:** Baseline draft — source-backed, not yet final UAT acceptance  
**Baseline date:** 2026-12-01  
**Repository:** `Aminrup-Technologies/WebApplication1`  
**Baseline branch:** `Jul_to_Sep_2026_Suport_N_Dev_Works`  
**Baseline merge commit:** `f9bf42c59aa8d56bd518d8276c92298af4d2a36e`

## Purpose

This package documents the current eLMS Phase-1 implementation and maintains a controlled record of UAT hardening. It is intentionally separate from production deployment readiness. Production deployment assessment remains deferred until the UAT findings are adjudicated, corrected where approved, tested and independently reviewed.

## Document map

| Document | Purpose |
|---|---|
| [01 — Module Overview and Architecture](01_Module_Overview_and_Architecture.md) | Current application structure, components, request flow and dependencies |
| [02 — Functional Workflows](02_Functional_Workflows.md) | Admin, assignment, learner, assessment and certificate workflows |
| [03 — Database Reference](03_Database_Reference.md) | LMS tables, relationships, constraints and data ownership |
| [04 — Authorization and Access](04_Authorization_and_Access.md) | Session identity, admin authorization and known navigation limitation |
| [05 — UAT Findings Register](05_UAT_Findings_Register.md) | Freebuff source-audit findings, ChatGPT adjudication status and validation gates |
| [06 — Operations and Deployment Status](06_Operations_and_Deployment_Status.md) | Current operational facts and deferred production-readiness work |
| [07 — Change History](07_Change_History.md) | Accepted changes and documentation governance |

## Status vocabulary

- **Verified in source:** Directly observed in the referenced repository source.
- **Reported by source audit:** Identified by Freebuff source tracing; runtime reproduction was not performed.
- **UAT reproduced:** Reproduced in the target UAT environment with recorded evidence.
- **Approved:** ChatGPT has explicitly adjudicated the scope and expected behavior.
- **Implemented:** Cursor has completed the approved code/configuration change.
- **Build PASS / UAT PASS:** Must be supported by recorded validation evidence.
- **Independent review PASS:** Freebuff post-review has passed.
- **Accepted:** ChatGPT final acceptance has been granted.
- **Pending decision:** Business or architecture decision is required before implementation.
- **Parked:** Not in the active remediation scope.

Do not promote a finding to Implemented, UAT PASS, Independent review PASS or Accepted without evidence.

## Source-of-truth rules

For application behavior, use this hierarchy:

**Source code > configuration > database definition > documentation > assumption**

For infrastructure, use:

**Current verified evidence > proposed architecture > SoW > assumption**

This package describes the current code baseline, not an intended or hypothetical future design. Differences between the source and previous design documents must be recorded as discrepancies, not silently reconciled.

## Baseline scope and limitations

- eLMS Phase-1 is an ASP.NET WebForms feature integrated into the existing ERP application.
- The implementation uses the existing master page, session model, authorization mechanism, SQL Server database and employee master.
- The SQL installation script is `scripts/create_lms_module.sql`.
- This package is based on source inspection and the supplied Freebuff audit summary. The Freebuff audit explicitly did not run the application, query a database, build the solution or execute browser tests.
- The original D/R/U finding register was not present in the repository or the audit context. D3–D13, R1–R11 and U1–U6 are therefore reconstructed labels; they must not be treated as a proven one-to-one reconciliation with an earlier register.
- No production deployment readiness conclusion is made here.
