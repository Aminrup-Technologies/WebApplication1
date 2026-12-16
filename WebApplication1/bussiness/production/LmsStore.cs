/* When: 2026-12-02 | Why: Enforce topic ownership and atomic question deletion while preserving existing WebForms behavior. | What: Consolidate question/option deletion into one validated transaction, return truthful operation results, and prevent cross-topic side effects. */
/* When: 2026-12-01 | Why: Correct adjudicated eLMS P1 security and progress-integrity defects | What: Encode learner-facing question text and derive progress mode from persisted topic/player configuration instead of trusting client input. */
/* When: 2026-12-01 | Why: Correct two adjudicated eLMS P1 defects without expanding scope | What: Encode untrusted admin message output and prevent cross-course assignment-rule child mutations when the parent update affects zero rows. */
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public sealed class LmsSaveResult
    {
        public bool Ok { get; set; }
        public int Id { get; set; }
        public string Message { get; set; }
    }

    public sealed class LmsAttemptResult
    {
        public bool Ok { get; set; }
        public int ScorePercent { get; set; }
        public int PassPercent { get; set; }
        public bool Passed { get; set; }
        public int TopicCertificateId { get; set; }
        public int CourseCertificateId { get; set; }
        public string Message { get; set; }
    }

    public sealed class LmsMilestoneResult
    {
        public int Progress { get; set; }
        public bool Complete { get; set; }
        public string Message { get; set; }
    }

    public sealed class LmsCertificateInfo
    {
        public int Id { get; set; }
        public string CertificateNo { get; set; }
        public string Scope { get; set; }
        public string CourseName { get; set; }
        public string TopicName { get; set; }
        public string WorkmanSL { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public int ScorePercent { get; set; }
        public DateTime IssuedOn { get; set; }
    }

    public static class LmsStore
    {
        public static bool EnsureLoggedIn(Page page)
        {
            if (page.Session["USERID"] == null
                || page.Session["RolePermissionDB"] == null
                || page.Session["UserRoleDB"] == null
                || page.Session["USERNAME"] == null
                || page.Session["WORKMAN"] == null
                || page.Session["REGION"] == null)
            {
                page.Response.Redirect("~/login.aspx");
                return false;
            }
            return true;
        }

        public static bool CanAdminister()
        {
            return AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsAdmin);
        }

        public static bool CanAssign()
        {
            return CanAdminister()
                || AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsHr);
        }

        public static string CurrentWorkman(Page page)
        {
            if (page.Session["WORKMAN"] == null) return "";
            return page.Session["WORKMAN"].ToString().Trim();
        }

        public static bool TablesReady()
        {
            object id = Scalar("SELECT OBJECT_ID(N'dbo.tbl_lms_course', N'U')");
            return id != null && id != DBNull.Value;
        }

        public static DataTable Courses()
        {
            return Query(@"SELECT Id, CourseName, ISNULL(Description, N'') AS Description, IsActive,
CASE WHEN IsActive = 1 THEN N'Yes' ELSE N'No' END AS ActiveText
FROM dbo.tbl_lms_course ORDER BY CourseName, Id");
        }

        public static DataRow Course(int courseId)
        {
            DataTable table = Query("SELECT Id, CourseName, ISNULL(Description, N'') AS Description, IsActive FROM dbo.tbl_lms_course WHERE Id = @Id",
                IntParam("@Id", courseId));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static LmsSaveResult SaveCourse(int courseId, string name, string description, bool isActive, string workman)
        {
            LmsSaveResult result = new LmsSaveResult();
            name = (name ?? "").Trim();
            description = (description ?? "").Trim();
            if (name.Length == 0)
            {
                result.Message = "Course name is required.";
                return result;
            }
            if (name.Length > 200) name = name.Substring(0, 200);
            if (description.Length > 1000) description = description.Substring(0, 1000);

            if (courseId <= 0)
            {
                object id = Scalar(@"INSERT INTO dbo.tbl_lms_course (CourseName, Description, IsActive, CreatedBy)
VALUES (@CourseName, @Description, @IsActive, @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    TextParam("@CourseName", name, 200),
                    TextParam("@Description", description, 1000),
                    BoolParam("@IsActive", isActive),
                    TextParam("@CreatedBy", workman, 50));
                result.Id = Convert.ToInt32(id);
                result.Ok = true;
                result.Message = "Course saved.";
                return result;
            }

            Exec(@"UPDATE dbo.tbl_lms_course
SET CourseName = @CourseName, Description = @Description, IsActive = @IsActive, ModifiedBy = @ModifiedBy, ModifiedOn = GETDATE()
WHERE Id = @Id",
                TextParam("@CourseName", name, 200),
                TextParam("@Description", description, 1000),
                BoolParam("@IsActive", isActive),
                TextParam("@ModifiedBy", workman, 50),
                IntParam("@Id", courseId));
            result.Id = courseId;
            result.Ok = true;
            result.Message = "Course updated.";
            return result;
        }

        public static DataTable Topics(int courseId)
        {
            return Query(@"SELECT Id, TopicName, ContentType, ContentUrl, PassPercent, SortOrder, IsActive,
CASE WHEN IsActive = 1 THEN N'Yes' ELSE N'No' END AS ActiveText
FROM dbo.tbl_lms_topic WHERE CourseId = @CourseId ORDER BY SortOrder, Id",
                IntParam("@CourseId", courseId));
        }

        public static DataRow Topic(int topicId)
        {
            DataTable table = Query(@"SELECT Id, CourseId, TopicName, ContentType, ContentUrl, PassPercent, SortOrder, IsActive, MilestonePercent, MinViewSeconds
FROM dbo.tbl_lms_topic WHERE Id = @Id", IntParam("@Id", topicId));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static LmsSaveResult SaveTopic(int topicId, int courseId, string name, string contentType, string contentUrl, int passPercent, int sortOrder, bool isActive, int milestonePercent, int minViewSeconds, string workman)
        {
            LmsSaveResult result = new LmsSaveResult();
            name = (name ?? "").Trim();
            contentUrl = NormalizeContentUrl(contentUrl);
            contentType = NormalizeContentType(contentType);
            if (milestonePercent < 1 || milestonePercent > 100) milestonePercent = 90;
            if (minViewSeconds < 10) minViewSeconds = 10;
            if (minViewSeconds > 3600) minViewSeconds = 3600;
            if (name.Length == 0)
            {
                result.Message = "Topic name is required.";
                return result;
            }
            if (passPercent < 1 || passPercent > 100)
            {
                result.Message = "Pass mark must be between 1 and 100.";
                return result;
            }
            string urlError = ValidateContent(contentUrl);
            if (urlError != null)
            {
                result.Message = urlError;
                return result;
            }
            if (name.Length > 200) name = name.Substring(0, 200);
            if (sortOrder < 1) sortOrder = 1;

            string activationError = null;
            if (isActive)
            {
                activationError = TopicActivationError(topicId, contentUrl);
                if (activationError != null) isActive = false;
            }

            if (topicId <= 0)
            {
                object id = Scalar(@"INSERT INTO dbo.tbl_lms_topic
(CourseId, TopicName, ContentType, ContentUrl, PassPercent, SortOrder, IsActive, MilestonePercent, MinViewSeconds, CreatedBy)
VALUES (@CourseId, @TopicName, @ContentType, @ContentUrl, @PassPercent, @SortOrder, @IsActive, @MilestonePercent, @MinViewSeconds, @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    IntParam("@CourseId", courseId),
                    TextParam("@TopicName", name, 200),
                    TextParam("@ContentType", contentType, 10),
                    TextParam("@ContentUrl", contentUrl, 1000),
                    IntParam("@PassPercent", passPercent),
                    IntParam("@SortOrder", sortOrder),
                    BoolParam("@IsActive", isActive),
                    IntParam("@MilestonePercent", milestonePercent),
                    IntParam("@MinViewSeconds", minViewSeconds),
                    TextParam("@CreatedBy", workman, 50));
                result.Id = Convert.ToInt32(id);
            }
            else
            {
                int updated = Exec(@"UPDATE dbo.tbl_lms_topic
SET TopicName = @TopicName, ContentType = @ContentType, ContentUrl = @ContentUrl, PassPercent = @PassPercent,
    SortOrder = @SortOrder, IsActive = @IsActive, MilestonePercent = @MilestonePercent, MinViewSeconds = @MinViewSeconds,
    ModifiedBy = @ModifiedBy, ModifiedOn = GETDATE()
WHERE Id = @Id AND CourseId = @CourseId",
                    TextParam("@TopicName", name, 200),
                    TextParam("@ContentType", contentType, 10),
                    TextParam("@ContentUrl", contentUrl, 1000),
                    IntParam("@PassPercent", passPercent),
                    IntParam("@SortOrder", sortOrder),
                    BoolParam("@IsActive", isActive),
                    IntParam("@MilestonePercent", milestonePercent),
                    IntParam("@MinViewSeconds", minViewSeconds),
                    TextParam("@ModifiedBy", workman, 50),
                    IntParam("@Id", topicId),
                    IntParam("@CourseId", courseId));
                if (updated == 0)
                {
                    result.Message = "The topic was not updated. Open it from the list and save again.";
                    return result;
                }
                result.Id = topicId;
            }

            result.Ok = true;
            result.Message = activationError == null
                ? "Topic saved."
                : "Topic saved but left inactive. " + activationError;
            return result;
        }

        public static DataTable Questions(int topicId)
        {
            return Query(@"SELECT q.Id, q.QuestionText, q.QuestionType,
CASE q.QuestionType WHEN N'Multi' THEN N'Multiple choice' WHEN N'TrueFalse' THEN N'True or false' ELSE N'Single choice' END AS QuestionTypeText,
ISNULL(STUFF((SELECT N'; ' + o.OptionText + CASE WHEN o.IsCorrect = 1 THEN N' *' ELSE N'' END
    FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id ORDER BY o.SortOrder, o.Id
    FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'') AS AnswerText
FROM dbo.tbl_lms_question q
WHERE q.TopicId = @TopicId AND q.IsActive = 1
ORDER BY q.SortOrder, q.Id", IntParam("@TopicId", topicId));
        }

        public static DataRow Question(int questionId)
        {
            DataTable table = Query(@"SELECT Id, TopicId, QuestionText, ISNULL(QuestionType, N'Single') AS QuestionType
FROM dbo.tbl_lms_question WHERE Id = @Id AND IsActive = 1", IntParam("@Id", questionId));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static DataTable QuestionOptions(int questionId)
        {
            return Query(@"SELECT OptionText, IsCorrect
FROM dbo.tbl_lms_option WHERE QuestionId = @QuestionId ORDER BY SortOrder, Id", IntParam("@QuestionId", questionId));
        }

        public static LmsSaveResult SaveQuestion(int questionId, int topicId, string questionType, string questionText, IList<string> options, IList<int> correctIndexes)
        {
            LmsSaveResult result = new LmsSaveResult();
            questionType = NormalizeQuestionType(questionType);
            questionText = (questionText ?? "").Trim();
            if (questionText.Length == 0)
            {
                result.Message = "Question text is required.";
                return result;
            }
            if (questionText.Length > 1000) questionText = questionText.Substring(0, 1000);
            if (options == null) options = new List<string>();
            HashSet<int> correct = new HashSet<int>();
            if (correctIndexes != null)
            {
                foreach (int index in correctIndexes) correct.Add(index);
            }

            List<string> kept = new List<string>();
            List<bool> marks = new List<bool>();
            for (int i = 0; i < options.Count; i++)
            {
                string text = (options[i] ?? "").Trim();
                if (text.Length == 0)
                {
                    if (correct.Contains(i))
                    {
                        result.Message = "A correct answer cannot be blank.";
                        return result;
                    }
                    for (int j = i + 1; j < options.Count; j++)
                    {
                        if (!string.IsNullOrWhiteSpace(options[j]))
                        {
                            result.Message = "Fill options from the top with no gaps.";
                            return result;
                        }
                    }
                    break;
                }
                if (text.Length > 500) text = text.Substring(0, 500);
                kept.Add(text);
                marks.Add(correct.Contains(i));
            }

            int correctCount = 0;
            foreach (bool mark in marks) if (mark) correctCount++;
            if (questionType == "TrueFalse")
            {
                if (kept.Count != 2 || correctCount != 1)
                {
                    result.Message = "True or false needs True and False, with one of them correct.";
                    return result;
                }
            }
            else if (questionType == "Multi")
            {
                if (kept.Count < 2 || kept.Count > 5 || correctCount < 1)
                {
                    result.Message = "Enter two to five options and mark at least one as correct.";
                    return result;
                }
            }
            else if (kept.Count < 2 || kept.Count > 5 || correctCount != 1)
            {
                result.Message = "Enter two to five options and mark exactly one as correct.";
                return result;
            }

            using (SqlConnection conn = Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int savedId = questionId;
                if (questionId > 0)
                {
                    int updated = Exec(conn, tx, @"UPDATE dbo.tbl_lms_question
SET QuestionText = @QuestionText, QuestionType = @QuestionType
WHERE Id = @Id AND TopicId = @TopicId AND IsActive = 1",
                        TextParam("@QuestionText", questionText, 1000),
                        TextParam("@QuestionType", questionType, 20),
                        IntParam("@Id", questionId),
                        IntParam("@TopicId", topicId));
                    if (updated == 0)
                    {
                        result.Message = "That question was not found on this topic.";
                        return result;
                    }
                    Exec(conn, tx, "DELETE FROM dbo.tbl_lms_option WHERE QuestionId = @Id", IntParam("@Id", questionId));
                }
                else
                {
                    int sort = 1;
                    object sortValue = Scalar(conn, tx, "SELECT ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.tbl_lms_question WHERE TopicId = @TopicId", IntParam("@TopicId", topicId));
                    if (sortValue != null && sortValue != DBNull.Value) sort = Convert.ToInt32(sortValue);
                    object idValue = Scalar(conn, tx, @"INSERT INTO dbo.tbl_lms_question (TopicId, QuestionText, QuestionType, SortOrder, IsActive)
VALUES (@TopicId, @QuestionText, @QuestionType, @SortOrder, 1);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        IntParam("@TopicId", topicId),
                        TextParam("@QuestionText", questionText, 1000),
                        TextParam("@QuestionType", questionType, 20),
                        IntParam("@SortOrder", sort));
                    savedId = Convert.ToInt32(idValue);
                }
                for (int i = 0; i < kept.Count; i++)
                {
                    Exec(conn, tx, @"INSERT INTO dbo.tbl_lms_option (QuestionId, OptionText, IsCorrect, SortOrder)
VALUES (@QuestionId, @OptionText, @IsCorrect, @SortOrder)",
                        IntParam("@QuestionId", savedId),
                        TextParam("@OptionText", kept[i], 500),
                        BoolParam("@IsCorrect", marks[i]),
                        IntParam("@SortOrder", i + 1));
                }
                tx.Commit();
                result.Id = savedId;
            }
            result.Ok = true;
            result.Message = questionId > 0 ? "Question updated." : "Question saved.";
            return result;
        }

        public static LmsSaveResult DeleteQuestion(int questionId, int topicId)
        {
            LmsSaveResult result = new LmsSaveResult();
            SqlConnection conn = null;
            SqlTransaction tx = null;
            try
            {
                conn = Open();
                tx = conn.BeginTransaction();
                object marker = Scalar(conn, tx, @"SELECT Id FROM dbo.tbl_lms_question WITH (UPDLOCK, HOLDLOCK)
WHERE Id = @Id AND TopicId = @TopicId AND IsActive = 1",
                    IntParam("@Id", questionId),
                    IntParam("@TopicId", topicId));
                if (marker == null || marker == DBNull.Value)
                {
                    RollbackQuietly(tx);
                    result.Message = "That question was not found on this topic.";
                    return result;
                }

                object optionCountValue = Scalar(conn, tx, @"SELECT COUNT(*)
FROM dbo.tbl_lms_option WITH (UPDLOCK, HOLDLOCK)
WHERE QuestionId = @Id",
                    IntParam("@Id", questionId));
                int optionCount = Convert.ToInt32(optionCountValue);
                int deletedOptions = Exec(conn, tx, "DELETE FROM dbo.tbl_lms_option WHERE QuestionId = @Id",
                    IntParam("@Id", questionId));
                if (deletedOptions != optionCount)
                {
                    RollbackQuietly(tx);
                    result.Message = "The question could not be deleted. Nothing was changed.";
                    return result;
                }

                int deletedQuestions = Exec(conn, tx, @"DELETE FROM dbo.tbl_lms_question
WHERE Id = @Id AND TopicId = @TopicId AND IsActive = 1",
                    IntParam("@Id", questionId),
                    IntParam("@TopicId", topicId));
                if (deletedQuestions != 1)
                {
                    RollbackQuietly(tx);
                    result.Message = "The question could not be deleted. Nothing was changed.";
                    return result;
                }

                if (!DeactivateIfInvalid(conn, tx, topicId))
                {
                    RollbackQuietly(tx);
                    result.Message = "The question could not be deleted. Nothing was changed.";
                    return result;
                }

                tx.Commit();
            }
            catch (SqlException)
            {
                RollbackQuietly(tx);
                result.Message = "The question could not be deleted. Nothing was changed.";
                return result;
            }
            finally
            {
                DisposeQuietly(tx);
                DisposeQuietly(conn);
            }

            result.Ok = true;
            result.Id = questionId;
            result.Message = "Question deleted.";
            return result;
        }

        private static void RollbackQuietly(SqlTransaction tx)
        {
            if (tx == null) return;
            try { tx.Rollback(); } catch (Exception) { }
        }

        private static void DisposeQuietly(IDisposable disposable)
        {
            if (disposable == null) return;
            try { disposable.Dispose(); } catch (Exception) { }
        }

        public static string TryBindOptional(DropDownList list, string sql, string valueField, string textField)
        {
            list.Items.Clear();
            list.Items.Add(new ListItem("Any", ""));
            try
            {
                DataTable table = Query(sql);
                foreach (DataRow row in table.Rows)
                {
                    string value = Convert.ToString(row[valueField]).Trim();
                    string text = Convert.ToString(row[textField]).Trim();
                    if (value.Length == 0) continue;
                    list.Items.Add(new ListItem(text + " (" + value + ")", value));
                }
                return "";
            }
            catch (Exception ex)
            {
                return textField + " could not be loaded. " + ex.Message;
            }
        }

        public static LmsSaveResult SaveRule(int ruleId, int courseId, string ruleName, bool isActive, string designation, string category, string country, string state, string region, string company, string worksite, IList<string> employeeCodes, string workman)
        {
            LmsSaveResult result = new LmsSaveResult();
            ruleName = (ruleName ?? "").Trim();
            if (ruleName.Length == 0)
            {
                result.Message = "Rule name is required.";
                return result;
            }
            List<string> codes = NormalizeCodes(employeeCodes);
            if (!HasAnyFilter(designation, category, country, state, region, company, worksite) && codes.Count == 0)
            {
                result.Message = "Choose at least one organization filter or employee code. A blank rule is not saved.";
                return result;
            }
            string missing = MissingActiveEmployees(codes);
            if (missing != null)
            {
                result.Message = missing;
                return result;
            }
            if (ruleName.Length > 200) ruleName = ruleName.Substring(0, 200);

            using (SqlConnection conn = Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                if (ruleId <= 0)
                {
                    object id = Scalar(conn, tx, @"INSERT INTO dbo.tbl_lms_assignment_rule
(CourseId, RuleName, IsActive, SkillDesignationDB, SkillCategoryDB, WorkCountry, WorkState, WorkRegion, WorkCompany, Worksite_Code, CreatedBy)
VALUES (@CourseId, @RuleName, @IsActive, @SkillDesignationDB, @SkillCategoryDB, @WorkCountry, @WorkState, @WorkRegion, @WorkCompany, @Worksite_Code, @CreatedBy);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        RuleParameters(courseId, ruleName, isActive, designation, category, country, state, region, company, worksite, workman));
                    ruleId = Convert.ToInt32(id);
                }
                else
                {
                    SqlParameter[] update = RuleParameters(courseId, ruleName, isActive, designation, category, country, state, region, company, worksite, workman);
                    List<SqlParameter> all = new List<SqlParameter>(update);
                    all.Add(IntParam("@Id", ruleId));
                    int updated = Exec(conn, tx, @"UPDATE dbo.tbl_lms_assignment_rule
SET RuleName = @RuleName, IsActive = @IsActive, SkillDesignationDB = @SkillDesignationDB, SkillCategoryDB = @SkillCategoryDB,
    WorkCountry = @WorkCountry, WorkState = @WorkState, WorkRegion = @WorkRegion, WorkCompany = @WorkCompany, Worksite_Code = @Worksite_Code
WHERE Id = @Id AND CourseId = @CourseId", all.ToArray());
                    if (updated == 0)
                    {
                        result.Message = "The rule was not updated. Open it from the list and save again.";
                        return result;
                    }
                }
                Exec(conn, tx, "DELETE FROM dbo.tbl_lms_rule_employee WHERE RuleId = @RuleId", IntParam("@RuleId", ruleId));
                for (int i = 0; i < codes.Count; i++)
                {
                    Exec(conn, tx, "INSERT INTO dbo.tbl_lms_rule_employee (RuleId, WorkmanSL) VALUES (@RuleId, @WorkmanSL)",
                        IntParam("@RuleId", ruleId),
                        TextParam("@WorkmanSL", codes[i], 50));
                }
                tx.Commit();
            }
            result.Ok = true;
            result.Id = ruleId;
            result.Message = "Rule saved. Use Refresh assignments to enroll matching employees.";
            return result;
        }

        public static DataTable PreviewMatches(string designation, string category, string country, string state, string region, string company, string worksite, IList<string> employeeCodes, out string message)
        {
            message = "";
            List<string> codes = NormalizeCodes(employeeCodes);
            if (!HasAnyFilter(designation, category, country, state, region, company, worksite) && codes.Count == 0)
            {
                message = "Choose at least one organization filter or employee code.";
                return new DataTable();
            }
            string missing = MissingActiveEmployees(codes);
            if (missing != null)
            {
                message = missing;
                return new DataTable();
            }
            DataTable table = MatchEmployees(designation, category, country, state, region, company, worksite, codes);
            message = table.Rows.Count.ToString(CultureInfo.InvariantCulture) + " active employees match. The rule is not saved until you click Save rule.";
            return table;
        }

        public static DataTable Rules(int courseId)
        {
            return Query(@"SELECT r.Id, r.RuleName, CASE WHEN r.IsActive = 1 THEN N'Yes' ELSE N'No' END AS ActiveText,
ISNULL(r.SkillDesignationDB, N'') AS SkillDesignationDB, ISNULL(r.SkillCategoryDB, N'') AS SkillCategoryDB,
ISNULL(r.WorkCountry, N'') AS WorkCountry, ISNULL(r.WorkState, N'') AS WorkState, ISNULL(r.WorkRegion, N'') AS WorkRegion,
ISNULL(r.WorkCompany, N'') AS WorkCompany, ISNULL(r.Worksite_Code, N'') AS Worksite_Code,
(SELECT COUNT(*) FROM dbo.tbl_lms_rule_employee e WHERE e.RuleId = r.Id) AS EmployeeCount
FROM dbo.tbl_lms_assignment_rule r WHERE r.CourseId = @CourseId ORDER BY r.Id DESC",
                IntParam("@CourseId", courseId));
        }

        public static DataRow Rule(int ruleId)
        {
            DataTable table = Query(@"SELECT Id, CourseId, RuleName, IsActive, ISNULL(SkillDesignationDB, N'') AS SkillDesignationDB,
ISNULL(SkillCategoryDB, N'') AS SkillCategoryDB, ISNULL(WorkCountry, N'') AS WorkCountry, ISNULL(WorkState, N'') AS WorkState,
ISNULL(WorkRegion, N'') AS WorkRegion, ISNULL(WorkCompany, N'') AS WorkCompany, ISNULL(Worksite_Code, N'') AS Worksite_Code
FROM dbo.tbl_lms_assignment_rule WHERE Id = @Id", IntParam("@Id", ruleId));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static string RuleEmployeeCodes(int ruleId)
        {
            DataTable table = Query("SELECT WorkmanSL FROM dbo.tbl_lms_rule_employee WHERE RuleId = @RuleId ORDER BY WorkmanSL", IntParam("@RuleId", ruleId));
            StringBuilder builder = new StringBuilder();
            foreach (DataRow row in table.Rows)
            {
                if (builder.Length > 0) builder.Append(", ");
                builder.Append(Convert.ToString(row["WorkmanSL"]));
            }
            return builder.ToString();
        }

        public static void DeactivateRule(int ruleId, int courseId)
        {
            Exec("UPDATE dbo.tbl_lms_assignment_rule SET IsActive = 0 WHERE Id = @Id AND CourseId = @CourseId",
                IntParam("@Id", ruleId), IntParam("@CourseId", courseId));
        }

        public static LmsSaveResult Exclude(int courseId, string workmanSL, string reason, string actor)
        {
            LmsSaveResult result = new LmsSaveResult();
            workmanSL = (workmanSL ?? "").Trim();
            reason = (reason ?? "").Trim();
            if (workmanSL.Length == 0)
            {
                result.Message = "Employee code is required.";
                return result;
            }
            if (reason.Length > 200) reason = reason.Substring(0, 200);
            Exec(@"IF NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_assignment_exclude WHERE CourseId = @CourseId AND WorkmanSL = @WorkmanSL)
INSERT INTO dbo.tbl_lms_assignment_exclude (CourseId, WorkmanSL, Reason, CreatedBy) VALUES (@CourseId, @WorkmanSL, @Reason, @CreatedBy)",
                IntParam("@CourseId", courseId),
                TextParam("@WorkmanSL", workmanSL, 50),
                TextParam("@Reason", reason, 200),
                TextParam("@CreatedBy", actor, 50));
            result.Ok = true;
            result.Message = "Employee excluded from future enrollment. Existing attempts and certificates stay.";
            return result;
        }

        public static void RemoveExclude(int excludeId, int courseId)
        {
            Exec("DELETE FROM dbo.tbl_lms_assignment_exclude WHERE Id = @Id AND CourseId = @CourseId",
                IntParam("@Id", excludeId), IntParam("@CourseId", courseId));
        }

        public static DataTable Excludes(int courseId)
        {
            return Query(@"SELECT Id, WorkmanSL, ISNULL(Reason, N'') AS Reason, CONVERT(varchar(16), CreatedOn, 120) AS CreatedOnText
FROM dbo.tbl_lms_assignment_exclude WHERE CourseId = @CourseId ORDER BY WorkmanSL", IntParam("@CourseId", courseId));
        }

        public static int RefreshEnrollments(int courseId, string workmanOrEmpty)
        {
            string workman = string.IsNullOrWhiteSpace(workmanOrEmpty) ? null : workmanOrEmpty.Trim();
            int inserted = Exec(@"INSERT INTO dbo.tbl_lms_enrollment (CourseId, WorkmanSL, Status, AssignedOn)
SELECT DISTINCT r.CourseId, e.WorkmanSL, N'Assigned', GETDATE()
FROM dbo.tbl_lms_assignment_rule r
INNER JOIN dbo.tbl_lms_course c ON c.Id = r.CourseId AND c.IsActive = 1
INNER JOIN dbo.tbl_Employee_Mustertable e ON e.WorkStatus = N'Active'
WHERE r.IsActive = 1
AND (@CourseId IS NULL OR r.CourseId = @CourseId)
AND (@WorkmanSL IS NULL OR e.WorkmanSL = @WorkmanSL)
AND e.WorkmanSL IS NOT NULL AND LTRIM(RTRIM(e.WorkmanSL)) <> N''
AND (r.SkillDesignationDB IS NULL OR e.SkillDesignationDB = r.SkillDesignationDB)
AND (r.SkillCategoryDB IS NULL OR e.SkillCategoryDB = r.SkillCategoryDB)
AND (r.WorkCountry IS NULL OR e.WorkCountry = r.WorkCountry)
AND (r.WorkState IS NULL OR e.WorkState = r.WorkState)
AND (r.WorkRegion IS NULL OR e.WorkRegion = r.WorkRegion)
AND (r.WorkCompany IS NULL OR e.WorkCompany = r.WorkCompany)
AND (r.Worksite_Code IS NULL OR e.Worksite_Code = r.Worksite_Code)
AND (
    NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_rule_employee re WHERE re.RuleId = r.Id)
    OR EXISTS (SELECT 1 FROM dbo.tbl_lms_rule_employee re WHERE re.RuleId = r.Id AND re.WorkmanSL = e.WorkmanSL)
)
AND (
    r.SkillDesignationDB IS NOT NULL OR r.SkillCategoryDB IS NOT NULL OR r.WorkCountry IS NOT NULL
    OR r.WorkState IS NOT NULL OR r.WorkRegion IS NOT NULL OR r.WorkCompany IS NOT NULL
    OR r.Worksite_Code IS NOT NULL
    OR EXISTS (SELECT 1 FROM dbo.tbl_lms_rule_employee re2 WHERE re2.RuleId = r.Id)
)
AND NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_assignment_exclude x WHERE x.CourseId = r.CourseId AND x.WorkmanSL = e.WorkmanSL)
AND NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_enrollment en WHERE en.CourseId = r.CourseId AND en.WorkmanSL = e.WorkmanSL)",
                IntOrNull("@CourseId", courseId),
                TextOrNull("@WorkmanSL", workman, 50));
            EnsureProgress(courseId, workman);
            return inserted;
        }

        public static DataTable Enrollments(int courseId)
        {
            return Query(@"SELECT en.WorkmanSL, ISNULL(e.FullName, N'') AS FullName, en.Status, CONVERT(varchar(16), en.AssignedOn, 120) AS AssignedOnText
FROM dbo.tbl_lms_enrollment en
LEFT JOIN dbo.tbl_Employee_Mustertable e ON e.WorkmanSL = en.WorkmanSL
WHERE en.CourseId = @CourseId
ORDER BY en.WorkmanSL", IntParam("@CourseId", courseId));
        }

        public static DataTable MyTopics(string workman)
        {
            RefreshEnrollments(0, workman);
            return Query(@"SELECT t.Id AS TopicId, c.CourseName, t.TopicName, t.ContentType,
CASE WHEN t.IsActive = 0 THEN N'Not published' ELSE ISNULL(p.Status, N'Assigned') END AS Status,
CASE WHEN p.BestScore IS NULL THEN N'' ELSE CAST(p.BestScore AS nvarchar(10)) END AS BestScoreText,
CASE WHEN t.IsActive = 1 THEN 1 ELSE 0 END AS CanOpen,
ISNULL(cert.Id, 0) AS CertificateId
FROM dbo.tbl_lms_enrollment en
INNER JOIN dbo.tbl_lms_course c ON c.Id = en.CourseId AND c.IsActive = 1
INNER JOIN dbo.tbl_lms_topic t ON t.CourseId = c.Id
LEFT JOIN dbo.tbl_lms_topic_progress p ON p.EnrollmentId = en.Id AND p.TopicId = t.Id
LEFT JOIN dbo.tbl_lms_certificate cert ON cert.WorkmanSL = en.WorkmanSL AND cert.TopicId = t.Id AND cert.Scope = N'Topic'
WHERE en.WorkmanSL = @WorkmanSL
UNION ALL
SELECT 0, c.CourseName, N'(No topics yet)', N'', N'Assigned', N'', 0, 0
FROM dbo.tbl_lms_enrollment en
INNER JOIN dbo.tbl_lms_course c ON c.Id = en.CourseId AND c.IsActive = 1
WHERE en.WorkmanSL = @WorkmanSL
AND NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_topic t WHERE t.CourseId = c.Id)
ORDER BY CourseName, TopicId", TextParam("@WorkmanSL", workman, 50));
        }

        public static DataTable MyCourseCertificates(string workman)
        {
            return Query(@"SELECT cert.Id, cert.CertificateNo, c.CourseName, cert.ScorePercent, CONVERT(varchar(16), cert.IssuedOn, 120) AS IssuedOnText
FROM dbo.tbl_lms_certificate cert
INNER JOIN dbo.tbl_lms_course c ON c.Id = cert.CourseId
WHERE cert.WorkmanSL = @WorkmanSL AND cert.Scope = N'Course'
ORDER BY cert.IssuedOn DESC", TextParam("@WorkmanSL", workman, 50));
        }

        public static DataRow LearnerTopic(string workman, int topicId)
        {
            DataTable table = Query(@"SELECT t.Id, t.TopicName, t.ContentType, t.ContentUrl, t.PassPercent, t.MilestonePercent, t.MinViewSeconds, c.CourseName,
p.ContentOpenedOn, p.ContentCompletedOn, p.ProgressUpdatedOn, ISNULL(p.ProgressPercent, 0) AS ProgressPercent, ISNULL(cert.Id, 0) AS CertificateId
FROM dbo.tbl_lms_topic t
INNER JOIN dbo.tbl_lms_course c ON c.Id = t.CourseId AND c.IsActive = 1
INNER JOIN dbo.tbl_lms_enrollment en ON en.CourseId = c.Id AND en.WorkmanSL = @WorkmanSL
LEFT JOIN dbo.tbl_lms_topic_progress p ON p.EnrollmentId = en.Id AND p.TopicId = t.Id
LEFT JOIN dbo.tbl_lms_certificate cert ON cert.WorkmanSL = en.WorkmanSL AND cert.TopicId = t.Id AND cert.Scope = N'Topic'
WHERE t.Id = @TopicId AND t.IsActive = 1",
                TextParam("@WorkmanSL", workman, 50),
                IntParam("@TopicId", topicId));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static bool MarkContentOpened(string workman, int topicId)
        {
            if (LearnerTopic(workman, topicId) == null) return false;
            EnsureProgress(0, workman);
            Exec(@"UPDATE p
SET ContentOpenedOn = ISNULL(p.ContentOpenedOn, GETDATE()),
    Status = CASE WHEN p.PassedOn IS NULL THEN N'Opened' ELSE p.Status END
FROM dbo.tbl_lms_topic_progress p
INNER JOIN dbo.tbl_lms_enrollment en ON en.Id = p.EnrollmentId
WHERE en.WorkmanSL = @WorkmanSL AND p.TopicId = @TopicId",
                TextParam("@WorkmanSL", workman, 50),
                IntParam("@TopicId", topicId));
            Exec(@"UPDATE en SET Status = CASE WHEN en.Status = N'Assigned' THEN N'InProgress' ELSE en.Status END
FROM dbo.tbl_lms_enrollment en
INNER JOIN dbo.tbl_lms_topic t ON t.CourseId = en.CourseId
WHERE en.WorkmanSL = @WorkmanSL AND t.Id = @TopicId",
                TextParam("@WorkmanSL", workman, 50),
                IntParam("@TopicId", topicId));
            return true;
        }

        public static string PlayerKind(string contentType, string url)
        {
            string path = url ?? "";
            int query = path.IndexOf('?');
            if (query >= 0) path = path.Substring(0, query);
            path = path.ToLowerInvariant();
            if (YoutubeId(url) != null) return "youtube";
            if (path.EndsWith(".mp4") || path.EndsWith(".webm") || path.EndsWith(".ogg") || path.EndsWith(".m4v")) return "video";
            if (path.EndsWith(".jpg") || path.EndsWith(".jpeg") || path.EndsWith(".png") || path.EndsWith(".gif") || path.EndsWith(".webp")) return "image";
            if (path.EndsWith(".pdf") || string.Equals(contentType, "PDF", StringComparison.OrdinalIgnoreCase)) return "pdf";
            return "embed";
        }

        public static LmsMilestoneResult RecordMilestone(string workman, int topicId, string mode, int reportedPercent)
        {
            LmsMilestoneResult result = new LmsMilestoneResult();
            DataRow topic = LearnerTopic(workman, topicId);
            if (topic == null)
            {
                result.Message = "This topic is not assigned to you.";
                return result;
            }
            MarkContentOpened(workman, topicId);
            int stored = Convert.ToInt32(topic["ProgressPercent"]);
            int milestone = Convert.ToInt32(topic["MilestonePercent"]);
            int minView = Convert.ToInt32(topic["MinViewSeconds"]);
            if (milestone < 1) milestone = 1;
            if (milestone > 100) milestone = 100;
            if (minView < 10) minView = 10;
            if (topic["ContentCompletedOn"] != DBNull.Value)
            {
                result.Progress = stored;
                result.Complete = true;
                return result;
            }

            DateTime updated = DateTime.MinValue;
            if (topic["ProgressUpdatedOn"] != DBNull.Value) updated = Convert.ToDateTime(topic["ProgressUpdatedOn"]);
            int next = stored;
            string persistedMode = PlayerKind(Convert.ToString(topic["ContentType"]), Convert.ToString(topic["ContentUrl"]));
            if (!string.Equals(mode, persistedMode, StringComparison.OrdinalIgnoreCase))
            {
                mode = persistedMode;
            }
            if (string.Equals(mode, "video", StringComparison.OrdinalIgnoreCase) || string.Equals(mode, "youtube", StringComparison.OrdinalIgnoreCase))
            {
                if (reportedPercent < 0) reportedPercent = 0;
                if (reportedPercent > 100) reportedPercent = 100;
                if (reportedPercent > stored) next = Math.Min(reportedPercent, stored + 10);
            }
            else
            {
                if (updated != DateTime.MinValue && (DateTime.Now - updated).TotalSeconds < 4)
                {
                    result.Progress = stored;
                    return result;
                }
                int step = (int)Math.Round(100.0 * 5 / minView, MidpointRounding.AwayFromZero);
                if (step < 1) step = 1;
                next = Math.Min(100, stored + step);
            }

            bool complete = next >= milestone;
            Exec(@"UPDATE p
SET ProgressPercent = @Progress,
    ProgressUpdatedOn = GETDATE(),
    ContentOpenedOn = ISNULL(p.ContentOpenedOn, GETDATE()),
    ContentCompletedOn = CASE WHEN @Complete = 1 THEN ISNULL(p.ContentCompletedOn, GETDATE()) ELSE p.ContentCompletedOn END
FROM dbo.tbl_lms_topic_progress p
INNER JOIN dbo.tbl_lms_enrollment en ON en.Id = p.EnrollmentId
WHERE en.WorkmanSL = @WorkmanSL AND p.TopicId = @TopicId",
                IntParam("@Progress", next),
                BoolParam("@Complete", complete),
                TextParam("@WorkmanSL", workman, 50),
                IntParam("@TopicId", topicId));
            result.Progress = next;
            result.Complete = complete;
            return result;
        }

        public static string YoutubeId(string url)
        {
            Uri uri;
            if (!Uri.TryCreate((url ?? "").Trim(), UriKind.Absolute, out uri)) return null;
            if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) return null;
            string host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www.")) host = host.Substring(4);
            string id = null;
            if (host == "youtu.be")
            {
                id = uri.AbsolutePath.Trim('/');
            }
            else if (host == "youtube.com" || host == "m.youtube.com" || host == "music.youtube.com" || host == "youtube-nocookie.com")
            {
                string[] bits = uri.AbsolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                if (bits.Length >= 2 && (string.Equals(bits[0], "embed", StringComparison.OrdinalIgnoreCase) || string.Equals(bits[0], "shorts", StringComparison.OrdinalIgnoreCase) || string.Equals(bits[0], "live", StringComparison.OrdinalIgnoreCase))) id = bits[1];
                else if (bits.Length >= 1 && string.Equals(bits[0], "watch", StringComparison.OrdinalIgnoreCase)) id = QueryValue(uri.Query, "v");
            }
            if (string.IsNullOrEmpty(id)) return null;
            int cut = id.IndexOfAny(new[] { '?', '&', '/' });
            if (cut >= 0) id = id.Substring(0, cut);
            if (id.Length < 6 || id.Length > 20) return null;
            return id;
        }

        private static string NormalizeContentUrl(string contentUrl)
        {
            string url = (contentUrl ?? "").Trim();
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                string https = "https://" + url.Substring("http://".Length);
                if (YoutubeId(https) != null) return https;
            }
            return url;
        }

        private static string QueryValue(string query, string key)
        {
            string text = query ?? "";
            if (text.StartsWith("?")) text = text.Substring(1);
            string[] parts = text.Split('&');
            for (int i = 0; i < parts.Length; i++)
            {
                int eq = parts[i].IndexOf('=');
                if (eq <= 0) continue;
                if (!string.Equals(parts[i].Substring(0, eq), key, StringComparison.OrdinalIgnoreCase)) continue;
                return Uri.UnescapeDataString(parts[i].Substring(eq + 1));
            }
            return null;
        }

        private static string NormalizeContentType(string contentType)
        {
            if (string.Equals(contentType, "Video", StringComparison.OrdinalIgnoreCase)) return "Video";
            if (string.Equals(contentType, "Image", StringComparison.OrdinalIgnoreCase)) return "Image";
            if (string.Equals(contentType, "Embed", StringComparison.OrdinalIgnoreCase)) return "Embed";
            return "PDF";
        }

        public static DataTable QuizQuestions(int topicId)
        {
            return Query(@"SELECT Id, QuestionText, ISNULL(QuestionType, N'Single') AS QuestionType FROM dbo.tbl_lms_question
WHERE TopicId = @TopicId AND IsActive = 1 ORDER BY SortOrder, Id", IntParam("@TopicId", topicId));
        }

        public static DataTable QuizOptions(int topicId)
        {
            return Query(@"SELECT o.Id, o.QuestionId, o.OptionText
FROM dbo.tbl_lms_option o
INNER JOIN dbo.tbl_lms_question q ON q.Id = o.QuestionId
WHERE q.TopicId = @TopicId AND q.IsActive = 1
ORDER BY o.QuestionId, o.SortOrder, o.Id", IntParam("@TopicId", topicId));
        }

        public static LmsAttemptResult SubmitAttempt(string workman, int topicId, IDictionary<int, List<int>> answers)
        {
            LmsAttemptResult result = new LmsAttemptResult();
            DataRow topic = LearnerTopic(workman, topicId);
            if (topic == null)
            {
                result.Message = "This topic is not assigned to you.";
                return result;
            }
            if (topic["ContentCompletedOn"] == DBNull.Value)
            {
                result.Message = "Finish the content milestone before taking the quiz.";
                return result;
            }

            DataTable key = Query(@"SELECT q.Id AS QuestionId, o.Id AS OptionId, o.IsCorrect
FROM dbo.tbl_lms_question q
INNER JOIN dbo.tbl_lms_option o ON o.QuestionId = q.Id
WHERE q.TopicId = @TopicId AND q.IsActive = 1", IntParam("@TopicId", topicId));
            Dictionary<int, HashSet<int>> correct = new Dictionary<int, HashSet<int>>();
            Dictionary<int, HashSet<int>> valid = new Dictionary<int, HashSet<int>>();
            foreach (DataRow row in key.Rows)
            {
                int questionId = Convert.ToInt32(row["QuestionId"]);
                int optionId = Convert.ToInt32(row["OptionId"]);
                if (!valid.ContainsKey(questionId)) valid[questionId] = new HashSet<int>();
                if (!correct.ContainsKey(questionId)) correct[questionId] = new HashSet<int>();
                valid[questionId].Add(optionId);
                if (Convert.ToBoolean(row["IsCorrect"])) correct[questionId].Add(optionId);
            }
            List<int> scored = new List<int>();
            foreach (int questionId in correct.Keys)
            {
                if (correct[questionId].Count > 0) scored.Add(questionId);
            }
            if (scored.Count == 0)
            {
                result.Message = "This topic has no questions yet.";
                return result;
            }

            Dictionary<int, HashSet<int>> chosen = new Dictionary<int, HashSet<int>>();
            int right = 0;
            foreach (int questionId in scored)
            {
                HashSet<int> selected = new HashSet<int>();
                List<int> posted;
                if (answers != null && answers.TryGetValue(questionId, out posted) && posted != null)
                {
                    foreach (int optionId in posted)
                    {
                        if (valid[questionId].Contains(optionId)) selected.Add(optionId);
                    }
                }
                chosen[questionId] = selected;
                if (selected.SetEquals(correct[questionId])) right++;
            }
            int score = (int)Math.Round(100.0 * right / scored.Count, MidpointRounding.AwayFromZero);
            int passPercent = Convert.ToInt32(topic["PassPercent"]);
            bool passed = score >= passPercent;

            using (SqlConnection conn = Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                object attemptValue = Scalar(conn, tx, @"INSERT INTO dbo.tbl_lms_attempt (TopicId, WorkmanSL, ScorePercent, Passed)
VALUES (@TopicId, @WorkmanSL, @ScorePercent, @Passed);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    IntParam("@TopicId", topicId),
                    TextParam("@WorkmanSL", workman, 50),
                    IntParam("@ScorePercent", score),
                    BoolParam("@Passed", passed));
                int attemptId = Convert.ToInt32(attemptValue);
                foreach (int questionId in scored)
                {
                    HashSet<int> selected = chosen[questionId];
                    if (selected.Count == 0)
                    {
                        Exec(conn, tx, @"INSERT INTO dbo.tbl_lms_attempt_answer (AttemptId, QuestionId, OptionId, IsCorrect)
VALUES (@AttemptId, @QuestionId, NULL, 0)",
                            IntParam("@AttemptId", attemptId),
                            IntParam("@QuestionId", questionId));
                        continue;
                    }
                    foreach (int optionId in selected)
                    {
                        Exec(conn, tx, @"INSERT INTO dbo.tbl_lms_attempt_answer (AttemptId, QuestionId, OptionId, IsCorrect)
VALUES (@AttemptId, @QuestionId, @OptionId, @IsCorrect)",
                            IntParam("@AttemptId", attemptId),
                            IntParam("@QuestionId", questionId),
                            IntParam("@OptionId", optionId),
                            BoolParam("@IsCorrect", correct[questionId].Contains(optionId)));
                    }
                }

                Exec(conn, tx, @"UPDATE p
SET BestScore = CASE WHEN p.BestScore IS NULL OR @Score > p.BestScore THEN @Score ELSE p.BestScore END,
    PassedOn = CASE WHEN @Passed = 1 THEN ISNULL(p.PassedOn, GETDATE()) ELSE p.PassedOn END,
    Status = CASE WHEN @Passed = 1 THEN N'Passed' WHEN p.PassedOn IS NOT NULL THEN p.Status ELSE N'Failed' END
FROM dbo.tbl_lms_topic_progress p
INNER JOIN dbo.tbl_lms_enrollment en ON en.Id = p.EnrollmentId
INNER JOIN dbo.tbl_lms_topic t ON t.Id = p.TopicId AND t.CourseId = en.CourseId
WHERE en.WorkmanSL = @WorkmanSL AND p.TopicId = @TopicId",
                    IntParam("@Score", score),
                    BoolParam("@Passed", passed),
                    TextParam("@WorkmanSL", workman, 50),
                    IntParam("@TopicId", topicId));

                int topicCertificateId = 0;
                int courseCertificateId = 0;
                if (passed)
                {
                    topicCertificateId = UpsertTopicCertificate(conn, tx, workman, topicId, score);
                    courseCertificateId = UpsertCourseCertificateIfComplete(conn, tx, workman, topicId);
                }
                UpdateEnrollmentStatus(conn, tx, workman, topicId);
                tx.Commit();
                result.TopicCertificateId = topicCertificateId;
                result.CourseCertificateId = courseCertificateId;
            }

            result.Ok = true;
            result.ScorePercent = score;
            result.PassPercent = passPercent;
            result.Passed = passed;
            result.Message = passed
                ? "Passed with " + score.ToString(CultureInfo.InvariantCulture) + "%."
                : "Score " + score.ToString(CultureInfo.InvariantCulture) + "%. Pass mark is " + passPercent.ToString(CultureInfo.InvariantCulture) + "%. You can retake the quiz.";
            return result;
        }

        public static LmsCertificateInfo Certificate(int certificateId, string workman, bool admin)
        {
            DataTable table = Query(@"SELECT cert.Id, cert.CertificateNo, cert.Scope, c.CourseName, ISNULL(t.TopicName, N'') AS TopicName,
cert.WorkmanSL, cert.EmployeeName, ISNULL(cert.Designation, N'') AS Designation, cert.ScorePercent, cert.IssuedOn
FROM dbo.tbl_lms_certificate cert
INNER JOIN dbo.tbl_lms_course c ON c.Id = cert.CourseId
LEFT JOIN dbo.tbl_lms_topic t ON t.Id = cert.TopicId
WHERE cert.Id = @Id AND (@Admin = 1 OR cert.WorkmanSL = @WorkmanSL)",
                IntParam("@Id", certificateId),
                BoolParam("@Admin", admin),
                TextParam("@WorkmanSL", workman, 50));
            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            LmsCertificateInfo info = new LmsCertificateInfo();
            info.Id = Convert.ToInt32(row["Id"]);
            info.CertificateNo = Convert.ToString(row["CertificateNo"]);
            info.Scope = Convert.ToString(row["Scope"]);
            info.CourseName = Convert.ToString(row["CourseName"]);
            info.TopicName = Convert.ToString(row["TopicName"]);
            info.WorkmanSL = Convert.ToString(row["WorkmanSL"]);
            info.EmployeeName = Convert.ToString(row["EmployeeName"]);
            info.Designation = Convert.ToString(row["Designation"]);
            info.ScorePercent = Convert.ToInt32(row["ScorePercent"]);
            info.IssuedOn = Convert.ToDateTime(row["IssuedOn"]);
            return info;
        }

        private static int UpsertTopicCertificate(SqlConnection conn, SqlTransaction tx, string workman, int topicId, int score)
        {
            object existing = Scalar(conn, tx, @"SELECT Id FROM dbo.tbl_lms_certificate
WHERE WorkmanSL = @WorkmanSL AND TopicId = @TopicId AND Scope = N'Topic'",
                TextParam("@WorkmanSL", workman, 50), IntParam("@TopicId", topicId));
            if (existing != null && existing != DBNull.Value)
            {
                int id = Convert.ToInt32(existing);
                Exec(conn, tx, "UPDATE dbo.tbl_lms_certificate SET ScorePercent = @Score WHERE Id = @Id",
                    IntParam("@Score", score), IntParam("@Id", id));
                return id;
            }
            DataRow person = Person(conn, tx, workman);
            object courseValue = Scalar(conn, tx, "SELECT CourseId FROM dbo.tbl_lms_topic WHERE Id = @TopicId", IntParam("@TopicId", topicId));
            string number = NextCertificateNo(conn, tx);
            object idValue = Scalar(conn, tx, @"INSERT INTO dbo.tbl_lms_certificate
(CertificateNo, Scope, CourseId, TopicId, WorkmanSL, EmployeeName, Designation, ScorePercent)
VALUES (@CertificateNo, N'Topic', @CourseId, @TopicId, @WorkmanSL, @EmployeeName, @Designation, @Score);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                TextParam("@CertificateNo", number, 30),
                IntParam("@CourseId", Convert.ToInt32(courseValue)),
                IntParam("@TopicId", topicId),
                TextParam("@WorkmanSL", workman, 50),
                TextParam("@EmployeeName", Convert.ToString(person["FullName"]), 200),
                TextParam("@Designation", Convert.ToString(person["SkillDesignation"]), 200),
                IntParam("@Score", score));
            return Convert.ToInt32(idValue);
        }

        private static int UpsertCourseCertificateIfComplete(SqlConnection conn, SqlTransaction tx, string workman, int topicId)
        {
            object courseValue = Scalar(conn, tx, "SELECT CourseId FROM dbo.tbl_lms_topic WHERE Id = @TopicId", IntParam("@TopicId", topicId));
            int courseId = Convert.ToInt32(courseValue);
            object missing = Scalar(conn, tx, @"SELECT COUNT(*)
FROM dbo.tbl_lms_topic t
WHERE t.CourseId = @CourseId AND t.IsActive = 1
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_lms_topic_progress p
    INNER JOIN dbo.tbl_lms_enrollment en ON en.Id = p.EnrollmentId
    WHERE en.WorkmanSL = @WorkmanSL AND en.CourseId = t.CourseId AND p.TopicId = t.Id AND p.PassedOn IS NOT NULL
)", IntParam("@CourseId", courseId), TextParam("@WorkmanSL", workman, 50));
            if (Convert.ToInt32(missing) > 0) return 0;

            object average = Scalar(conn, tx, @"SELECT CAST(ROUND(AVG(CAST(p.BestScore AS decimal(6,2))), 0) AS int)
FROM dbo.tbl_lms_topic_progress p
INNER JOIN dbo.tbl_lms_enrollment en ON en.Id = p.EnrollmentId
INNER JOIN dbo.tbl_lms_topic t ON t.Id = p.TopicId AND t.IsActive = 1 AND t.CourseId = en.CourseId
WHERE en.WorkmanSL = @WorkmanSL AND en.CourseId = @CourseId AND p.PassedOn IS NOT NULL",
                TextParam("@WorkmanSL", workman, 50), IntParam("@CourseId", courseId));
            int score = average == null || average == DBNull.Value ? 0 : Convert.ToInt32(average);
            object existing = Scalar(conn, tx, @"SELECT Id FROM dbo.tbl_lms_certificate
WHERE WorkmanSL = @WorkmanSL AND CourseId = @CourseId AND Scope = N'Course'",
                TextParam("@WorkmanSL", workman, 50), IntParam("@CourseId", courseId));
            if (existing != null && existing != DBNull.Value)
            {
                int id = Convert.ToInt32(existing);
                Exec(conn, tx, "UPDATE dbo.tbl_lms_certificate SET ScorePercent = @Score WHERE Id = @Id",
                    IntParam("@Score", score), IntParam("@Id", id));
                return id;
            }
            DataRow person = Person(conn, tx, workman);
            string number = NextCertificateNo(conn, tx);
            object idValue = Scalar(conn, tx, @"INSERT INTO dbo.tbl_lms_certificate
(CertificateNo, Scope, CourseId, TopicId, WorkmanSL, EmployeeName, Designation, ScorePercent)
VALUES (@CertificateNo, N'Course', @CourseId, NULL, @WorkmanSL, @EmployeeName, @Designation, @Score);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                TextParam("@CertificateNo", number, 30),
                IntParam("@CourseId", courseId),
                TextParam("@WorkmanSL", workman, 50),
                TextParam("@EmployeeName", Convert.ToString(person["FullName"]), 200),
                TextParam("@Designation", Convert.ToString(person["SkillDesignation"]), 200),
                IntParam("@Score", score));
            return Convert.ToInt32(idValue);
        }

        private static void UpdateEnrollmentStatus(SqlConnection conn, SqlTransaction tx, string workman, int topicId)
        {
            Exec(conn, tx, @"UPDATE en
SET Status = CASE WHEN missing.Remaining = 0 THEN N'Completed' ELSE N'InProgress' END,
    CompletedOn = CASE WHEN missing.Remaining = 0 THEN ISNULL(en.CompletedOn, GETDATE()) ELSE en.CompletedOn END
FROM dbo.tbl_lms_enrollment en
INNER JOIN dbo.tbl_lms_topic currentTopic ON currentTopic.CourseId = en.CourseId AND currentTopic.Id = @TopicId
CROSS APPLY (
    SELECT COUNT(*) AS Remaining
    FROM dbo.tbl_lms_topic t
    WHERE t.CourseId = en.CourseId AND t.IsActive = 1
    AND NOT EXISTS (
        SELECT 1 FROM dbo.tbl_lms_topic_progress p
        WHERE p.EnrollmentId = en.Id AND p.TopicId = t.Id AND p.PassedOn IS NOT NULL
    )
) missing
WHERE en.WorkmanSL = @WorkmanSL",
                IntParam("@TopicId", topicId),
                TextParam("@WorkmanSL", workman, 50));
        }

        private static DataRow Person(SqlConnection conn, SqlTransaction tx, string workman)
        {
            DataTable table = Query(conn, tx, "SELECT ISNULL(FullName, N'') AS FullName, ISNULL(SkillDesignation, N'') AS SkillDesignation FROM dbo.tbl_Employee_Mustertable WHERE WorkmanSL = @WorkmanSL",
                TextParam("@WorkmanSL", workman, 50));
            if (table.Rows.Count == 0)
            {
                DataTable blank = new DataTable();
                blank.Columns.Add("FullName");
                blank.Columns.Add("SkillDesignation");
                DataRow row = blank.NewRow();
                row["FullName"] = workman;
                row["SkillDesignation"] = "";
                return row;
            }
            return table.Rows[0];
        }

        private static string NextCertificateNo(SqlConnection conn, SqlTransaction tx)
        {
            string prefix = "LMS-" + DateTime.Now.Year.ToString(CultureInfo.InvariantCulture) + "-";
            object max = Scalar(conn, tx, @"SELECT ISNULL(MAX(CAST(RIGHT(CertificateNo, 5) AS INT)), 0)
FROM dbo.tbl_lms_certificate WITH (UPDLOCK, HOLDLOCK)
WHERE CertificateNo LIKE @Prefix + N'%'", TextParam("@Prefix", prefix, 20));
            int next = Convert.ToInt32(max) + 1;
            return prefix + next.ToString("00000", CultureInfo.InvariantCulture);
        }

        private static void EnsureProgress(int courseId, string workman)
        {
            Exec(@"INSERT INTO dbo.tbl_lms_topic_progress (EnrollmentId, TopicId, Status)
SELECT en.Id, t.Id, N'Assigned'
FROM dbo.tbl_lms_enrollment en
INNER JOIN dbo.tbl_lms_topic t ON t.CourseId = en.CourseId AND t.IsActive = 1
WHERE (@CourseId IS NULL OR en.CourseId = @CourseId)
AND (@WorkmanSL IS NULL OR en.WorkmanSL = @WorkmanSL)
AND NOT EXISTS (SELECT 1 FROM dbo.tbl_lms_topic_progress p WHERE p.EnrollmentId = en.Id AND p.TopicId = t.Id)",
                IntOrNull("@CourseId", courseId),
                TextOrNull("@WorkmanSL", workman, 50));
        }

        private static DataTable MatchEmployees(string designation, string category, string country, string state, string region, string company, string worksite, IList<string> codes)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(@"SELECT TOP 200 e.WorkmanSL, ISNULL(e.FullName, N'') AS FullName, ISNULL(e.SkillDesignation, N'') AS SkillDesignation,
ISNULL(e.WorkRegion, N'') AS WorkRegion, ISNULL(e.WorkCompany, N'') AS WorkCompany
FROM dbo.tbl_Employee_Mustertable e
WHERE e.WorkStatus = N'Active'");
            List<SqlParameter> parameters = new List<SqlParameter>();
            AddEquals(sql, parameters, "e.SkillDesignationDB", "@SkillDesignationDB", designation);
            AddEquals(sql, parameters, "e.SkillCategoryDB", "@SkillCategoryDB", category);
            AddEquals(sql, parameters, "e.WorkCountry", "@WorkCountry", country);
            AddEquals(sql, parameters, "e.WorkState", "@WorkState", state);
            AddEquals(sql, parameters, "e.WorkRegion", "@WorkRegion", region);
            AddEquals(sql, parameters, "e.WorkCompany", "@WorkCompany", company);
            AddEquals(sql, parameters, "e.Worksite_Code", "@Worksite_Code", worksite);
            if (codes.Count > 0)
            {
                sql.Append(" AND e.WorkmanSL IN (");
                for (int i = 0; i < codes.Count; i++)
                {
                    if (i > 0) sql.Append(", ");
                    string name = "@Code" + i.ToString(CultureInfo.InvariantCulture);
                    sql.Append(name);
                    parameters.Add(TextParam(name, codes[i], 50));
                }
                sql.Append(")");
            }
            sql.Append(" ORDER BY e.WorkmanSL");
            return Query(sql.ToString(), parameters.ToArray());
        }

        private static void AddEquals(StringBuilder sql, List<SqlParameter> parameters, string column, string parameterName, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            sql.Append(" AND ").Append(column).Append(" = ").Append(parameterName);
            parameters.Add(TextParam(parameterName, value.Trim(), 100));
        }

        private static string MissingActiveEmployees(IList<string> codes)
        {
            List<string> missing = new List<string>();
            for (int i = 0; i < codes.Count; i++)
            {
                object found = Scalar("SELECT COUNT(*) FROM dbo.tbl_Employee_Mustertable WHERE WorkmanSL = @WorkmanSL AND WorkStatus = N'Active'",
                    TextParam("@WorkmanSL", codes[i], 50));
                if (Convert.ToInt32(found) == 0) missing.Add(codes[i]);
            }
            if (missing.Count == 0) return null;
            return "These employee codes are not active: " + string.Join(", ", missing.ToArray());
        }

        private static List<string> NormalizeCodes(IList<string> employeeCodes)
        {
            List<string> codes = new List<string>();
            if (employeeCodes == null) return codes;
            for (int i = 0; i < employeeCodes.Count; i++)
            {
                string code = (employeeCodes[i] ?? "").Trim();
                if (code.Length == 0 || codes.Exists(delegate (string existing) { return string.Equals(existing, code, StringComparison.OrdinalIgnoreCase); })) continue;
                codes.Add(code);
            }
            return codes;
        }

        public static List<string> SplitCodes(string raw)
        {
            List<string> codes = new List<string>();
            if (string.IsNullOrWhiteSpace(raw)) return codes;
            string[] parts = raw.Split(new char[] { ',', ';', '\r', '\n', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++) codes.Add(parts[i]);
            return codes;
        }

        private static bool HasAnyFilter(string designation, string category, string country, string state, string region, string company, string worksite)
        {
            return !string.IsNullOrWhiteSpace(designation)
                || !string.IsNullOrWhiteSpace(category)
                || !string.IsNullOrWhiteSpace(country)
                || !string.IsNullOrWhiteSpace(state)
                || !string.IsNullOrWhiteSpace(region)
                || !string.IsNullOrWhiteSpace(company)
                || !string.IsNullOrWhiteSpace(worksite);
        }

        private static SqlParameter[] RuleParameters(int courseId, string ruleName, bool isActive, string designation, string category, string country, string state, string region, string company, string worksite, string workman)
        {
            return new SqlParameter[]
            {
                IntParam("@CourseId", courseId),
                TextParam("@RuleName", ruleName, 200),
                BoolParam("@IsActive", isActive),
                TextOrNull("@SkillDesignationDB", designation, 100),
                TextOrNull("@SkillCategoryDB", category, 100),
                TextOrNull("@WorkCountry", country, 100),
                TextOrNull("@WorkState", state, 100),
                TextOrNull("@WorkRegion", region, 100),
                TextOrNull("@WorkCompany", company, 100),
                TextOrNull("@Worksite_Code", worksite, 100),
                TextParam("@CreatedBy", workman, 50)
            };
        }

        private static string TopicActivationError(int topicId, string contentUrl)
        {
            if (ValidateContent(contentUrl) != null) return "Add an https link or upload a PDF, video, or image.";
            if (topicId <= 0) return "Add at least one question before activating the topic.";
            using (SqlConnection conn = Open())
            {
                return TopicActivationError(conn, null, topicId, contentUrl);
            }
        }

        private static string TopicActivationError(SqlConnection conn, SqlTransaction tx, int topicId, string contentUrl)
        {
            if (ValidateContent(contentUrl) != null) return "Add an https link or upload a PDF, video, or image.";
            if (topicId <= 0) return "Add at least one question before activating the topic.";
            object valid = Scalar(conn, tx, @"SELECT COUNT(*) FROM dbo.tbl_lms_question q
WHERE q.TopicId = @TopicId AND q.IsActive = 1
AND (
    (q.QuestionType = N'TrueFalse'
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id) = 2
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id AND o.IsCorrect = 1) = 1)
    OR (q.QuestionType = N'Multi'
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id) BETWEEN 2 AND 5
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id AND o.IsCorrect = 1) >= 1)
    OR (ISNULL(q.QuestionType, N'Single') = N'Single'
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id) BETWEEN 2 AND 5
        AND (SELECT COUNT(*) FROM dbo.tbl_lms_option o WHERE o.QuestionId = q.Id AND o.IsCorrect = 1) = 1)
)",
                IntParam("@TopicId", topicId));
            object total = Scalar(conn, tx, "SELECT COUNT(*) FROM dbo.tbl_lms_question WHERE TopicId = @TopicId AND IsActive = 1", IntParam("@TopicId", topicId));
            if (Convert.ToInt32(total) == 0 || Convert.ToInt32(valid) != Convert.ToInt32(total))
            {
                return "Each question needs answers that match its type: one correct option, several correct options, or true or false.";
            }
            return null;
        }

        private static bool DeactivateIfInvalid(SqlConnection conn, SqlTransaction tx, int topicId)
        {
            DataTable table = Query(conn, tx, "SELECT ContentUrl FROM dbo.tbl_lms_topic WITH (UPDLOCK, HOLDLOCK) WHERE Id = @Id", IntParam("@Id", topicId));
            if (table.Rows.Count == 0) return false;
            if (TopicActivationError(conn, tx, topicId, Convert.ToString(table.Rows[0]["ContentUrl"])) == null) return true;
            return Exec(conn, tx, "UPDATE dbo.tbl_lms_topic SET IsActive = 0 WHERE Id = @Id", IntParam("@Id", topicId)) == 1;
        }

        public static bool IsAcceptedContent(string contentUrl)
        {
            return ValidateContent(contentUrl) == null;
        }

        public static string ContentTypeForExtension(string extension)
        {
            string ext = (extension ?? "").ToLowerInvariant();
            if (ext == ".mp4" || ext == ".webm" || ext == ".ogg" || ext == ".m4v") return "Video";
            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".webp") return "Image";
            if (ext == ".pdf") return "PDF";
            return null;
        }

        private static string NormalizeQuestionType(string questionType)
        {
            if (string.Equals(questionType, "Multi", StringComparison.OrdinalIgnoreCase)) return "Multi";
            if (string.Equals(questionType, "TrueFalse", StringComparison.OrdinalIgnoreCase)) return "TrueFalse";
            return "Single";
        }

        private static bool IsStoredContentPath(string contentUrl)
        {
            string path = (contentUrl ?? "").Trim().Replace('\\', '/');
            const string root = "/erp_images/Lms/";
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return false;
            string name = path.Substring(root.Length);
            if (name.Length == 0 || name.IndexOf('/') >= 0 || name.IndexOf("..", StringComparison.Ordinal) >= 0) return false;
            return ContentTypeForExtension(System.IO.Path.GetExtension(name)) != null;
        }

        private static string ValidateContent(string contentUrl)
        {
            if (string.IsNullOrWhiteSpace(contentUrl)) return "Add an https link or upload a PDF, video, or image.";
            string value = contentUrl.Trim();
            if (value.Length > 1000) return "The content link is too long.";
            if (IsStoredContentPath(value)) return null;
            Uri uri;
            if (!Uri.TryCreate(value, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
            {
                return "The content link must be an absolute https URL, or upload a file.";
            }
            return null;
        }

        private static SqlConnection Open()
        {
            SqlConnection conn = new SqlConnection(DB_Utility_OH4Y.cnnString);
            conn.Open();
            return conn;
        }

        private static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            {
                return Query(conn, null, sql, parameters);
            }
        }

        private static DataTable Query(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (tx != null) cmd.Transaction = tx;
                AddParameters(cmd, parameters);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        private static int Exec(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            {
                return Exec(conn, null, sql, parameters);
            }
        }

        private static int Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (tx != null) cmd.Transaction = tx;
                AddParameters(cmd, parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        private static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            {
                return Scalar(conn, null, sql, parameters);
            }
        }

        private static object Scalar(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (tx != null) cmd.Transaction = tx;
                AddParameters(cmd, parameters);
                return cmd.ExecuteScalar();
            }
        }

        private static void AddParameters(SqlCommand cmd, SqlParameter[] parameters)
        {
            if (parameters == null) return;
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i] != null) cmd.Parameters.Add(parameters[i]);
            }
        }

        private static SqlParameter TextParam(string name, string value, int size)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.NVarChar, size);
            parameter.Value = value ?? "";
            return parameter;
        }

        private static SqlParameter TextOrNull(string name, string value, int size)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.NVarChar, size);
            parameter.Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
            return parameter;
        }

        private static SqlParameter IntParam(string name, int value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Int);
            parameter.Value = value;
            return parameter;
        }

        private static SqlParameter IntOrNull(string name, int value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Int);
            parameter.Value = value <= 0 ? (object)DBNull.Value : value;
            return parameter;
        }

        private static SqlParameter BoolParam(string name, bool value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Bit);
            parameter.Value = value;
            return parameter;
        }
    }
}
