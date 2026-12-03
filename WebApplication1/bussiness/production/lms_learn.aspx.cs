/* When: 2026-12-02 | Why: Bind LMS state-changing requests to the authenticated session to mitigate CSRF. | What: Added session-bound ViewState protection and a cryptographically random session token for progress requests without changing LMS business behavior. */
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class lms_learn : System.Web.UI.Page
    {
        private DataTable _options;

        protected string ProgressRequestToken
        {
            get
            {
                if (Session == null) return "";
                string token = Session[SessionKeys.LmsProgressToken] as string;
                return token ?? "";
            }
        }

        protected override void OnInit(EventArgs e)
        {
            string sessionId = null;
            try
            {
                if (Session != null) sessionId = Session.SessionID;
            }
            catch (HttpException)
            {
                sessionId = null;
            }
            if (string.IsNullOrEmpty(sessionId))
            {
                throw new HttpException(403, "A valid session is required.");
            }
            ViewStateUserKey = sessionId;
            EnsureProgressToken();
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!LmsStore.EnsureLoggedIn(this)) return;
            if (!LmsStore.TablesReady())
            {
                lblMsg.Text = "Run scripts/create_lms_module.sql before using e-LMS.";
                return;
            }
            if (!IsPostBack) BindTopic();
            else LoadOptions();
        }

        private int TopicId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["topic"], out id)) return id;
                return 0;
            }
        }

        private void BindTopic()
        {
            string workman = LmsStore.CurrentWorkman(this);
            DataRow topic = LmsStore.LearnerTopic(workman, TopicId);
            if (topic == null)
            {
                lblMsg.Text = "This topic is not assigned to you.";
                pnlMain.Visible = false;
                return;
            }
            string url = Convert.ToString(topic["ContentUrl"]);
            if (!LmsStore.IsAcceptedContent(url))
            {
                lblMsg.Text = "This topic does not have a playable link or uploaded file.";
                pnlMain.Visible = false;
                return;
            }
            LmsStore.MarkContentOpened(workman, TopicId);
            pnlMain.Visible = true;
            lblHeading.Text = Convert.ToString(topic["CourseName"]) + " — " + Convert.ToString(topic["TopicName"]);
            string kind = LmsStore.PlayerKind(Convert.ToString(topic["ContentType"]), url);
            int progress = Convert.ToInt32(topic["ProgressPercent"]);
            int milestone = Convert.ToInt32(topic["MilestonePercent"]);
            int minView = Convert.ToInt32(topic["MinViewSeconds"]);
            bool complete = topic["ContentCompletedOn"] != DBNull.Value;
            lblType.Text = Convert.ToString(topic["ContentType"]) + " plays on this page.";
            if (kind == "video" || kind == "youtube")
            {
                lblMilestone.Text = "The quiz opens after " + milestone.ToString() + "% of the video. Skipping ahead is held at the furthest point already watched.";
            }
            else
            {
                lblMilestone.Text = "Progress moves every few seconds while this tab stays visible. The quiz opens at " + milestone.ToString() + "%. Reaching 100% takes about " + minView.ToString() + " seconds. A blank frame means the host refused to be embedded.";
            }
            lblPass.Text = "Pass mark: " + Convert.ToString(topic["PassPercent"]) + "%.";
            lmsStage.Attributes["data-topic"] = TopicId.ToString();
            lmsStage.Attributes["data-kind"] = kind;
            lmsStage.Attributes["data-video"] = LmsStore.YoutubeId(url) ?? "";
            lmsStage.Attributes["data-progress"] = progress.ToString();
            lmsStage.Attributes["data-complete"] = complete ? "1" : "0";
            lmsBar.Style["width"] = progress.ToString() + "%";
            lmsBar.InnerText = progress.ToString() + "%";
            litPlayer.Text = PlayerMarkup(kind, url, Convert.ToString(topic["TopicName"]));
            int certificateId = Convert.ToInt32(topic["CertificateId"]);
            if (certificateId > 0)
            {
                lnkCertificate.Visible = true;
                lnkCertificate.NavigateUrl = "lms_certificate.aspx?id=" + certificateId.ToString();
            }
            pnlQuiz.Visible = complete;
            if (complete) BindQuiz();
        }

        private static string PlayerMarkup(string kind, string url, string title)
        {
            string encoded = HttpUtility.HtmlAttributeEncode(url);
            string safeTitle = HttpUtility.HtmlAttributeEncode(title);
            if (kind == "youtube")
            {
                return "<div id=\"lmsYt\" style=\"width:100%;height:480px;background:#111;\"></div>";
            }
            if (kind == "video")
            {
                return "<video id=\"lmsVideo\" controls preload=\"metadata\" src=\"" + encoded + "\"></video>";
            }
            if (kind == "image")
            {
                return "<img alt=\"" + safeTitle + "\" src=\"" + encoded + "\" style=\"max-width:100%;\" />";
            }
            return "<iframe title=\"" + safeTitle + "\" src=\"" + encoded + "\" style=\"width:100%;height:520px;border:1px solid #ddd;\"></iframe>";
        }

        private void LoadOptions()
        {
            if (TopicId > 0) _options = LmsStore.QuizOptions(TopicId);
        }

        private void BindQuiz()
        {
            LoadOptions();
            rptQuestions.DataSource = LmsStore.QuizQuestions(TopicId);
            rptQuestions.DataBind();
        }

        protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            DataRowView view = (DataRowView)e.Item.DataItem;
            int questionId = Convert.ToInt32(view["Id"]);
            bool multi = Convert.ToString(view["QuestionType"]) == "Multi";
            RadioButtonList radios = (RadioButtonList)e.Item.FindControl("rblOptions");
            CheckBoxList checks = (CheckBoxList)e.Item.FindControl("cblOptions");
            radios.Visible = !multi;
            checks.Visible = multi;
            if (_options == null) return;
            DataView options = new DataView(_options);
            options.RowFilter = "QuestionId = " + questionId.ToString();
            ListControl list = multi ? (ListControl)checks : radios;
            list.DataSource = options;
            list.DataTextField = "OptionText";
            list.DataValueField = "Id";
            list.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Dictionary<int, List<int>> answers = new Dictionary<int, List<int>>();
            foreach (RepeaterItem item in rptQuestions.Items)
            {
                HiddenField hidden = (HiddenField)item.FindControl("hidQuestionId");
                RadioButtonList radios = (RadioButtonList)item.FindControl("rblOptions");
                CheckBoxList checks = (CheckBoxList)item.FindControl("cblOptions");
                int questionId;
                if (hidden == null || !int.TryParse(hidden.Value, out questionId)) continue;
                List<int> picked = new List<int>();
                if (checks != null && checks.Visible)
                {
                    foreach (ListItem choice in checks.Items)
                    {
                        int optionId;
                        if (choice.Selected && int.TryParse(choice.Value, out optionId)) picked.Add(optionId);
                    }
                }
                else if (radios != null)
                {
                    int optionId;
                    if (int.TryParse(radios.SelectedValue, out optionId)) picked.Add(optionId);
                }
                if (picked.Count > 0) answers[questionId] = picked;
            }
            LmsAttemptResult result = LmsStore.SubmitAttempt(LmsStore.CurrentWorkman(this), TopicId, answers);
            lblMsg.CssClass = result.Passed ? "text-success" : "text-danger";
            lblMsg.Text = result.Message;
            BindTopic();
            if (result.TopicCertificateId > 0)
            {
                lnkCertificate.Visible = true;
                lnkCertificate.NavigateUrl = "lms_certificate.aspx?id=" + result.TopicCertificateId.ToString();
            }
        }

        private void EnsureProgressToken()
        {
            string existing = Session[SessionKeys.LmsProgressToken] as string;
            if (!string.IsNullOrEmpty(existing)) return;
            byte[] buffer = new byte[32];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buffer);
            }
            Session[SessionKeys.LmsProgressToken] = BitConverter.ToString(buffer).Replace("-", "");
        }
    }
}
