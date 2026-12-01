using System;

namespace WebApplication1.bussiness.production
{
    public partial class lms_mylearning : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!LmsStore.EnsureLoggedIn(this)) return;
            if (!LmsStore.TablesReady())
            {
                lblMsg.Text = "Run scripts/create_lms_module.sql before using e-LMS.";
                pnlMain.Visible = false;
                return;
            }
            if (!IsPostBack)
            {
                string workman = LmsStore.CurrentWorkman(this);
                gvTopics.DataSource = LmsStore.MyTopics(workman);
                gvTopics.DataBind();
                gvCourses.DataSource = LmsStore.MyCourseCertificates(workman);
                gvCourses.DataBind();
            }
        }
    }
}
