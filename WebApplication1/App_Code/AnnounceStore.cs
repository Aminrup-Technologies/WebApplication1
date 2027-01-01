using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;

namespace WebApplication1.bussiness.production
{
    public static class AnnounceStore
    {
        public const string TypeAnnouncement = "Announcement";
        public const string TypeSurvey = "Survey";
        public const string StatusDraft = "Draft";
        public const string StatusScheduled = "Scheduled";
        public const string StatusLive = "Live";
        public const string StatusClosed = "Closed";
        public const string StatusCancelled = "Cancelled";
        public const string ModeReadOnly = "ReadOnly";
        public const string ModeAcknowledgeOnly = "AcknowledgeOnly";
        public const string ModeOnDutyThenAck = "OnDutyThenAck";
        public const string ModeSurveySubmit = "SurveySubmit";
        public const string ActionSeen = "Seen";
        public const string ActionOnDuty = "OnDuty";
        public const string ActionRemind = "RemindLater";
        public const string ActionAck = "Acknowledged";

        public static bool CanAdminister()
        {
            return AuthorizationService.CanAccess(AuthorizationFeatureCodes.AnnouncementAdmin);
        }

        public static bool TablesReady()
        {
            object id = Scalar("SELECT OBJECT_ID(N'dbo.tbl_announce_campaign', N'U')");
            return id != null && id != DBNull.Value;
        }

