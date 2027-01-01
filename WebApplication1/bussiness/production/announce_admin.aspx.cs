using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class announce_admin : Page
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
                lnkNew.Visible = false;
                return;
            }
            if (!IsPostBack) Bind();
        }

        protected void gvCampaigns_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AnnounceStore.CanAdminister()) return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            string workman = Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "";
            if (string.Equals(e.CommandName, "GoLive", StringComparison.OrdinalIgnoreCase))
                AnnounceStore.SetStatus(id, AnnounceStore.StatusLive, workman);
            if (string.Equals(e.CommandName, "CloseNow", StringComparison.OrdinalIgnoreCase))
                AnnounceStore.SetStatus(id, AnnounceStore.StatusClosed, workman);
            Bind();
        }

        private void Bind()
        {
            AnnounceStore.PromoteDue();
            gvCampaigns.DataSource = AnnounceStore.Campaigns();
            gvCampaigns.DataBind();
        }
    }
}
