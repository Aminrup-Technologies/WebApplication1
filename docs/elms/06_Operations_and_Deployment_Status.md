# 06 — Operations and Deployment Status

**Status:** Draft / production readiness deferred  
**This document is not a deployment authorization or production-readiness sign-off.**

## 1. Current environment status

The user has stated that eLMS currently runs in Development/UAT only. Production infrastructure has been allocated, but production readiness assessment is deferred until UAT defects/findings are resolved and accepted.

User-provided production context (not independently verified by repository inspection):

- Dedicated production Windows Server with IIS.
- Separate dedicated SQL Server.
- SQL endpoint: `aminruptechnologies.co.in`.
- SQL port: TCP 1433 (reported confirmed by user).
- Database: `ats_erp`, which already hosts the live ERP application.
- SQL login name: `webapp`.
- Data provider: `System.Data.SqlClient`.

No password is recorded in this document. Credentials must never be committed to source control or copied into documentation.

## 2. Production database safety boundary

Because `ats_erp` is an existing live ERP database:

- Treat every deployment as strictly additive.
- Inventory existing LMS objects before applying any script.
- Compare the live schema to the exact reviewed script.
- Do not reset, overwrite, drop, truncate or recreate existing ERP objects.
- Require a verified backup and restore validation before change execution.
- Require DBA review and a controlled deployment window.
- Preserve existing ERP tables, data, permissions and application behavior.
- Do not run `scripts/create_lms_module.sql` against production based only on this draft.

## 3. Configuration and connectivity items to assess later

- Store connection strings in protected environment configuration, not source control.
- Verify SQL TLS encryption and certificate validation; do not disable certificate checks.
- Restrict firewall access to approved application-server sources and SQL destinations.
- Confirm least-privilege SQL permissions for the application login.
- Review connection-pool settings against actual connection lifecycle and concurrency. The user-provided sample included `Max Pool Size=1000000`; this is unusually high and must be assessed rather than copied forward.
- Review `Persist Security Info=True`; it is generally unnecessary unless a specific verified requirement exists.
- Confirm IIS application pool identity, .NET Framework/runtime compatibility, application pool recycling and file-system permissions.
- Confirm upload directory permissions, file validation and safe download/serving headers.
- Verify certificate/PDF generation dependencies and output permissions.
- Verify backup, restore and rollback procedures.

## 4. Deployment readiness gate — not started

The following must be evidenced before production deployment approval:

1. UAT hardening findings adjudicated and approved.
2. Approved fixes implemented with minimal diffs.
3. Build PASS.
4. UAT PASS for requested behavior and affected regression paths.
5. Authorization/session and database behavior validated.
6. Freebuff independent post-review PASS.
7. ChatGPT final acceptance.
8. Production schema inventory and additive-only diff reviewed by DBA.
9. Backup and restore test evidence.
10. IIS and SQL connectivity/security controls verified.
11. Deployment, smoke-test and rollback runbooks approved.
12. Explicit deployment authorization.

## 5. Current status

**Production deployment readiness: DEFERRED — NOT ASSESSED.**

This is intentional and aligns with the current project direction to resolve UAT defects/findings before production readiness work.
