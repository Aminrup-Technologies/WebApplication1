# ATS — CR-030 Final Business-Policy Adjudication

**Record ID:** ATS-CR030-BUSINESS-POLICY-2026Q4-001  
**Change Request:** CR-030 — Employee Write Authorization and Record-Level Access Enforcement  
**Priority:** P0  
**Adjudication Date:** 2026-12-13  
**Status:** BUSINESS POLICY ADJUDICATED — FINAL  
**Business-policy clarifications:** NONE OUTSTANDING  
**Implementation Authorization:** NOT GRANTED  

**Related:**

- Gate 0 definition: [gate-0-cr-adjudication-2026-q4.md](gate-0-cr-adjudication-2026-q4.md)
- Controlled freeze: [cr-2026q4-definition-freeze-2026-12-13.md](cr-2026q4-definition-freeze-2026-12-13.md)
- Programme pack: [cr-2026q4-r2r-hrms-planning-pack.md](cr-2026q4-r2r-hrms-planning-pack.md)
- As-is: [hr.md](../modules/hr.md), [authorization-flow.md](../architecture/authorization-flow.md)

This record is business-policy adjudication only. It does **not** authorize application implementation, schema change, permission-code provisioning, ticket creation, Gate 0 closure, or Gate 1 commencement.

---

## 1. Business decisions

The following decisions were explicitly submitted by the business stakeholder and are binding for subsequent architecture and implementation packages.

| Policy area | Adjudicated decision |
| --- | --- |
| HR access model | GLOBAL_ALL |
| Company/client scope | All ATS companies and clients |
| Regional scope | All regions |
| Department Manager read access | NONE |
| Department Manager write access | NONE |
| Cross-region exception approval | BOTH HR and non-HR (see §3) |
| Sensitive employee fields | Restricted to specifically authorized HR users |
| HR access approval owner | HR Administrator |

---

## 2. Mandatory authorization principles

1. Session presence alone does not confer employee-master authorization.
2. Every employee-master operation must enforce server-side authorization at the operation boundary.
3. UI visibility, disabled controls and client-side checks are not sufficient authorization controls.
4. Authorized HR users receive global employee-record access across ATS companies, clients and regions as their normal approved scope, and that global access remains subject to explicit HR authorization.
5. Department Managers receive no employee-master read or write access.
6. Sensitive-field authorization is separate from general employee-record authorization and is restricted to specifically authorized HR users.
7. HR Administrator owns approval of HR access grants and sensitive-field authorization.
8. Exceptional access requires explicit approval and must not silently grant sensitive-field rights.
9. Existing legitimate HR workflows must be preserved where consistent with this policy.

---

## 3. Cross-region exception approval — final confirmed interpretation

**Decision status:** CONFIRMED — NO OUTSTANDING BUSINESS-POLICY CLARIFICATION.

The business stakeholder confirms:

- Authorized HR users have global company/client/region access as their normal approved authorization scope.
- HR users require further approval only when requesting access beyond their normal global HR authorization or temporary privilege elevation.
- Non-HR users require explicit approval for exceptional cross-region access.
- Department Managers remain excluded from employee-master read and write access.
- Exceptional access does not imply sensitive-field rights. Sensitive-field access remains separately authorized and HR-only.

---

## 4. Architecture and governance boundaries

This policy does **not** approve:

- A new role framework or permission architecture.
- New permission codes.
- New services, repositories, interfaces, wrappers or dependency-injection layers.
- Database or schema changes.
- Source-code modifications.
- Production configuration changes.
- Deployment, Build acceptance or UAT acceptance.
- Ticket creation or closure.
- Gate 0 closure or Gate 1 commencement.

Any future architecture review must inspect existing authorization mechanisms and their callers before recommending a change. The final architecture must preserve existing WebForms lifecycle, postback behavior, Session contracts, control IDs, authorization behavior, database contracts and legitimate business workflows unless a separately adjudicated correction requires otherwise.

---

## 5. Outstanding implementation-design evidence

Before implementation authorization, architecture review must establish:

- Existing authorization mechanisms and their callers.
- HR permission ownership and provisioning boundaries under this policy (owner: HR Administrator).
- Sensitive-field permission enforcement points.
- Employee record ownership and company/client/region data relationships.
- All employee-master read and write paths.
- Existing cross-region HR workflows and regression requirements.
- Auditability of exceptional access and permission changes.

---

## 6. Approval and authorization boundaries

This adjudication does not authorize source-code, database, schema, permission-code, production-configuration, deployment, Build, UAT, ticket, Gate 0 closure or Gate 1 work.

**A separate implementation authorization is mandatory.**

**Current disposition:** CR-030 business policy adjudicated FINAL; business-policy clarifications none outstanding; implementation remains unauthorized.

---

**Decision authority:** ChatGPT — ATS Architecture and Scope Authority (business stakeholder decisions recorded)  
**§3 confirmation:** Explicit business stakeholder confirmation, 2026-12-13  
**Record status:** Authoritative local documentation draft — implementation NOT GRANTED
