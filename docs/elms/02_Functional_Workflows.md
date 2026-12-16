# 02 — eLMS Functional Workflows

**Document status:** Baseline draft based on current Phase-1 source and supplied module context.

## 1. Course and topic administration

1. An authorized administrator opens the eLMS administration page.
2. The administrator creates or updates a course.
3. Topics are associated with a course and configured with content type, content URL, pass percentage, sort order, active state, milestone percentage and minimum view seconds.
4. Topic activation is subject to current content validation.
5. Questions are associated with a topic. Question types supported by the current code include single-choice, multiple-choice and true/false.
6. Each question stores option text, correctness flag and sort order.

Relevant source:
- `lms_admin.aspx.cs`
- `lms_admin.aspx`
- `LmsStore.SaveCourse`
- `LmsStore.SaveTopic`
- `LmsStore.SaveQuestion`
- `LmsStore.DeleteQuestion`

## 2. Assignment-rule workflow

1. An administrator selects a course.
2. The administrator defines an assignment rule using available employee attributes and/or explicit employee codes.
3. Conditions within one rule are combined using AND semantics.
4. Multiple active rules for a course are combined using OR semantics.
5. The administrator can preview matched employees.
6. The administrator can refresh enrollments to create eligible assignments.
7. Course-level exclusions can be maintained.

Current Phase-1 behavior recorded in the module context:

- Only active employees are eligible for assignment.
- Refresh is additive; it creates missing enrollments rather than revoking existing enrollments.
- There is no background assignment job; refresh is initiated through the application.
- Department targeting is not part of Phase-1.
- Exclusion semantics are future-assignment focused; existing enrollments, attempts and certificates are not automatically revoked.

The preview/refresh equivalence, preview cap and employee-code validation are under UAT review. See R1–R4.

## 3. Learner workflow

1. An authenticated employee opens the eLMS learner area.
2. The application resolves the employee identity from the ERP session `WORKMAN`.
3. The learner sees assigned courses/topics returned by the LMS data-access methods.
4. The learner opens an assigned topic through `lms_learn.aspx`.
5. The page verifies that the requested topic is assigned to the current employee before rendering content.
6. The learner views the configured content and records progress through the progress handler.
7. Where an assessment is configured, the learner submits answers.
8. The application records the attempt and evaluates the score against the topic pass percentage.
9. Eligible topic/course certificates are made available through the existing certificate workflow.

Learner navigation visibility in the ERP sidebar is not currently configured by the LMS SQL script. The learner page may be reachable by direct URL subject to its existing session and enrollment checks, but this does not satisfy the intended discoverability requirement. U1 remains open.

## 4. Content and progress

The learner page renders the configured content using the existing player markup. The page posts progress to `lms_progress.ashx` using an HTTP POST request.

The handler currently:
- Requires POST.
- Checks a same-host referrer.
- Requires `Session["WORKMAN"]`.
- Reads `topic`, `progress` and `mode` from the request.
- Calls `LmsStore.RecordMilestone(workman, topicId, mode, reportedPercent)`.

The `mode` value is currently client supplied. Freebuff identified this as R10 because the server-side progress method branches using that value. The intended hardening is to derive the accepted mode from server-side topic metadata and validate progress/time rules. This is pending reproduction and approved implementation.

## 5. Assessment workflow

- Quiz questions and options are loaded for the topic.
- Learner selections are submitted to the server.
- The server evaluates answers and persists an attempt and answer rows.
- Pass/fail is evaluated against the topic pass percentage.
- The current implementation permits repeated attempts; exact retake policy and historical attempt presentation require product confirmation.
- Question edits replace option rows. The impact on historical attempt answer interpretation is an open integrity concern (R8).
- Questions with no correct option may be excluded from the current scoring denominator (R7).

Do not describe the scoring and historical-version behavior as finalized until R7/R8 are resolved.

## 6. Certificates

The current implementation supports topic and course certificate records. The SQL script defines unique filtered indexes for topic-scope and course-scope certificate uniqueness per employee.

Certificate issuance and score behavior are under review for the empty-active-topic case (R11) and certificate-number generation (D11). No policy changes are approved by this document.

## 7. Business rules that must not be silently changed

- Assignment conditions within one rule: AND.
- Multiple rules: OR.
- Refresh is additive.
- Only active employees are eligible.
- Exclusion does not automatically revoke historical or existing learner records.
- No department targeting in Phase-1.
- Existing attempts and certificates are retained unless an explicit approved retention/deletion policy says otherwise.

Any change to these rules requires ChatGPT adjudication before Cursor implementation.