        public static void PromoteDue()
        {
            if (!TablesReady()) return;
            Exec(@"UPDATE dbo.tbl_announce_campaign
SET Status = N'Live', ModifiedOn = GETDATE()
WHERE Status = N'Scheduled'
  AND StartOn IS NOT NULL AND StartOn <= GETDATE()
  AND (CloseOn IS NULL OR CloseOn > GETDATE())");
            Exec(@"UPDATE dbo.tbl_announce_campaign
SET Status = N'Closed', ModifiedOn = GETDATE()
WHERE Status IN (N'Live', N'Scheduled')
  AND CloseOn IS NOT NULL AND CloseOn <= GETDATE()");
        }

        public static DataTable Campaigns()
        {
            PromoteDue();
            return Query(@"SELECT Id, CampaignType, Title, Status, Priority, ResponseMode, AllowRemind, IsBlocking,
StartOn, CloseOn, CreatedBy, CreatedOn
FROM dbo.tbl_announce_campaign
ORDER BY Id DESC");
        }

        public static DataRow Campaign(int id)
        {
            DataTable table = Query("SELECT * FROM dbo.tbl_announce_campaign WHERE Id = @Id", IntParam("@Id", id));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        public static DataTable Rules(int campaignId)
        {
            return Query("SELECT * FROM dbo.tbl_announce_target_rule WHERE CampaignId = @Id ORDER BY Id", IntParam("@Id", campaignId));
        }

        public static DataTable Questions(int campaignId)
        {
            return Query("SELECT * FROM dbo.tbl_announce_question WHERE CampaignId = @Id ORDER BY SortOrder, Id", IntParam("@Id", campaignId));
        }

        public static DataTable Options(int questionId)
        {
            return Query("SELECT * FROM dbo.tbl_announce_option WHERE QuestionId = @Id ORDER BY SortOrder, Id", IntParam("@Id", questionId));
        }

        public static int SaveCampaign(
            int id,
            string campaignType,
            string title,
            string bodyHtml,
            string status,
            string priority,
            string responseMode,
            bool allowRemind,
            bool isBlocking,
            DateTime? startOn,
            DateTime? closeOn,
            string workman)
        {
            string html = SanitizeHtml(bodyHtml);
            if (id <= 0)
            {
                object newId = Scalar(@"INSERT INTO dbo.tbl_announce_campaign
(CampaignType, Title, BodyHtml, Status, Priority, ResponseMode, AllowRemind, IsBlocking, StartOn, CloseOn, CreatedBy)
VALUES (@Type, @Title, @Body, @Status, @Priority, @Mode, @Remind, @Block, @StartOn, @CloseOn, @By);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    StrParam("@Type", campaignType),
                    StrParam("@Title", title),
                    StrParam("@Body", html),
                    StrParam("@Status", status),
                    StrParam("@Priority", priority),
                    StrParam("@Mode", responseMode),
                    BitParam("@Remind", allowRemind),
                    BitParam("@Block", isBlocking),
                    DateParam("@StartOn", startOn),
                    DateParam("@CloseOn", closeOn),
                    StrParam("@By", workman));
                int created = Convert.ToInt32(newId);
                Audit(created, "Create", workman, title);
                return created;
            }

            Exec(@"UPDATE dbo.tbl_announce_campaign
SET CampaignType=@Type, Title=@Title, BodyHtml=@Body, Status=@Status, Priority=@Priority,
    ResponseMode=@Mode, AllowRemind=@Remind, IsBlocking=@Block, StartOn=@StartOn, CloseOn=@CloseOn,
    ModifiedBy=@By, ModifiedOn=GETDATE()
WHERE Id=@Id",
                IntParam("@Id", id),
                StrParam("@Type", campaignType),
                StrParam("@Title", title),
                StrParam("@Body", html),
                StrParam("@Status", status),
                StrParam("@Priority", priority),
                StrParam("@Mode", responseMode),
                BitParam("@Remind", allowRemind),
                BitParam("@Block", isBlocking),
                DateParam("@StartOn", startOn),
                DateParam("@CloseOn", closeOn),
                StrParam("@By", workman));
            Audit(id, "Update", workman, title);
            return id;
        }

        public static void ReplaceRule(int campaignId, DataRow rule)
        {
            Exec("DELETE FROM dbo.tbl_announce_target_rule WHERE CampaignId=@Id", IntParam("@Id", campaignId));
            Exec(@"INSERT INTO dbo.tbl_announce_target_rule
(CampaignId, RequireActive, RequireOnline, WorkState, WorkRegion, WorkCompany, WorkSite, WorksiteCode,
 UserRoleType, SkillCategory, SkillDesignation, IncludeWorkmanCsv, ExcludeWorkmanCsv)
VALUES (@CampaignId, @RequireActive, @RequireOnline, @WorkState, @WorkRegion, @WorkCompany, @WorkSite, @WorksiteCode,
 @UserRoleType, @SkillCategory, @SkillDesignation, @IncludeWorkmanCsv, @ExcludeWorkmanCsv)",
                IntParam("@CampaignId", campaignId),
                BitParam("@RequireActive", ToBool(rule["RequireActive"])),
                BitParam("@RequireOnline", ToBool(rule["RequireOnline"])),
                StrParam("@WorkState", NullIfEmpty(rule["WorkState"])),
                StrParam("@WorkRegion", NullIfEmpty(rule["WorkRegion"])),
                StrParam("@WorkCompany", NullIfEmpty(rule["WorkCompany"])),
                StrParam("@WorkSite", NullIfEmpty(rule["WorkSite"])),
                StrParam("@WorksiteCode", NullIfEmpty(rule["WorksiteCode"])),
                StrParam("@UserRoleType", NullIfEmpty(rule["UserRoleType"])),
                StrParam("@SkillCategory", NullIfEmpty(rule["SkillCategory"])),
                StrParam("@SkillDesignation", NullIfEmpty(rule["SkillDesignation"])),
                StrParam("@IncludeWorkmanCsv", NullIfEmpty(rule["IncludeWorkmanCsv"])),
                StrParam("@ExcludeWorkmanCsv", NullIfEmpty(rule["ExcludeWorkmanCsv"])));
        }

        public static void ReplaceQuestions(int campaignId, List<AnnounceQuestionDraft> questions)
        {
            DataTable existing = Questions(campaignId);
            for (int i = 0; i < existing.Rows.Count; i++)
            {
                int qid = Convert.ToInt32(existing.Rows[i]["Id"]);
                Exec("DELETE FROM dbo.tbl_announce_option WHERE QuestionId=@Id", IntParam("@Id", qid));
            }
            Exec("DELETE FROM dbo.tbl_announce_question WHERE CampaignId=@Id", IntParam("@Id", campaignId));
            if (questions == null) return;
            for (int i = 0; i < questions.Count; i++)
            {
                AnnounceQuestionDraft q = questions[i];
                if (q == null || string.IsNullOrWhiteSpace(q.Text)) continue;
                object qidObj = Scalar(@"INSERT INTO dbo.tbl_announce_question
(CampaignId, QuestionText, QuestionType, SortOrder, IsRequired)
VALUES (@CampaignId, @Text, @Type, @Sort, @Req);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    IntParam("@CampaignId", campaignId),
                    StrParam("@Text", q.Text.Trim()),
                    StrParam("@Type", NormalizeQuestionType(q.Type)),
                    IntParam("@Sort", i + 1),
                    BitParam("@Req", q.Required));
                int qid = Convert.ToInt32(qidObj);
                if (q.Options == null) continue;
                for (int o = 0; o < q.Options.Count; o++)
                {
                    if (string.IsNullOrWhiteSpace(q.Options[o])) continue;
                    Exec(@"INSERT INTO dbo.tbl_announce_option (QuestionId, OptionText, SortOrder)
VALUES (@QuestionId, @Text, @Sort)",
                        IntParam("@QuestionId", qid),
                        StrParam("@Text", q.Options[o].Trim()),
                        IntParam("@Sort", o + 1));
                }
            }
        }

        public static DataTable PreviewAudience(int campaignId)
        {
            DataTable people = Query(@"SELECT WorkmanSL, FullName, WorkStatus, LoginStatus, LastLogin,
WorkState, WorkRegion, WorkCompany, WorkSite, Worksite_Code, User_RoleType, SkillCategory, SkillDesignation
FROM dbo.tbl_Employee_Mustertable");
            DataTable rules = Rules(campaignId);
            DataTable result = people.Clone();
            for (int i = 0; i < people.Rows.Count; i++)
            {
                if (MatchesAny(people.Rows[i], rules))
                    result.ImportRow(people.Rows[i]);
            }
            return result;
        }

        public static DataRow NextPrompt(string workman)
        {
            PromoteDue();
            if (!TablesReady() || string.IsNullOrWhiteSpace(workman)) return null;
            DataRow person = Person(workman);
            if (person == null) return null;
            DataTable live = Query(@"SELECT * FROM dbo.tbl_announce_campaign
WHERE Status = N'Live'
ORDER BY CASE Priority
    WHEN N'ImmediateDowntime' THEN 1
    WHEN N'PlannedDowntime' THEN 2
    WHEN N'Survey' THEN 3
    ELSE 4 END, Id");
            for (int i = 0; i < live.Rows.Count; i++)
            {
                DataRow campaign = live.Rows[i];
                int id = Convert.ToInt32(campaign["Id"]);
                if (!MatchesAny(person, Rules(id))) continue;
                DataRow receipt = Receipt(id, workman);
                if (receipt != null)
                {
                    if (receipt["AcknowledgedOn"] != DBNull.Value) continue;
                    string mode = Convert.ToString(campaign["ResponseMode"]);
                    if (string.Equals(mode, ModeReadOnly, StringComparison.OrdinalIgnoreCase)
                        && receipt["FirstSeenOn"] != DBNull.Value
                        && (receipt["RemindUntil"] == DBNull.Value || Convert.ToDateTime(receipt["RemindUntil"]) <= DateTime.Now)
                        && !ToBool(campaign["IsBlocking"]))
                    {
                        continue;
                    }
                    if (receipt["RemindUntil"] != DBNull.Value && Convert.ToDateTime(receipt["RemindUntil"]) > DateTime.Now)
                        continue;
                }
                return campaign;
            }
            return null;
        }

        public static DataTable Inbox(string workman)
        {
            PromoteDue();
            DataTable result = new DataTable();
            result.Columns.Add("Id", typeof(int));
            result.Columns.Add("Title", typeof(string));
            result.Columns.Add("CampaignType", typeof(string));
            result.Columns.Add("Status", typeof(string));
            result.Columns.Add("LastAction", typeof(string));
            result.Columns.Add("Priority", typeof(string));
            DataRow person = Person(workman);
            if (person == null) return result;
            DataTable campaigns = Query("SELECT * FROM dbo.tbl_announce_campaign WHERE Status IN (N'Live', N'Closed') ORDER BY Id DESC");
            for (int i = 0; i < campaigns.Rows.Count; i++)
            {
                DataRow campaign = campaigns.Rows[i];
                int id = Convert.ToInt32(campaign["Id"]);
                if (!MatchesAny(person, Rules(id))) continue;
                DataRow receipt = Receipt(id, workman);
                DataRow row = result.NewRow();
                row["Id"] = id;
                row["Title"] = campaign["Title"];
                row["CampaignType"] = campaign["CampaignType"];
                row["Status"] = campaign["Status"];
                row["Priority"] = campaign["Priority"];
                row["LastAction"] = receipt == null || receipt["LastAction"] == DBNull.Value ? "Not seen" : Convert.ToString(receipt["LastAction"]);
                result.Rows.Add(row);
            }
            return result;
        }

        public static void MarkSeen(int campaignId, string workman)
        {
            EnsureReceipt(campaignId, workman);
            Exec(@"UPDATE dbo.tbl_announce_receipt
SET FirstSeenOn = ISNULL(FirstSeenOn, GETDATE()),
    LastAction = CASE WHEN AcknowledgedOn IS NULL AND (LastAction IS NULL OR LastAction = N'Seen') THEN N'Seen' ELSE LastAction END
WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                IntParam("@CampaignId", campaignId),
                StrParam("@Workman", workman));
            LogAction(campaignId, workman, ActionSeen);
        }

        public static string ApplyAction(int campaignId, string workman, string action, int remindMinutes, Dictionary<int, string> answers)
        {
            DataRow campaign = Campaign(campaignId);
            if (campaign == null) return "Campaign was not found.";
            if (!string.Equals(Convert.ToString(campaign["Status"]), StatusLive, StringComparison.OrdinalIgnoreCase))
                return "This campaign is not live.";
            DataRow person = Person(workman);
            if (person == null || !MatchesAny(person, Rules(campaignId)))
                return "This campaign is not addressed to you.";

            string mode = Convert.ToString(campaign["ResponseMode"]);
            bool allowRemind = ToBool(campaign["AllowRemind"]);
            EnsureReceipt(campaignId, workman);
            DataRow receipt = Receipt(campaignId, workman);

            if (string.Equals(action, ActionRemind, StringComparison.OrdinalIgnoreCase))
            {
                if (!allowRemind) return "Remind me later is not allowed for this campaign.";
                if (remindMinutes <= 0) remindMinutes = 15;
                DateTime until = DateTime.Now.AddMinutes(remindMinutes);
                if (campaign["CloseOn"] != DBNull.Value)
                {
                    DateTime closeOn = Convert.ToDateTime(campaign["CloseOn"]);
                    if (until > closeOn) until = closeOn;
                }
                Exec(@"UPDATE dbo.tbl_announce_receipt
SET LastAction=@Action, RemindUntil=@Until, FirstSeenOn=ISNULL(FirstSeenOn, GETDATE())
WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                    StrParam("@Action", ActionRemind),
                    DateParam("@Until", until),
                    IntParam("@CampaignId", campaignId),
                    StrParam("@Workman", workman));
                LogAction(campaignId, workman, ActionRemind);
                return null;
            }

            if (string.Equals(action, ActionOnDuty, StringComparison.OrdinalIgnoreCase))
            {
                Exec(@"UPDATE dbo.tbl_announce_receipt
SET LastAction=@Action, OnDutyOn=ISNULL(OnDutyOn, GETDATE()), RemindUntil=NULL, FirstSeenOn=ISNULL(FirstSeenOn, GETDATE())
WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                    StrParam("@Action", ActionOnDuty),
                    IntParam("@CampaignId", campaignId),
                    StrParam("@Workman", workman));
                LogAction(campaignId, workman, ActionOnDuty);
                return null;
            }

            if (string.Equals(action, ActionAck, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(mode, ModeOnDutyThenAck, StringComparison.OrdinalIgnoreCase)
                    && (receipt == null || receipt["OnDutyOn"] == DBNull.Value))
                {
                    return "Choose On duty / Immediate before Acknowledged.";
                }
                if (string.Equals(mode, ModeSurveySubmit, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Convert.ToString(campaign["CampaignType"]), TypeSurvey, StringComparison.OrdinalIgnoreCase))
                {
                    string surveyError = SaveAnswers(campaignId, workman, answers);
                    if (!string.IsNullOrEmpty(surveyError)) return surveyError;
                }
                Exec(@"UPDATE dbo.tbl_announce_receipt
SET LastAction=@Action, AcknowledgedOn=GETDATE(), RemindUntil=NULL, FirstSeenOn=ISNULL(FirstSeenOn, GETDATE()),
    SurveySubmitted = CASE WHEN @Survey = 1 THEN 1 ELSE SurveySubmitted END
WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                    StrParam("@Action", ActionAck),
                    BitParam("@Survey", string.Equals(mode, ModeSurveySubmit, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(Convert.ToString(campaign["CampaignType"]), TypeSurvey, StringComparison.OrdinalIgnoreCase)),
                    IntParam("@CampaignId", campaignId),
                    StrParam("@Workman", workman));
                LogAction(campaignId, workman, ActionAck);
                return null;
            }

            return "Unknown action.";
        }

        public static DataTable Results(int campaignId)
        {
            DataTable audience = PreviewAudience(campaignId);
            audience.Columns.Add("LastAction", typeof(string));
            audience.Columns.Add("OnDutyOn", typeof(string));
            audience.Columns.Add("AcknowledgedOn", typeof(string));
            audience.Columns.Add("RemindUntil", typeof(string));
            for (int i = 0; i < audience.Rows.Count; i++)
            {
                string workman = Convert.ToString(audience.Rows[i]["WorkmanSL"]);
                DataRow receipt = Receipt(campaignId, workman);
                if (receipt == null)
                {
                    audience.Rows[i]["LastAction"] = "Not seen";
                    continue;
                }
                audience.Rows[i]["LastAction"] = receipt["LastAction"] == DBNull.Value ? "Not seen" : Convert.ToString(receipt["LastAction"]);
                audience.Rows[i]["OnDutyOn"] = receipt["OnDutyOn"] == DBNull.Value ? "" : Convert.ToDateTime(receipt["OnDutyOn"]).ToString("yyyy-MM-dd HH:mm");
                audience.Rows[i]["AcknowledgedOn"] = receipt["AcknowledgedOn"] == DBNull.Value ? "" : Convert.ToDateTime(receipt["AcknowledgedOn"]).ToString("yyyy-MM-dd HH:mm");
                audience.Rows[i]["RemindUntil"] = receipt["RemindUntil"] == DBNull.Value ? "" : Convert.ToDateTime(receipt["RemindUntil"]).ToString("yyyy-MM-dd HH:mm");
            }
            return audience;
        }

        public static DataTable Answers(int campaignId)
        {
            return Query(@"SELECT a.WorkmanSL, q.QuestionText, a.AnswerText, a.SubmittedOn
FROM dbo.tbl_announce_answer a
INNER JOIN dbo.tbl_announce_question q ON q.Id = a.QuestionId
WHERE a.CampaignId=@Id
ORDER BY a.WorkmanSL, q.SortOrder, a.Id", IntParam("@Id", campaignId));
        }

        public static void SetStatus(int campaignId, string status, string workman)
        {
            Exec(@"UPDATE dbo.tbl_announce_campaign SET Status=@Status, ModifiedBy=@By, ModifiedOn=GETDATE() WHERE Id=@Id",
                StrParam("@Status", status),
                StrParam("@By", workman),
                IntParam("@Id", campaignId));
            Audit(campaignId, status, workman, status);
        }

        public static string SanitizeHtml(string html)
        {
            if (string.IsNullOrEmpty(html)) return "";
            string s = html;
            s = Regex.Replace(s, @"<\s*(script|style|iframe|object|embed|form|link|meta)[^>]*>.*?<\s*/\s*\1\s*>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            s = Regex.Replace(s, @"<\s*(script|style|iframe|object|embed|form|link|meta)[^>]*/?\s*>", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\son\w+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"javascript\s*:", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<img\b([^>]*)>", new MatchEvaluator(SanitizeImage), RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<span\b([^>]*)>", new MatchEvaluator(SanitizeSpan), RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<font\b([^>]*)>", new MatchEvaluator(SanitizeFont), RegexOptions.IgnoreCase);
            return s;
        }

        public static string NormalizeQuestionType(string type)
        {
            string value = (type ?? "").Trim();
            if (string.Equals(value, "MCQ", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "Single", StringComparison.OrdinalIgnoreCase))
                return "Single";
            if (string.Equals(value, "Multi", StringComparison.OrdinalIgnoreCase)) return "Multi";
            if (string.Equals(value, "YesNo", StringComparison.OrdinalIgnoreCase)) return "YesNo";
            if (string.Equals(value, "Multiline", StringComparison.OrdinalIgnoreCase)) return "Multiline";
            if (string.Equals(value, "TextLine", StringComparison.OrdinalIgnoreCase)) return "TextLine";
            return "Text";
        }

        public static bool IsFreeTextQuestion(string type)
        {
            string value = NormalizeQuestionType(type);
            return value == "Text" || value == "TextLine" || value == "Multiline";
        }

        public static bool IsMultilineQuestion(string type)
        {
            string value = NormalizeQuestionType(type);
            return value == "Text" || value == "Multiline";
        }

        public static DataTable DistinctMuster(string column)
        {
            string safe = SafeMusterColumn(column);
            if (safe == null) return new DataTable();
            return Query("SELECT DISTINCT " + safe + " AS Value FROM dbo.tbl_Employee_Mustertable WHERE " + safe + " IS NOT NULL AND LTRIM(RTRIM(" + safe + ")) <> '' ORDER BY " + safe);
        }

        private static string SanitizeImage(Match match)
        {
            string attrs = match.Groups[1].Value;
            Match src = Regex.Match(attrs, @"src\s*=\s*(""([^""]*)""|'([^']*)')", RegexOptions.IgnoreCase);
            string url = "";
            if (src.Success) url = src.Groups[2].Success ? src.Groups[2].Value : src.Groups[3].Value;
            if (string.IsNullOrEmpty(url)) return "";
            string lower = url.Replace("\\", "/").ToLowerInvariant();
            if (lower.IndexOf("/erp_images/announcements/", StringComparison.Ordinal) < 0
                && lower.IndexOf("erp_images/announcements/", StringComparison.Ordinal) < 0)
            {
                return "";
            }
            return "<img src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" alt=\"\" style=\"max-width:100%;height:auto;\" />";
        }

        private static string SanitizeSpan(Match match)
        {
            string size = AllowedFontSize(match.Groups[1].Value);
            if (string.IsNullOrEmpty(size)) return "<span>";
            return "<span style=\"font-size:" + size + ";\">";
        }

        private static string SanitizeFont(Match match)
        {
            string attrs = match.Groups[1].Value;
            string size = AllowedFontSize(attrs);
            if (string.IsNullOrEmpty(size))
            {
                Match named = Regex.Match(attrs, @"size\s*=\s*(""([1-7])""|'([1-7])'|([1-7]))", RegexOptions.IgnoreCase);
                if (named.Success)
                {
                    string n = named.Groups[2].Success ? named.Groups[2].Value : (named.Groups[3].Success ? named.Groups[3].Value : named.Groups[4].Value);
                    return "<font size=\"" + n + "\">";
                }
                return "<font>";
            }
            return "<font style=\"font-size:" + size + ";\">";
        }

        private static string AllowedFontSize(string attrs)
        {
            if (string.IsNullOrEmpty(attrs)) return "";
            Match size = Regex.Match(attrs, @"font-size\s*:\s*(12|14|16|18|22|28)px", RegexOptions.IgnoreCase);
            if (!size.Success) return "";
            return size.Groups[1].Value + "px";
        }

        private static string SaveAnswers(int campaignId, string workman, Dictionary<int, string> answers)
        {
            DataTable questions = Questions(campaignId);
            for (int i = 0; i < questions.Rows.Count; i++)
            {
                int qid = Convert.ToInt32(questions.Rows[i]["Id"]);
                bool required = ToBool(questions.Rows[i]["IsRequired"]);
                string value = "";
                if (answers != null && answers.ContainsKey(qid)) value = answers[qid] ?? "";
                if (required && string.IsNullOrWhiteSpace(value))
                    return "Answer every required survey question before Acknowledged.";
            }
            Exec("DELETE FROM dbo.tbl_announce_answer WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                IntParam("@CampaignId", campaignId),
                StrParam("@Workman", workman));
            if (answers == null) return null;
            foreach (KeyValuePair<int, string> pair in answers)
            {
                Exec(@"INSERT INTO dbo.tbl_announce_answer (CampaignId, QuestionId, WorkmanSL, AnswerText)
VALUES (@CampaignId, @QuestionId, @Workman, @Answer)",
                    IntParam("@CampaignId", campaignId),
                    IntParam("@QuestionId", pair.Key),
                    StrParam("@Workman", workman),
                    StrParam("@Answer", pair.Value));
            }
            return null;
        }

        private static bool MatchesAny(DataRow person, DataTable rules)
        {
            if (rules == null || rules.Rows.Count == 0) return false;
            for (int i = 0; i < rules.Rows.Count; i++)
            {
                if (MatchesRule(person, rules.Rows[i])) return true;
            }
            return false;
        }

        private static bool MatchesRule(DataRow person, DataRow rule)
        {
            string workman = Convert.ToString(person["WorkmanSL"]);
            if (CsvContains(Convert.ToString(rule["ExcludeWorkmanCsv"]), workman)) return false;
            if (ToBool(rule["RequireActive"])
                && !string.Equals(Convert.ToString(person["WorkStatus"]), "Active", StringComparison.OrdinalIgnoreCase))
                return false;
            if (ToBool(rule["RequireOnline"]) && !IsOnline(person)) return false;
            if (!FieldMatch(person, "WorkState", rule["WorkState"])) return false;
            if (!FieldMatch(person, "WorkRegion", rule["WorkRegion"])) return false;
            if (!FieldMatch(person, "WorkCompany", rule["WorkCompany"])) return false;
            if (!FieldMatch(person, "WorkSite", rule["WorkSite"])) return false;
            if (!FieldMatch(person, "Worksite_Code", rule["WorksiteCode"])) return false;
            if (!FieldMatch(person, "User_RoleType", rule["UserRoleType"])) return false;
            if (!FieldMatch(person, "SkillCategory", rule["SkillCategory"])) return false;
            if (!FieldMatch(person, "SkillDesignation", rule["SkillDesignation"])) return false;
            string include = Convert.ToString(rule["IncludeWorkmanCsv"]);
            if (!string.IsNullOrWhiteSpace(include) && !CsvContains(include, workman)) return false;
            bool hasFilter = ToBool(rule["RequireOnline"])
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["WorkState"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["WorkRegion"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["WorkCompany"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["WorkSite"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["WorksiteCode"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["UserRoleType"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["SkillCategory"]))
                || !string.IsNullOrWhiteSpace(Convert.ToString(rule["SkillDesignation"]))
                || !string.IsNullOrWhiteSpace(include);
            if (!hasFilter && !ToBool(rule["RequireActive"])) return false;
            return true;
        }

        public static bool IsCurrentlyOnline(DataRow person)
        {
            return IsOnline(person);
        }

        private static bool IsOnline(DataRow person)
        {
            if (person["LoginStatus"] == DBNull.Value || Convert.ToInt32(person["LoginStatus"]) != 1) return false;
            if (person["LastLogin"] == DBNull.Value) return false;
            int minutes = 20;
            string cfg = ConfigurationManager.AppSettings["AutoLogoutTimeoutMinutes"];
            int parsed;
            if (int.TryParse(cfg, out parsed) && parsed > 0) minutes = parsed;
            return Convert.ToDateTime(person["LastLogin"]) >= DateTime.Now.AddMinutes(-minutes);
        }

        private static bool FieldMatch(DataRow person, string column, object expected)
        {
            string want = Convert.ToString(expected);
            if (string.IsNullOrWhiteSpace(want)) return true;
            return string.Equals(Convert.ToString(person[column]).Trim(), want.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool CsvContains(string csv, string workman)
        {
            if (string.IsNullOrWhiteSpace(csv) || string.IsNullOrWhiteSpace(workman)) return false;
            string needle = workman.Trim().ToUpperInvariant();
            string[] parts = csv.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Trim().ToUpperInvariant() == needle) return true;
            }
            return false;
        }

        private static DataRow Person(string workman)
        {
            DataTable table = Query(@"SELECT WorkmanSL, FullName, WorkStatus, LoginStatus, LastLogin,
WorkState, WorkRegion, WorkCompany, WorkSite, Worksite_Code, User_RoleType, SkillCategory, SkillDesignation
FROM dbo.tbl_Employee_Mustertable WHERE WorkmanSL=@Workman", StrParam("@Workman", workman));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        private static DataRow Receipt(int campaignId, string workman)
        {
            DataTable table = Query("SELECT * FROM dbo.tbl_announce_receipt WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                IntParam("@CampaignId", campaignId), StrParam("@Workman", workman));
            if (table.Rows.Count == 0) return null;
            return table.Rows[0];
        }

        private static void EnsureReceipt(int campaignId, string workman)
        {
            object id = Scalar("SELECT Id FROM dbo.tbl_announce_receipt WHERE CampaignId=@CampaignId AND WorkmanSL=@Workman",
                IntParam("@CampaignId", campaignId), StrParam("@Workman", workman));
            if (id != null && id != DBNull.Value) return;
            Exec(@"INSERT INTO dbo.tbl_announce_receipt (CampaignId, WorkmanSL, LastAction, FirstSeenOn)
VALUES (@CampaignId, @Workman, N'Seen', GETDATE())",
                IntParam("@CampaignId", campaignId), StrParam("@Workman", workman));
        }

        private static void LogAction(int campaignId, string workman, string action)
        {
            string original = null;
            HttpSessionState session = HttpContext.Current != null ? HttpContext.Current.Session : null;
            if (session != null && ImpersonationAudit.IsImpersonating(session) && session[SessionKeys.OriginalWorkmanSL] != null)
                original = session[SessionKeys.OriginalWorkmanSL].ToString();
            Exec(@"INSERT INTO dbo.tbl_announce_receipt_log (CampaignId, WorkmanSL, ActionName, OriginalAdmin)
VALUES (@CampaignId, @Workman, @Action, @Admin)",
                IntParam("@CampaignId", campaignId),
                StrParam("@Workman", workman),
                StrParam("@Action", action),
                StrParam("@Admin", original));
        }

        private static void Audit(int campaignId, string action, string workman, string detail)
        {
            Exec(@"INSERT INTO dbo.tbl_announce_audit (CampaignId, ActionName, ActionBy, Detail)
VALUES (@CampaignId, @Action, @By, @Detail)",
                IntParam("@CampaignId", campaignId),
                StrParam("@Action", action),
                StrParam("@By", workman),
                StrParam("@Detail", detail));
        }

        private static string SafeMusterColumn(string column)
        {
            if (string.Equals(column, "WorkState", StringComparison.OrdinalIgnoreCase)) return "WorkState";
            if (string.Equals(column, "WorkRegion", StringComparison.OrdinalIgnoreCase)) return "WorkRegion";
            if (string.Equals(column, "WorkCompany", StringComparison.OrdinalIgnoreCase)) return "WorkCompany";
            if (string.Equals(column, "WorkSite", StringComparison.OrdinalIgnoreCase)) return "WorkSite";
            if (string.Equals(column, "Worksite_Code", StringComparison.OrdinalIgnoreCase)) return "Worksite_Code";
            if (string.Equals(column, "User_RoleType", StringComparison.OrdinalIgnoreCase)) return "User_RoleType";
            if (string.Equals(column, "SkillCategory", StringComparison.OrdinalIgnoreCase)) return "SkillCategory";
            if (string.Equals(column, "SkillDesignation", StringComparison.OrdinalIgnoreCase)) return "SkillDesignation";
            return null;
        }

        private static bool ToBool(object value)
        {
            if (value == null || value == DBNull.Value) return false;
            if (value is bool) return (bool)value;
            string text = Convert.ToString(value);
            return text == "1" || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "yes", StringComparison.OrdinalIgnoreCase);
        }

        private static object NullIfEmpty(object value)
        {
            string text = Convert.ToString(value);
            if (string.IsNullOrWhiteSpace(text)) return DBNull.Value;
            return text.Trim();
        }

        private static SqlParameter IntParam(string name, int value)
        {
            return new SqlParameter(name, value);
        }

        private static SqlParameter BitParam(string name, bool value)
        {
            return new SqlParameter(name, value);
        }

        private static SqlParameter StrParam(string name, object value)
        {
            if (value == null || value == DBNull.Value) return new SqlParameter(name, DBNull.Value);
            return new SqlParameter(name, Convert.ToString(value));
        }

        private static SqlParameter DateParam(string name, DateTime? value)
        {
            if (!value.HasValue) return new SqlParameter(name, DBNull.Value);
            return new SqlParameter(name, value.Value);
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
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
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
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        private static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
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
    }

    public sealed class AnnounceQuestionDraft
    {
        public string Text { get; set; }
        public string Type { get; set; }
        public bool Required { get; set; }
        public List<string> Options { get; set; }
    }
}
