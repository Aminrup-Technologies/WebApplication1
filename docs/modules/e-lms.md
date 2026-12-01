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
| `lms_assign.aspx` | Rules, preview, exclude, refresh enrollments. `LMS_ADMIN` |
| `lms_mylearning.aspx` | Assigned topics and certificates for Session `WORKMAN` |
| `lms_learn.aspx` | Open the link, then submit the quiz. Same `WORKMAN` only |
| `lms_certificate.aspx` | PDF for a certificate id owned by that `WORKMAN`, or any id when `LMS_ADMIN` |

## Access

`AuthorizationFeatureCodes.LmsAdmin` is `LMS_ADMIN`. `CanAccess` returns true when `USERTYPE` is Admin, and also when the overlay grants that code. Other feature codes are unchanged. The e-LMS menu is shown for anyone who passes that check even before `tlb_EmployeePermissions` rows exist. Other roles see My Learning only after a sidebar row (`ParentKey = eLMS`, `ChildKey = LMS_MyLearning`) is inserted. The script leaves those inserts commented. The URL is still checked: learner queries filter on `WorkmanSL`, and admin pages call `CanAccess`.

## Assignment

Filters on one rule are combined. Several rules on one course are alternatives. A rule with no filters and no employee codes is rejected. Supported columns are `WorkmanSL`, `SkillDesignationDB`, `SkillCategoryDB`, `WorkCountry`, `WorkState`, `WorkRegion`, `WorkCompany`, and `Worksite_Code`. Department is not used. Opening My Learning enrolls the current active employee. Refresh assignments enrolls every current match for that course. Stopping a match does not delete attempts or certificates.

## Quiz and certificate

The correct option is not rendered on the quiz page. The server scores the posted option ids. Retakes are allowed. The topic certificate stores the latest passing score. The course certificate score is the average of each active topic's best score. Numbers look like `LMS-yyyy-#####`. The PDF is built with iTextSharp in `lms_certificate.aspx.cs`.
