/* When: 2026-12-02 | Why: Bind LMS state-changing requests to the authenticated session to mitigate CSRF. | What: Added session-bound ViewState protection and a cryptographically random session token for progress requests without changing LMS business behavior. */
/* When: 2026-12-02 | Why: Enforce topic ownership and atomic question deletion while preserving existing WebForms behavior. | What: Consolidate question/option deletion into one validated transaction, return truthful operation results, and prevent cross-topic side effects. */
/* When: 2026-12-01 | Why: Correct two adjudicated eLMS P1 defects without expanding scope | What: Encode untrusted admin message output and prevent cross-course assignment-rule child mutations when the parent update affects zero rows. */
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class lms_admin : System.Web.UI.Page
    {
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
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.Form != null) Page.Form.Enctype = "multipart/form-data";
            if (!LmsStore.EnsureLoggedIn(this)) return;
            if (!LmsStore.CanAdminister())
            {
                lblMsg.Text = "You do not have access to e-LMS administration.";
                pnlMain.Visible = false;
                return;
            }
            if (!LmsStore.TablesReady())
            {
                lblMsg.Text = "Run scripts/create_lms_module.sql before using e-LMS.";
                pnlMain.Visible = false;
                return;
            }
            if (!IsPostBack)
            {
                if (Request.QueryString["msg"] != null) lblMsg.Text = Server.HtmlEncode(Request.QueryString["msg"]);
                BindCourses();
                LoadSelected();
            }
        }

        private int CourseId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["course"], out id)) return id;
                return 0;
            }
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

        private bool EditingTopic
        {
            get
            {
                return TopicId > 0 || string.Equals(Request.QueryString["topic"], "new", StringComparison.OrdinalIgnoreCase);
            }
        }

        private void BindCourses()
        {
            gvCourses.DataSource = LmsStore.Courses();
            gvCourses.DataBind();
        }

        private void LoadSelected()
        {
            pnlTopic.Visible = false;
            pnlTopicList.Visible = false;
            pnlQuestion.Visible = false;
            if (CourseId <= 0) return;
            DataRow course = LmsStore.Course(CourseId);
            if (course == null) return;
            txtCourseName.Text = Convert.ToString(course["CourseName"]);
            txtCourseDescription.Text = Convert.ToString(course["Description"]);
            chkCourseActive.Checked = Convert.ToBoolean(course["IsActive"]);
            lblPage.Text = Convert.ToString(course["CourseName"]);
            lnkBack.Visible = true;
            lnkBack.NavigateUrl = "lms_admin.aspx";
            lnkBack.Text = "All courses";
            pnlCourseList.Visible = false;
            lnkNewTopic.NavigateUrl = "lms_admin.aspx?course=" + CourseId.ToString() + "&topic=new";
            gvTopics.DataSource = LmsStore.Topics(CourseId);
            gvTopics.DataBind();
            if (!EditingTopic)
            {
                pnlTopicList.Visible = true;
                return;
            }

            pnlCatalog.Visible = false;
            pnlTopic.Visible = true;
            lblPage.Text = "New topic";
            lnkBack.NavigateUrl = "lms_admin.aspx?course=" + CourseId.ToString();
            lnkBack.Text = Convert.ToString(course["CourseName"]);
            if (TopicId <= 0) return;
            DataRow topic = LmsStore.Topic(TopicId);
            if (topic == null || Convert.ToInt32(topic["CourseId"]) != CourseId)
            {
                pnlTopic.Visible = false;
                pnlTopicList.Visible = true;
                lblPage.Text = Convert.ToString(course["CourseName"]);
                return;
            }
            txtTopicName.Text = Convert.ToString(topic["TopicName"]);
            string contentType = Convert.ToString(topic["ContentType"]);
            if (ddlContentType.Items.FindByValue(contentType) != null) ddlContentType.SelectedValue = contentType;
            txtContentUrl.Text = Convert.ToString(topic["ContentUrl"]);
            txtPassPercent.Text = Convert.ToString(topic["PassPercent"]);
            txtMilestone.Text = Convert.ToString(topic["MilestonePercent"]);
            txtMinView.Text = Convert.ToString(topic["MinViewSeconds"]);
            txtSortOrder.Text = Convert.ToString(topic["SortOrder"]);
            chkTopicActive.Checked = Convert.ToBoolean(topic["IsActive"]);
            lblPage.Text = Convert.ToString(topic["TopicName"]);
            pnlQuestion.Visible = true;
            gvQuestions.DataSource = LmsStore.Questions(TopicId);
            gvQuestions.DataBind();
            ApplyQuestionType();
        }

        protected void btnSaveCourse_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister()) return;
            LmsSaveResult result = LmsStore.SaveCourse(CourseId, txtCourseName.Text, txtCourseDescription.Text, chkCourseActive.Checked, LmsStore.CurrentWorkman(this));
            if (!result.Ok)
            {
                lblMsg.Text = result.Message;
                return;
            }
            if (TopicIsOnForm())
            {
                LmsSaveResult topic = SaveTopicFromForm(result.Id);
                string message = result.Message + " " + topic.Message;
                lblMsg.Text = message;
                if (!topic.Ok) return;
                Response.Redirect("lms_admin.aspx?course=" + result.Id.ToString() + "&topic=" + topic.Id.ToString() + "&msg=" + Server.UrlEncode(message));
                return;
            }
            Response.Redirect("lms_admin.aspx?course=" + result.Id.ToString() + "&msg=" + Server.UrlEncode(result.Message));
        }

        protected void btnSaveTopic_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister() || CourseId <= 0) return;
            LmsSaveResult result = SaveTopicFromForm(CourseId);
            lblMsg.Text = result.Message;
            if (result.Ok) Response.Redirect("lms_admin.aspx?course=" + CourseId.ToString() + "&topic=" + result.Id.ToString() + "&msg=" + Server.UrlEncode(result.Message));
        }

        private bool TopicIsOnForm()
        {
            return TopicId > 0 || txtTopicName.Text.Trim().Length > 0 || txtContentUrl.Text.Trim().Length > 0 || fuContent.HasFile;
        }

        private LmsSaveResult SaveTopicFromForm(int courseId)
        {
            int passPercent;
            int sortOrder;
            int milestone;
            int minView;
            if (!int.TryParse(txtPassPercent.Text, out passPercent)) passPercent = 80;
            if (!int.TryParse(txtSortOrder.Text, out sortOrder)) sortOrder = 1;
            if (!int.TryParse(txtMilestone.Text, out milestone)) milestone = 90;
            if (!int.TryParse(txtMinView.Text, out minView)) minView = 30;
            string contentUrl = txtContentUrl.Text.Trim();
            string contentType = ddlContentType.SelectedValue;
            string uploadError;
            string stored = StoreUpload(out uploadError);
            if (uploadError != null)
            {
                LmsSaveResult failed = new LmsSaveResult();
                failed.Message = uploadError;
                return failed;
            }
            if (stored != null)
            {
                contentUrl = stored;
                string fromFile = LmsStore.ContentTypeForExtension(Path.GetExtension(stored));
                if (fromFile != null) contentType = fromFile;
            }
            return LmsStore.SaveTopic(TopicId, courseId, txtTopicName.Text, contentType, contentUrl, passPercent, sortOrder, chkTopicActive.Checked, milestone, minView, LmsStore.CurrentWorkman(this));
        }

        private string StoreUpload(out string error)
        {
            error = null;
            if (!fuContent.HasFile) return null;
            if (fuContent.PostedFile.ContentLength > 200 * 1024 * 1024)
            {
                error = "The file is larger than 200 MB.";
                return null;
            }
            string extension = Path.GetExtension(Path.GetFileName(fuContent.FileName)).ToLowerInvariant();
            if (LmsStore.ContentTypeForExtension(extension) == null)
            {
                error = "Upload a PDF, video, or image. Other files stay on an https link.";
                return null;
            }
            string folder = Server.MapPath("~/erp_images/Lms");
            Directory.CreateDirectory(folder);
            string name = DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + extension;
            fuContent.SaveAs(Path.Combine(folder, name));
            return "/erp_images/Lms/" + name;
        }

        protected void ddlQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyQuestionType();
        }

        private void ApplyQuestionType()
        {
            bool trueFalse = ddlQuestionType.SelectedValue == "TrueFalse";
            pnlChoice.Visible = !trueFalse;
            pnlTrueFalse.Visible = trueFalse;
        }

        protected void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister() || TopicId <= 0) return;
            ApplyQuestionType();
            List<string> options = new List<string>();
            List<int> correct = new List<int>();
            if (ddlQuestionType.SelectedValue == "TrueFalse")
            {
                options.Add("True");
                options.Add("False");
                correct.Add(rblTrueFalse.SelectedValue == "False" ? 1 : 0);
            }
            else
            {
                options.Add(txtOpt1.Text);
                options.Add(txtOpt2.Text);
                options.Add(txtOpt3.Text);
                options.Add(txtOpt4.Text);
                if (chkCorrect1.Checked) correct.Add(0);
                if (chkCorrect2.Checked) correct.Add(1);
                if (chkCorrect3.Checked) correct.Add(2);
                if (chkCorrect4.Checked) correct.Add(3);
            }
            int questionId = 0;
            int.TryParse(hidQuestionId.Value, out questionId);
            LmsSaveResult result = LmsStore.SaveQuestion(questionId, TopicId, ddlQuestionType.SelectedValue, txtQuestion.Text, options, correct);
            lblMsg.Text = result.Message;
            if (!result.Ok) return;
            ClearQuestionForm();
            gvQuestions.DataSource = LmsStore.Questions(TopicId);
            gvQuestions.DataBind();
            gvTopics.DataSource = LmsStore.Topics(CourseId);
            gvTopics.DataBind();
        }

        protected void lnkClearQuestion_Click(object sender, EventArgs e)
        {
            ClearQuestionForm();
        }

        protected void gvQuestions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!LmsStore.CanAdminister()) return;
            int questionId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out questionId)) return;
            if (e.CommandName == "OpenQuestion")
            {
                LoadQuestion(questionId);
                return;
            }
            if (e.CommandName != "DeleteQuestion") return;
            LmsSaveResult result = LmsStore.DeleteQuestion(questionId, TopicId);
            lblMsg.Text = result.Message;
            if (!result.Ok) return;
            if (hidQuestionId.Value == questionId.ToString()) ClearQuestionForm();
            gvQuestions.DataSource = LmsStore.Questions(TopicId);
            gvQuestions.DataBind();
            DataRow topic = LmsStore.Topic(TopicId);
            if (topic != null) chkTopicActive.Checked = Convert.ToBoolean(topic["IsActive"]);
            gvTopics.DataSource = LmsStore.Topics(CourseId);
            gvTopics.DataBind();
        }

        private void LoadQuestion(int questionId)
        {
            DataRow question = LmsStore.Question(questionId);
            if (question == null || Convert.ToInt32(question["TopicId"]) != TopicId)
            {
                lblMsg.Text = "That question was not found on this topic.";
                return;
            }
            hidQuestionId.Value = questionId.ToString();
            txtQuestion.Text = Convert.ToString(question["QuestionText"]);
            string questionType = Convert.ToString(question["QuestionType"]);
            if (ddlQuestionType.Items.FindByValue(questionType) != null) ddlQuestionType.SelectedValue = questionType;
            ApplyQuestionType();
            txtOpt1.Text = "";
            txtOpt2.Text = "";
            txtOpt3.Text = "";
            txtOpt4.Text = "";
            chkCorrect1.Checked = false;
            chkCorrect2.Checked = false;
            chkCorrect3.Checked = false;
            chkCorrect4.Checked = false;
            TextBox[] boxes = new TextBox[] { txtOpt1, txtOpt2, txtOpt3, txtOpt4 };
            CheckBox[] marks = new CheckBox[] { chkCorrect1, chkCorrect2, chkCorrect3, chkCorrect4 };
            DataTable options = LmsStore.QuestionOptions(questionId);
            if (questionType == "TrueFalse")
            {
                foreach (DataRow option in options.Rows)
                {
                    if (!Convert.ToBoolean(option["IsCorrect"])) continue;
                    rblTrueFalse.SelectedValue = string.Equals(Convert.ToString(option["OptionText"]), "False", StringComparison.OrdinalIgnoreCase) ? "False" : "True";
                }
            }
            else
            {
                int index = 0;
                foreach (DataRow option in options.Rows)
                {
                    if (index >= boxes.Length) break;
                    boxes[index].Text = Convert.ToString(option["OptionText"]);
                    marks[index].Checked = Convert.ToBoolean(option["IsCorrect"]);
                    index++;
                }
            }
            btnSaveQuestion.Text = "Save question";
            lnkClearQuestion.Visible = true;
            lblMsg.Text = "Editing this question. Save replaces its answers.";
        }

        private void ClearQuestionForm()
        {
            hidQuestionId.Value = "0";
            txtQuestion.Text = "";
            txtOpt1.Text = "";
            txtOpt2.Text = "";
            txtOpt3.Text = "";
            txtOpt4.Text = "";
            chkCorrect1.Checked = false;
            chkCorrect2.Checked = false;
            chkCorrect3.Checked = false;
            chkCorrect4.Checked = false;
            btnSaveQuestion.Text = "Add question";
            lnkClearQuestion.Visible = false;
        }
    }
}
