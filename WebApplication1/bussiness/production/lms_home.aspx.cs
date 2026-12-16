using System;
using System.Data;

namespace WebApplication1.bussiness.production
{
    public partial class lms_home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!LmsStore.EnsureLoggedIn(this)) return;
            bool admin = LmsStore.CanAdminister();
            bool assign = LmsStore.CanAssign();
            pnlHr.Visible = assign;
            pnlAdmin.Visible = admin;
            if (!LmsStore.TablesReady())
            {
                lblMsg.Text = "Run scripts/create_lms_module.sql before using e-LMS.";
                return;
            }
            if (IsPostBack) return;

            int waiting = 0;
            foreach (DataRow row in LmsStore.MyTopics(LmsStore.CurrentWorkman(this)).Rows)
            {
                if (Convert.ToInt32(row["TopicId"]) == 0) continue;
                if (Convert.ToString(row["Status"]) != "Passed") waiting++;
            }
            badgeTopics.InnerText = waiting.ToString();
            badgeTopics.Attributes["class"] = waiting > 0 ? "badge bg-orange" : "badge bg-green";
            if (!admin) return;
            int courses = LmsStore.Courses().Rows.Count;
            badgeCourses.InnerText = courses.ToString();
        }
    }
}
