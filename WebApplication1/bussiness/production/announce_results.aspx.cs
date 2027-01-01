using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;

namespace WebApplication1.bussiness.production
{
    public partial class announce_results : Page
    {
        private int CampaignId
        {
            get
            {
                int id;
                int.TryParse(Request.QueryString["id"], out id);
                return id;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AnnounceStore.CanAdminister())
            {
                Response.Redirect("~/login.aspx");
                return;
            }
            if (!AnnounceStore.TablesReady() || CampaignId <= 0)
            {
                lblMsg.Text = "Campaign was not found.";
                return;
            }
            if (!IsPostBack) Bind();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (!AnnounceStore.CanAdminister()) return;
            DataTable table = AnnounceStore.Results(CampaignId);
            StringBuilder csv = new StringBuilder();
            csv.AppendLine("WorkmanSL,FullName,Response,OnDutyOn,RemindUntil,AcknowledgedOn");
            for (int i = 0; i < table.Rows.Count; i++)
            {
                csv.Append(Csv(table.Rows[i]["WorkmanSL"]));
                csv.Append(",");
                csv.Append(Csv(table.Rows[i]["FullName"]));
                csv.Append(",");
                csv.Append(Csv(table.Rows[i]["LastAction"]));
                csv.Append(",");
                csv.Append(Csv(table.Rows[i]["OnDutyOn"]));
                csv.Append(",");
                csv.Append(Csv(table.Rows[i]["RemindUntil"]));
                csv.Append(",");
                csv.Append(Csv(table.Rows[i]["AcknowledgedOn"]));
                csv.AppendLine();
            }
            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment;filename=announce-" + CampaignId.ToString() + ".csv");
            Response.Write(csv.ToString());
            Response.End();
        }

        private void Bind()
        {
            DataRow campaign = AnnounceStore.Campaign(CampaignId);
            if (campaign == null)
            {
                lblMsg.Text = "Campaign was not found.";
                return;
            }
            lblTitle.Text = Convert.ToString(campaign["Title"]);
            gvResults.DataSource = AnnounceStore.Results(CampaignId);
            gvResults.DataBind();
            gvAnswers.DataSource = AnnounceStore.Answers(CampaignId);
            gvAnswers.DataBind();
        }

        private static string Csv(object value)
        {
            string text = Convert.ToString(value).Replace("\"", "\"\"");
            return "\"" + text + "\"";
        }
    }
}
