/* When: 2026-12-02 | Why: Bind LMS state-changing requests to the authenticated session to mitigate CSRF. | What: Added session-bound ViewState protection and a cryptographically random session token for progress requests without changing LMS business behavior. */
/* When: 2026-12-01 | Why: Correct two adjudicated eLMS P1 defects without expanding scope | What: Encode untrusted admin message output and prevent cross-course assignment-rule child mutations when the parent update affects zero rows. */
using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class lms_assign : System.Web.UI.Page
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
                BindCatalogs();
                SelectCourseFromQuery();
                LoadRule();
                BindCourseData();
            }
        }

        private int CourseId
        {
            get
            {
                int id;
                if (int.TryParse(ddlCourse.SelectedValue, out id)) return id;
                return 0;
            }
        }

        private int RuleId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["rule"], out id)) return id;
                return 0;
            }
        }

        private void BindCourses()
        {
            ddlCourse.Items.Clear();
            ddlCourse.Items.Add(new ListItem("Select a course", ""));
            DataTable courses = LmsStore.Courses();
            foreach (DataRow row in courses.Rows)
            {
                ddlCourse.Items.Add(new ListItem(Convert.ToString(row["CourseName"]), Convert.ToString(row["Id"])));
            }
        }

        private void BindCatalogs()
        {
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlDesignation, "SELECT Designation_DB, MIN(Designation_Type) AS Designation_Type FROM dbo.tlb_payroll_designation WHERE Designation_DB IS NOT NULL GROUP BY Designation_DB ORDER BY MIN(Designation_Type)", "Designation_DB", "Designation_Type"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlCategory, "SELECT Category_DB, MIN(Category_Type) AS Category_Type FROM dbo.tlb_payroll_category WHERE Category_DB IS NOT NULL GROUP BY Category_DB ORDER BY MIN(Category_Type)", "Category_DB", "Category_Type"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlCountry, "SELECT Country_Code, MIN(Country_Name) AS Country_Name FROM dbo.tlb_work_country WHERE Country_Code IS NOT NULL GROUP BY Country_Code ORDER BY MIN(Country_Name)", "Country_Code", "Country_Name"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlState, "SELECT State_Code, MIN(State_Name) AS State_Name FROM dbo.tlb_work_state WHERE State_Code IS NOT NULL GROUP BY State_Code ORDER BY MIN(State_Name)", "State_Code", "State_Name"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlRegion, "SELECT Work_Region_Code, MIN(Work_Region_Name) AS Work_Region_Name FROM dbo.tlb_work_state_region WHERE Work_Region_Code IS NOT NULL GROUP BY Work_Region_Code ORDER BY MIN(Work_Region_Name)", "Work_Region_Code", "Work_Region_Name"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlCompany, "SELECT Company_Code, MIN(Company_Name) AS Company_Name FROM dbo.tlb_workregion_company WHERE Company_Code IS NOT NULL GROUP BY Company_Code ORDER BY MIN(Company_Name)", "Company_Code", "Company_Name"));
            lblMsg.Text = JoinMessage(lblMsg.Text, LmsStore.TryBindOptional(ddlWorksite, "SELECT Worksite_Code, MIN(Worksite_Name) AS Worksite_Name FROM dbo.tlb_atsworksites WHERE Worksite_Code IS NOT NULL GROUP BY Worksite_Code ORDER BY MIN(Worksite_Name)", "Worksite_Code", "Worksite_Name"));
        }

        private static string JoinMessage(string current, string next)
        {
            if (string.IsNullOrWhiteSpace(next)) return current;
            if (string.IsNullOrWhiteSpace(current)) return next;
            return current + " " + next;
        }

        private void SelectCourseFromQuery()
        {
            string course = Request.QueryString["course"];
            if (string.IsNullOrEmpty(course)) return;
            ListItem item = ddlCourse.Items.FindByValue(course);
            if (item != null) ddlCourse.SelectedValue = course;
        }

        private void BindCourseData()
        {
            pnlRule.Visible = CourseId > 0;
            if (CourseId <= 0) return;
            lnkNewRule.NavigateUrl = "lms_assign.aspx?course=" + CourseId.ToString();
            gvRules.DataSource = LmsStore.Rules(CourseId);
            gvRules.DataBind();
            gvExclude.DataSource = LmsStore.Excludes(CourseId);
            gvExclude.DataBind();
            gvEnrolled.DataSource = LmsStore.Enrollments(CourseId);
            gvEnrolled.DataBind();
        }

        private void LoadRule()
        {
            if (RuleId <= 0) return;
            DataRow rule = LmsStore.Rule(RuleId);
            if (rule == null) return;
            txtRuleName.Text = Convert.ToString(rule["RuleName"]);
            chkRuleActive.Checked = Convert.ToBoolean(rule["IsActive"]);
            SelectIfPresent(ddlDesignation, Convert.ToString(rule["SkillDesignationDB"]));
            SelectIfPresent(ddlCategory, Convert.ToString(rule["SkillCategoryDB"]));
            SelectIfPresent(ddlCountry, Convert.ToString(rule["WorkCountry"]));
            SelectIfPresent(ddlState, Convert.ToString(rule["WorkState"]));
            SelectIfPresent(ddlRegion, Convert.ToString(rule["WorkRegion"]));
            SelectIfPresent(ddlCompany, Convert.ToString(rule["WorkCompany"]));
            SelectIfPresent(ddlWorksite, Convert.ToString(rule["Worksite_Code"]));
            txtEmployeeCodes.Text = LmsStore.RuleEmployeeCodes(RuleId);
        }

        private static void SelectIfPresent(DropDownList list, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            ListItem item = list.Items.FindByValue(value);
            if (item != null) list.SelectedValue = value;
        }

        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CourseId <= 0) Response.Redirect("lms_assign.aspx");
            Response.Redirect("lms_assign.aspx?course=" + CourseId.ToString());
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister()) return;
            string message;
            DataTable matches = LmsStore.PreviewMatches(ddlDesignation.SelectedValue, ddlCategory.SelectedValue, ddlCountry.SelectedValue, ddlState.SelectedValue, ddlRegion.SelectedValue, ddlCompany.SelectedValue, ddlWorksite.SelectedValue, LmsStore.SplitCodes(txtEmployeeCodes.Text), out message);
            lblMsg.Text = message;
            gvPreview.DataSource = matches;
            gvPreview.DataBind();
            BindCourseData();
        }

        protected void btnSaveRule_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister() || CourseId <= 0) return;
            LmsSaveResult result = LmsStore.SaveRule(RuleId, CourseId, txtRuleName.Text, chkRuleActive.Checked, ddlDesignation.SelectedValue, ddlCategory.SelectedValue, ddlCountry.SelectedValue, ddlState.SelectedValue, ddlRegion.SelectedValue, ddlCompany.SelectedValue, ddlWorksite.SelectedValue, LmsStore.SplitCodes(txtEmployeeCodes.Text), LmsStore.CurrentWorkman(this));
            if (!result.Ok)
            {
                lblMsg.Text = result.Message;
                BindCourseData();
                return;
            }
            Response.Redirect("lms_assign.aspx?course=" + CourseId.ToString() + "&rule=" + result.Id.ToString() + "&msg=" + Server.UrlEncode(result.Message));
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister() || CourseId <= 0) return;
            int added = LmsStore.RefreshEnrollments(CourseId, null);
            lblMsg.Text = added.ToString() + " new enrollment(s). People who already had the course were left as they are.";
            BindCourseData();
        }

        protected void btnExclude_Click(object sender, EventArgs e)
        {
            if (!LmsStore.CanAdminister() || CourseId <= 0) return;
            LmsSaveResult result = LmsStore.Exclude(CourseId, txtExclude.Text, txtExcludeReason.Text, LmsStore.CurrentWorkman(this));
            lblMsg.Text = result.Message;
            txtExclude.Text = "";
            txtExcludeReason.Text = "";
            BindCourseData();
        }

        protected void gvRules_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!LmsStore.CanAdminister() || e.CommandName != "Deactivate") return;
            int ruleId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out ruleId)) return;
            LmsStore.DeactivateRule(ruleId, CourseId);
            lblMsg.Text = "Rule deactivated. Existing enrollments stay.";
            BindCourseData();
        }

        protected void gvExclude_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!LmsStore.CanAdminister() || e.CommandName != "RemoveExclude") return;
            int excludeId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out excludeId)) return;
            LmsStore.RemoveExclude(excludeId, CourseId);
            lblMsg.Text = "Exclusion removed. Refresh assignments to enroll this employee if a rule matches.";
            BindCourseData();
        }
    }
}
