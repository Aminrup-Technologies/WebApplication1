# e-LMS

**Status:** Implemented in source on `feature/e-lms-phase1`. Tables are created only when [scripts/create_lms_module.sql](../../scripts/create_lms_module.sql) is applied. This page describes that source. It is not a live-database catalog.  
**Decision record:** [e-LMS Phase-1 blueprint](e-lms-phase1-blueprint.md)  
**Master:** `webmaster.Master`

## Purpose

Courses are made of topics. Each topic stores an https link to a PDF or video on OneDrive or SharePoint, plus one single-correct multiple-choice quiz. A passing score issues a topic certificate. When every active topic in the course is passed, a course certificate is issued. Learners are `tbl_Employee_Mustertable` rows keyed by `WorkmanSL`.

## Pages

| Page | Who |
| --- | --- |
| `lms_admin.aspx` | Create courses, topics, and questions. `LMS_ADMIN` |
| `lms_assign.aspx` | Rules, preview, exclude, refresh enrollments. `LMS_ADMIN` or `LMS_HR` |
| `lms_mylearning.aspx` | Assigned topics and certificates for Session `WORKMAN` |
| `lms_learn.aspx` | Open the link, then submit the quiz. Same `WORKMAN` only |
| `lms_certificate.aspx` | PDF for a certificate id owned by that `WORKMAN`, or any id when `LMS_ADMIN` |

## Access

**My Learning** (and e-LMS Home) is shown to every authenticated employee in `webmaster.Master` — no sidebar pack or overlay grant required. Learner page ACL stays Session + own `WorkmanSL`.

Admin / HR menu extras (revisit HR scope later):

| Role | Sidebar pack (optional chrome) | Overlay code | Extra menu | Page ACL |
| --- | --- | --- | --- | --- |
| eLMS-Admin | `eLMS-Admin` | `LMS_ADMIN` | Courses, Assign | `LmsStore.CanAdminister()` — authoring, assign, any-certificate |
| eLMS-HR | `eLMS-HR` | `LMS_HR` | Assign | `LmsStore.CanAssign()` — assign only |

`AuthorizationFeatureCodes.LmsAdmin` is `LMS_ADMIN`. `CanAccess` returns true for that code when `USERTYPE` is Admin, and also when the overlay grants it. `LMS_HR` is overlay-only (no Admin short-circuit; Admins already pass via `LMS_ADMIN`). `CanAssign()` is `CanAdminister() || CanAccess(LMS_HR)`.

`LMS_ADMIN` / `LMS_HR` (and the Admin short-circuit) still force Courses / Assign visible even before sidebar rows exist. The script seeds `LMS_HR` into `tlb_permissions` and leaves optional Admin/HR pack inserts commented. Hiding a menu item does not block a direct URL: learner queries filter on `WorkmanSL`; `lms_admin` uses `CanAdminister()`; `lms_assign` uses `CanAssign()`.

### Enable on a database

1. Deploy the web app (Master + `CanAssign` changes).
2. Run [scripts/enable_lms_role_visibility.sql](../../scripts/enable_lms_role_visibility.sql) in dry-run (`@ApplyChanges = 0`), then apply (`= 1`) after setting `@HrWorkmen` / `@AdminWorkmen`.
3. Wait up to **5 minutes** for overlay cache TTL, or recycle the app pool.
4. Smoke: any user → e-LMS → My Learning; `User_RoleType = Admin` or overlay `LMS_ADMIN` → Courses + Assign; overlay `LMS_HR` → Assign only.

Platform Admins do not need an overlay row for `LMS_ADMIN`. Non-Admin course authors need a direct/group grant of `LMS_ADMIN`. HR assigners need `LMS_HR`.

## Assignment

Filters on one rule are combined. Several rules on one course are alternatives. A rule with no filters and no employee codes is rejected. Supported columns are `WorkmanSL`, `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, and `Worksite_Code`. Department is not used. Opening My Learning enrolls the current active employee. Refresh assignments enrolls every current match for that course. Stopping a match does not delete attempts or certificates.

## Quiz and certificate

The correct option is not rendered on the quiz page. The server scores the posted option ids. Retakes are allowed. The topic certificate stores the latest passing score. The course certificate score is the average of each active topic's best score. Numbers look like `LMS-yyyy-#####`. The PDF is built with iTextSharp in `lms_certificate.aspx.cs`.
