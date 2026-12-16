# 03 — eLMS Database Reference

**Document status:** Baseline draft  
**Schema source:** `scripts/create_lms_module.sql`  
**Important:** This is the repository's intended LMS schema script. It is not a live production database inspection and does not prove that the script has been applied in any particular environment.

## 1. Tables

The installation script defines 12 LMS tables.

| Table | Purpose | Main relationship |
|---|---|---|
| `dbo.tbl_lms_course` | Course master | Parent of topics, assignment rules, enrollments and course certificates |
| `dbo.tbl_lms_topic` | Course learning topics/content configuration | Belongs to course; parent of questions, topic progress and attempts |
| `dbo.tbl_lms_question` | Assessment questions | Belongs to topic; parent of options |
| `dbo.tbl_lms_option` | Answer options and correctness flags | Belongs to question |
| `dbo.tbl_lms_assignment_rule` | Course assignment criteria | Belongs to course |
| `dbo.tbl_lms_rule_employee` | Explicit employee codes attached to a rule | Belongs to assignment rule |
| `dbo.tbl_lms_assignment_exclude` | Course-level employee exclusions | Belongs to course |
| `dbo.tbl_lms_enrollment` | Employee/course assignment | Belongs to course; parent of topic progress |
| `dbo.tbl_lms_topic_progress` | Employee enrollment progress by topic | Belongs to enrollment and topic |
| `dbo.tbl_lms_attempt` | Assessment attempt and score | Belongs to topic and stores employee code |
| `dbo.tbl_lms_attempt_answer` | Answer records for an attempt | Belongs to attempt; question/option IDs are stored as values |
| `dbo.tbl_lms_certificate` | Topic/course certificate records | Course FK; optional topic reference; employee code stored as value |

## 2. Relationship overview

```text
tbl_lms_course
  +-- tbl_lms_topic
  |     +-- tbl_lms_question
  |     |      +-- tbl_lms_option
  |     +-- tbl_lms_topic_progress
  |     +-- tbl_lms_attempt
  |            +-- tbl_lms_attempt_answer
  |
  +-- tbl_lms_assignment_rule
  |      +-- tbl_lms_rule_employee
  |
  +-- tbl_lms_assignment_exclude
  |
  +-- tbl_lms_enrollment
  |      +-- tbl_lms_topic_progress
  |
  +-- tbl_lms_certificate
```

The diagram is conceptual. Consult the SQL script for exact declared constraints. In particular, `tbl_lms_attempt_answer` has an FK to `tbl_lms_attempt`, but the script does not declare FKs from its `QuestionId` or `OptionId` columns to the question/option tables. The employee-code columns are also not declared as foreign keys to the ERP employee master.

## 3. Key constraints and indexes

The script declares, among others:

- `FK_tbl_lms_topic_Course`
- `FK_tbl_lms_question_Topic`
- `FK_tbl_lms_option_Question`
- `FK_tbl_lms_assignment_rule_Course`
- `FK_tbl_lms_rule_employee_Rule`
- `FK_tbl_lms_assignment_exclude_Course`
- `FK_tbl_lms_enrollment_Course`
- `FK_tbl_lms_topic_progress_Enrollment`
- `FK_tbl_lms_topic_progress_Topic`
- `FK_tbl_lms_attempt_Topic`
- `FK_tbl_lms_attempt_answer_Attempt`
- `FK_tbl_lms_certificate_Course`
- `UQ_tbl_lms_rule_employee` on `(RuleId, WorkmanSL)`
- `UQ_tbl_lms_assignment_exclude` on `(CourseId, WorkmanSL)`
- `UQ_tbl_lms_enrollment` on `(CourseId, WorkmanSL)`
- `UQ_tbl_lms_topic_progress` on `(EnrollmentId, TopicId)`
- `UQ_tbl_lms_certificate_No` on `CertificateNo`
- Filtered unique indexes `UX_tbl_lms_certificate_Topic` and `UX_tbl_lms_certificate_Course`

The script also creates supporting indexes for course/topic ordering, questions/options, rules, enrollment employee lookup, attempts and attempt-answer lookup.

## 4. Schema evolution in the script

The script is additive and includes guarded column additions for:
- `tbl_lms_topic.MilestonePercent`
- `tbl_lms_topic.MinViewSeconds`

It also includes guarded additions for LMS question type and related progress/question fields. Review the full script before any execution.

## 5. Existing ERP database boundary

The LMS script comments state that it does not alter `tbl_Employee_Mustertable` or the legacy `tlb_EmployeePermissions` table. It inserts the `LMS_ADMIN` permission code into `tlb_permissions` when the table exists and the permission is absent. Learner/admin sidebar permission examples remain commented.

The production database is an existing live ERP database (`ats_erp`) according to user-provided infrastructure context. Any future deployment must be strictly additive and separately approved. This document does not authorize running the script against production.

## 6. Data integrity concerns under UAT review

- D4: `DeleteQuestion` currently deletes by question ID; selected-topic ownership must be validated.
- D5: deleting question/options can leave historical attempt-answer question/option identifiers without matching source rows.
- D8: enrollment creation can race with the unique `(CourseId, WorkmanSL)` constraint.
- R8: editing a question replaces its option rows and can affect interpretation of historical attempts.
- R11: certificate eligibility when a course has no active topics needs validation.

No schema alteration, new index, FK or migration is approved by this documentation baseline.
