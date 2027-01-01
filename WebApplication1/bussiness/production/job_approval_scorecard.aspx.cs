using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplication1.bussiness.production
{
    public partial class job_approval_scorecard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthorizationService.IsAuthenticated())
            {
                Response.Redirect("~/login.aspx", false);
                return;
            }
            if (!AuthorizationService.IsAdmin())
            {
                Response.Redirect("~/bussiness/production/homepage_v2.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                BindScorecard();
            }
        }

        protected void btn_search_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.IsAdmin())
            {
                Response.Redirect("~/bussiness/production/homepage_v2.aspx", false);
                return;
            }
            BindScorecard();
        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {
            txt_incharge.Text = "";
            txt_jobid.Text = "";
            BindScorecard();
        }

        private void BindScorecard()
        {
            string incharge = (txt_incharge.Text ?? "").Trim();
            string jobid = (txt_jobid.Text ?? "").Trim();
            string constr = ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT JOB_InchargeWrk,
                                 MAX(JOB_InchargeName) AS JOB_InchargeName,
                                 SUM(CASE WHEN EventType IN (@LockEvent, @RelockEvent) THEN 1 ELSE 0 END) AS MissCount,
                                 SUM(CASE WHEN EventType = @LockEvent THEN 1 ELSE 0 END) AS FirstLockCount,
                                 SUM(CASE WHEN EventType = @RelockEvent THEN 1 ELSE 0 END) AS RelockCount,
                                 SUM(CASE WHEN EventType = @UnlockEvent THEN 1 ELSE 0 END) AS UnlockCount,
                                 SUM(CASE WHEN EventType = @LateEvent THEN 1 ELSE 0 END) AS LateCount
                          FROM tbl_job_approval_lock_audit
                          WHERE (@Incharge = '' OR JOB_InchargeWrk = @Incharge)
                            AND (@JOBID = '' OR JOBID = @JOBID)
                          GROUP BY JOB_InchargeWrk
                          ORDER BY MissCount DESC, JOB_InchargeWrk", conn))
                    {
                        cmd.Parameters.AddWithValue("@LockEvent", JobApprovalLock.EventWindowMissedLock);
                        cmd.Parameters.AddWithValue("@RelockEvent", JobApprovalLock.EventShieldExpiredRelock);
                        cmd.Parameters.AddWithValue("@UnlockEvent", JobApprovalLock.EventAdminUnlock);
                        cmd.Parameters.AddWithValue("@LateEvent", JobApprovalLock.EventLateApproval);
                        cmd.Parameters.AddWithValue("@Incharge", incharge);
                        cmd.Parameters.AddWithValue("@JOBID", jobid);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        gv_scorecard.DataSource = dt;
                        gv_scorecard.DataBind();
                    }

                    using (SqlCommand trailCmd = new SqlCommand(
                        @"SELECT TOP 300 EventOn, JOBID, JOB_InchargeWrk, JOB_InchargeName, EventType, ActorWrk, ActorName, UnblockedUntil, Detail
                          FROM tbl_job_approval_lock_audit
                          WHERE (@Incharge = '' OR JOB_InchargeWrk = @Incharge)
                            AND (@JOBID = '' OR JOBID = @JOBID)
                          ORDER BY EventOn DESC, Id DESC", conn))
                    {
                        trailCmd.Parameters.AddWithValue("@Incharge", incharge);
                        trailCmd.Parameters.AddWithValue("@JOBID", jobid);
                        DataTable trail = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(trailCmd))
                        {
                            da.Fill(trail);
                        }
                        gv_trail.DataSource = trail;
                        gv_trail.DataBind();
                    }
                }
                lbl_msg.Text = "Miss counts are WINDOW_MISSED_LOCK plus SHIELD_EXPIRED_RELOCK.";
            }
            catch (Exception ex)
            {
                lbl_msg.Text = "Scorecard could not be loaded. Apply scripts/cr-2026q4-036-approval-lock-audit.sql first. " + ex.Message;
                gv_scorecard.DataSource = null;
                gv_scorecard.DataBind();
                gv_trail.DataSource = null;
                gv_trail.DataBind();
            }
        }
    }
}
