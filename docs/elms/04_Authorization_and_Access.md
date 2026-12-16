# 04 — eLMS Authorization and Access

**Document status:** Baseline draft; learner navigation gap remains open.

## 1. Authentication and session

The LMS reuses the existing ERP login/session. `LmsStore.EnsureLoggedIn(Page)` checks the presence of the following session values:

- `USERID`
- `RolePermissionDB`
- `UserRoleDB`
- `USERNAME`
- `WORKMAN`
- `REGION`

If a required value is missing, the method redirects to `~/login.aspx`.

`LmsStore.CurrentWorkman(Page)` returns the trimmed `Session["WORKMAN"]` value. Learner-specific data operations use this identity.

## 2. Administrator authorization

`LmsStore.CanAdminister()` calls:

`AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsAdmin)`

The SQL installation script inserts permission code `LMS_ADMIN` into `dbo.tlb_permissions` when that table exists and the permission code is not already present.

The script comment also states that users with `USERTYPE = Admin` can open admin pages without an overlay permission row; other staff require an `LMS_ADMIN` grant. Confirm this behavior against the current `AuthorizationService` implementation and target UAT configuration before changing role mappings.

## 3. Learner authorization

Learner page access is based on the authenticated ERP session and LMS assignment checks. `lms_learn.aspx.cs` calls `LmsStore.LearnerTopic(workman, TopicId)` and rejects a topic that is not assigned to the current employee.

The module uses `WORKMAN` from the server session for learner identity; it does not trust a posted employee code for the learner identity path described above.

## 4. Navigation visibility — known limitation U1

Current source evidence:
- `webmaster.Master.cs` makes the eLMS navigation visible through the existing `AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsAdmin)` check.
- The SQL script's learner navigation row for `LMS_MyLearning` is commented out.
- The script explicitly says learner and admin sidebar rows are not inserted and that `@PermissionValue` must be set to the appropriate `RolePermissionDB` / `Emp_PermissionValue`.

Impact:
- A normal employee may not discover the learner page through the sidebar.
- Direct URL reachability is not equivalent to an approved, role-mapped navigation experience.

Required decision:
1. Identify the intended learner population/role or permission value.
2. Verify the legacy menu parent/child mapping and visibility semantics in UAT.
3. Approve the exact configuration/data change.
4. Test learner visibility and ensure non-admin users do not gain admin access.

Do not guess `Emp_PermissionValue`, insert broad role grants, or modify the ERP-wide master-page authorization model without approval.

## 5. Security controls and open review items

- N1: quiz question text is currently data-bound without HTML encoding in `lms_learn.aspx`; stored XSS source finding.
- D10: CSRF/ViewState protection review is pending. Any remediation should be LMS-scoped unless a separate platform-wide change is approved.
- R10: progress mode is currently accepted from the client request; server-side derivation/validation is pending.
- D12: upload validation and serving behavior require content-policy and IIS header review.
- D13: external iframe host policy requires a business allowlist decision.

These items must be tracked through the UAT Findings Register and not represented as completed controls.
