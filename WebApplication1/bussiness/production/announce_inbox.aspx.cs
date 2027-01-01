using System;
using System.Web.UI;

namespace WebApplication1.bussiness.production
{
    public partial class announce_inbox : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USERID"] == null || Session["WORKMAN"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (!AnnounceStore.TablesReady())
            {
                lblMsg.Text = "Announcement tables are not installed.";
                return;
            }
            if (!IsPostBack)
            {
                gvInbox.DataSource = AnnounceStore.Inbox(Session["WORKMAN"].ToString());
                gvInbox.DataBind();
            }
        }
    }
}
