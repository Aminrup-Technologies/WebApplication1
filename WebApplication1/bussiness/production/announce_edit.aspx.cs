using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class announce_edit : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AnnounceStore.CanAdminister())
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (!AnnounceStore.TablesReady())
            {
                lblMsg.Text = "Announcement tables are not installed. Apply scripts/create_announce_module.sql.";
                return;
            }
            if (Page.Form != null) Page.Form.Enctype = "multipart/form-data";
            if (!IsPostBack)
            {
                BindLookups();
                int id;
                if (int.TryParse(Request.QueryString["id"], out id) && id > 0) LoadCampaign(id);
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            announceSyncFallback();
            if (!fuImage.HasFile)
            {
                lblMsg.Text = "Choose an image file.";
                return;
            }
            string ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif" && ext != ".webp")
            {
                lblMsg.Text = "Use a jpg, png, gif, or webp image.";
                return;
            }
            string folder = Server.MapPath("~/erp_images/Announcements");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string name = Guid.NewGuid().ToString("N") + ext;
            fuImage.SaveAs(Path.Combine(folder, name));
            string url = ResolveUrl("~/erp_images/Announcements/" + name);
            hidBody.Value = (hidBody.Value ?? "") + "<p><img src=\"" + url + "\" alt=\"\" /></p>";
            lblMsg.CssClass = "text-success";
            lblMsg.Text = "Image uploaded.";
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            announceSyncFallback();
            int id = SaveInternal(AnnounceStore.StatusDraft);
            if (id <= 0) return;
            DataTable audience = AnnounceStore.PreviewAudience(id);
            lblPreview.Text = "Matching employees: " + audience.Rows.Count.ToString();
        }

        protected void btnDraft_Click(object sender, EventArgs e)
        {
            SaveAndStay(AnnounceStore.StatusDraft);
        }

        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            SaveAndStay(AnnounceStore.StatusScheduled);
        }

        protected void btnLive_Click(object sender, EventArgs e)
        {
            SaveAndStay(AnnounceStore.StatusLive);
        }

        private void SaveAndStay(string status)
        {
            announceSyncFallback();
            int id = SaveInternal(status);
            if (id <= 0) return;
            Response.Redirect("announce_edit.aspx?id=" + id.ToString(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private int SaveInternal(string status)
        {
            string title = (txtTitle.Text ?? "").Trim();
            if (title.Length == 0)
            {
                lblMsg.Text = "Title is required.";
                return 0;
            }
            DateTime? startOn = ParseWhen(txtStart.Text);
            DateTime? closeOn = ParseWhen(txtClose.Text);
            if (string.Equals(status, AnnounceStore.StatusScheduled, StringComparison.OrdinalIgnoreCase) && !startOn.HasValue)
            {
                lblMsg.Text = "Start on is required to schedule.";
                return 0;
            }
            if (string.Equals(status, AnnounceStore.StatusLive, StringComparison.OrdinalIgnoreCase) && !startOn.HasValue)
                startOn = DateTime.Now;

            int id;
            int.TryParse(hidId.Value, out id);
            string workman = Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "";
            string mode = ddlMode.SelectedValue;
            string type = ddlType.SelectedValue;
            if (string.Equals(type, AnnounceStore.TypeSurvey, StringComparison.OrdinalIgnoreCase))
                mode = AnnounceStore.ModeSurveySubmit;

            id = AnnounceStore.SaveCampaign(id, type, title, hidBody.Value, status, ddlPriority.SelectedValue, mode,
                chkRemind.Checked, chkBlock.Checked, startOn, closeOn, workman);
            hidId.Value = id.ToString();

            DataTable ruleTable = new DataTable();
            ruleTable.Columns.Add("RequireActive");
            ruleTable.Columns.Add("RequireOnline");
            ruleTable.Columns.Add("WorkState");
            ruleTable.Columns.Add("WorkRegion");
            ruleTable.Columns.Add("WorkCompany");
            ruleTable.Columns.Add("WorkSite");
            ruleTable.Columns.Add("WorksiteCode");
            ruleTable.Columns.Add("UserRoleType");
            ruleTable.Columns.Add("SkillCategory");
            ruleTable.Columns.Add("SkillDesignation");
            ruleTable.Columns.Add("IncludeWorkmanCsv");
            ruleTable.Columns.Add("ExcludeWorkmanCsv");
            DataRow rule = ruleTable.NewRow();
            rule["RequireActive"] = chkActive.Checked;
            rule["RequireOnline"] = chkOnline.Checked;
            rule["WorkState"] = SelectedOrEmpty(ddlState);
            rule["WorkRegion"] = SelectedOrEmpty(ddlRegion);
            rule["WorkCompany"] = SelectedOrEmpty(ddlCompany);
            rule["WorkSite"] = "";
            rule["WorksiteCode"] = "";
            rule["UserRoleType"] = SelectedOrEmpty(ddlRole);
            rule["SkillCategory"] = SelectedOrEmpty(ddlSkill);
            rule["SkillDesignation"] = SelectedOrEmpty(ddlDesg);
            rule["IncludeWorkmanCsv"] = txtInclude.Text;
            rule["ExcludeWorkmanCsv"] = txtExclude.Text;
            AnnounceStore.ReplaceRule(id, rule);
            AnnounceStore.ReplaceQuestions(id, ParseQuestions(txtQuestions.Text));
            return id;
        }

        private void LoadCampaign(int id)
        {
            DataRow campaign = AnnounceStore.Campaign(id);
            if (campaign == null)
            {
                lblMsg.Text = "Campaign was not found.";
                return;
            }
            hidId.Value = id.ToString();
            txtTitle.Text = Convert.ToString(campaign["Title"]);
            hidBody.Value = Convert.ToString(campaign["BodyHtml"]);
            SelectValue(ddlType, Convert.ToString(campaign["CampaignType"]));
            SelectValue(ddlPriority, Convert.ToString(campaign["Priority"]));
            SelectValue(ddlMode, Convert.ToString(campaign["ResponseMode"]));
            chkRemind.Checked = Convert.ToBoolean(campaign["AllowRemind"]);
            chkBlock.Checked = Convert.ToBoolean(campaign["IsBlocking"]);
            if (campaign["StartOn"] != DBNull.Value) txtStart.Text = Convert.ToDateTime(campaign["StartOn"]).ToString("yyyy-MM-dd HH:mm");
            if (campaign["CloseOn"] != DBNull.Value) txtClose.Text = Convert.ToDateTime(campaign["CloseOn"]).ToString("yyyy-MM-dd HH:mm");
            DataTable rules = AnnounceStore.Rules(id);
            if (rules.Rows.Count > 0)
            {
                DataRow rule = rules.Rows[0];
                chkActive.Checked = Convert.ToBoolean(rule["RequireActive"]);
                chkOnline.Checked = Convert.ToBoolean(rule["RequireOnline"]);
                SelectValue(ddlState, Convert.ToString(rule["WorkState"]));
                SelectValue(ddlRegion, Convert.ToString(rule["WorkRegion"]));
                SelectValue(ddlCompany, Convert.ToString(rule["WorkCompany"]));
                SelectValue(ddlRole, Convert.ToString(rule["UserRoleType"]));
                SelectValue(ddlSkill, Convert.ToString(rule["SkillCategory"]));
                SelectValue(ddlDesg, Convert.ToString(rule["SkillDesignation"]));
                txtInclude.Text = Convert.ToString(rule["IncludeWorkmanCsv"]);
                txtExclude.Text = Convert.ToString(rule["ExcludeWorkmanCsv"]);
            }
            DataTable questions = AnnounceStore.Questions(id);
            List<string> lines = new List<string>();
            for (int i = 0; i < questions.Rows.Count; i++)
            {
                int qid = Convert.ToInt32(questions.Rows[i]["Id"]);
                string line = Convert.ToString(questions.Rows[i]["QuestionType"]) + "|" + Convert.ToString(questions.Rows[i]["QuestionText"]);
                DataTable options = AnnounceStore.Options(qid);
                if (options.Rows.Count > 0)
                {
                    List<string> opts = new List<string>();
                    for (int o = 0; o < options.Rows.Count; o++) opts.Add(Convert.ToString(options.Rows[o]["OptionText"]));
                    line += "|" + string.Join(";", opts.ToArray());
                }
                lines.Add(line);
            }
            txtQuestions.Text = string.Join(Environment.NewLine, lines.ToArray());
        }

        private void BindLookups()
        {
            BindDdl(ddlState, "WorkState", "Any state");
            BindDdl(ddlRegion, "WorkRegion", "Any region");
            BindDdl(ddlCompany, "WorkCompany", "Any company");
            BindDdl(ddlRole, "User_RoleType", "Any role");
            BindDdl(ddlSkill, "SkillCategory", "Any skill");
            BindDdl(ddlDesg, "SkillDesignation", "Any designation");
        }

        private static void BindDdl(DropDownList ddl, string column, string anyText)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(anyText, ""));
            DataTable table = AnnounceStore.DistinctMuster(column);
            for (int i = 0; i < table.Rows.Count; i++)
            {
                string value = Convert.ToString(table.Rows[i]["Value"]);
                ddl.Items.Add(new ListItem(value, value));
            }
        }

        private static List<AnnounceQuestionDraft> ParseQuestions(string text)
        {
            List<AnnounceQuestionDraft> list = new List<AnnounceQuestionDraft>();
            if (string.IsNullOrWhiteSpace(text)) return list;
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                string[] parts = line.Split('|');
                AnnounceQuestionDraft q = new AnnounceQuestionDraft();
                q.Required = true;
                q.Options = new List<string>();
                if (parts.Length == 1)
                {
                    q.Type = "Text";
                    q.Text = parts[0];
                }
                else
                {
                    q.Type = parts[0].Trim();
                    q.Text = parts[1].Trim();
                    if (parts.Length > 2)
                    {
                        string[] opts = parts[2].Split(';');
                        for (int o = 0; o < opts.Length; o++)
                        {
                            if (!string.IsNullOrWhiteSpace(opts[o])) q.Options.Add(opts[o].Trim());
                        }
                    }
                }
                list.Add(q);
            }
            return list;
        }

        private static DateTime? ParseWhen(string text)
        {
            DateTime value;
            if (DateTime.TryParseExact((text ?? "").Trim(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
                return value;
            if (DateTime.TryParse(text, out value)) return value;
            return null;
        }

        private static string SelectedOrEmpty(DropDownList ddl)
        {
            return ddl.SelectedValue ?? "";
        }

        private static void SelectValue(DropDownList ddl, string value)
        {
            if (ddl.Items.FindByValue(value ?? "") != null) ddl.SelectedValue = value ?? "";
        }

        private void announceSyncFallback()
        {
            if (string.IsNullOrEmpty(hidBody.Value) && Request.Form[hidBody.UniqueID] != null)
                hidBody.Value = Request.Form[hidBody.UniqueID];
        }
    }
}
