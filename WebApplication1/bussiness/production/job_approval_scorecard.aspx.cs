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
                SetScorecardMonth(DateTime.Now.Year, DateTime.Now.Month);
                BindScorecard();
            }
        }

        protected void btn_search_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            BindScorecard();
        }

        protected void btn_refresh_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            BindScorecard();
        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            txt_incharge.Text = "";
            txt_jobid.Text = "";
            SetScorecardMonth(DateTime.Now.Year, DateTime.Now.Month);
            BindScorecard();
        }

        protected void btn_prevmonth_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            int year = Convert.ToInt32(lbl_year.Text);
            int month = Convert.ToInt32(lbl_monthcode.Text);
            if (month == 1)
            {
                month = 12;
                year -= 1;
            }
            else
            {
                month -= 1;
            }
            SetScorecardMonth(year, month);
            BindScorecard();
        }

        protected void btn_currentdata_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            SetScorecardMonth(DateTime.Now.Year, DateTime.Now.Month);
            BindScorecard();
        }

        protected void btn_nextmonth_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
            {
                return;
            }
            int year = Convert.ToInt32(lbl_year.Text);
            int month = Convert.ToInt32(lbl_monthcode.Text);
            if (month == 12)
            {
                month = 1;
                year += 1;
            }
            else
            {
                month += 1;
            }
            SetScorecardMonth(year, month);
            BindScorecard();
        }

        protected string Job360Url(object jobidObj)
        {
            string jobid = jobidObj == null || jobidObj == DBNull.Value ? "" : jobidObj.ToString().Trim();
            if (jobid.Length == 0)
            {
                return "job_360_view.aspx";
            }
            return "job_360_view.aspx?jobid=" + Server.UrlEncode(jobid);
        }

        private bool RequireAdmin()
        {
            if (!AuthorizationService.IsAdmin())
            {
                Response.Redirect("~/bussiness/production/homepage_v2.aspx", false);
                return false;
            }
            return true;
        }

        private void SetScorecardMonth(int year, int month)
        {
            lbl_year.Text = year.ToString();
            lbl_monthcode.Text = month.ToString().PadLeft(2, '0');
            lbl_month.Text = new DateTime(year, month, 1).ToString("MMMM");
        }

        private void ReadScorecardMonth(out int year, out int month)
        {
            if (!int.TryParse(lbl_year.Text, out year) || !int.TryParse(lbl_monthcode.Text, out month) || month < 1 || month > 12)
            {
                year = DateTime.Now.Year;
                month = DateTime.Now.Month;
                SetScorecardMonth(year, month);
            }
        }

        private void BindScorecard()
        {
            string incharge = (txt_incharge.Text ?? "").Trim();
            string jobid = (txt_jobid.Text ?? "").Trim();
            int year;
            int month;
            ReadScorecardMonth(out year, out month);
            string constr = ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT a.JOB_InchargeWrk,
                                 MAX(a.JOB_InchargeName) AS JOB_InchargeName,
                                 SUM(CASE WHEN a.EventType IN (@LockEvent, @RelockEvent) THEN 1 ELSE 0 END) AS MissCount,
                                 SUM(CASE WHEN a.EventType = @LockEvent THEN 1 ELSE 0 END) AS FirstLockCount,
                                 SUM(CASE WHEN a.EventType = @RelockEvent THEN 1 ELSE 0 END) AS RelockCount,
                                 SUM(CASE WHEN a.EventType = @UnlockEvent THEN 1 ELSE 0 END) AS UnlockCount,
                                 SUM(CASE WHEN a.EventType = @LateEvent THEN 1 ELSE 0 END) AS LateCount
                          FROM tbl_job_approval_lock_audit a
                          INNER JOIN tbl_jobs j ON j.JOBID = a.JOBID
                          WHERE (@Incharge = '' OR a.JOB_InchargeWrk = @Incharge)
                            AND (@JOBID = '' OR a.JOBID = @JOBID)
                            AND YEAR(j.CreatedDate) = @Year
                            AND MONTH(j.CreatedDate) = @Month
                          GROUP BY a.JOB_InchargeWrk
                          ORDER BY MissCount DESC, a.JOB_InchargeWrk", conn))
                    {
                        cmd.Parameters.AddWithValue("@LockEvent", JobApprovalLock.EventWindowMissedLock);
                        cmd.Parameters.AddWithValue("@RelockEvent", JobApprovalLock.EventShieldExpiredRelock);
                        cmd.Parameters.AddWithValue("@UnlockEvent", JobApprovalLock.EventAdminUnlock);
                        cmd.Parameters.AddWithValue("@LateEvent", JobApprovalLock.EventLateApproval);
                        cmd.Parameters.AddWithValue("@Incharge", incharge);
                        cmd.Parameters.AddWithValue("@JOBID", jobid);
                        cmd.Parameters.AddWithValue("@Year", year);
                        cmd.Parameters.AddWithValue("@Month", month);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        gv_scorecard.DataSource = dt;
                        gv_scorecard.DataBind();
                    }

                    using (SqlCommand trailCmd = new SqlCommand(
                        @"SELECT TOP 300 a.EventOn, a.JOBID, j.CreatedDate AS JobDate,
                                 (SELECT MAX(b.EventOn)
                                    FROM tbl_job_approval_lock_audit b
                                   WHERE b.JOBID = a.JOBID
                                     AND b.EventType IN (@LockEvent, @RelockEvent)) AS BlockedOn,
                                 (SELECT MAX(u.EventOn)
                                    FROM tbl_job_approval_lock_audit u
                                   WHERE u.JOBID = a.JOBID
                                     AND u.EventType = @UnlockEvent) AS UnblockedOn,
                                 a.JOB_InchargeWrk, a.JOB_InchargeName, a.EventType, a.ActorWrk, a.ActorName, a.UnblockedUntil, a.Detail
                          FROM tbl_job_approval_lock_audit a
                          INNER JOIN tbl_jobs j ON j.JOBID = a.JOBID
                          WHERE (@Incharge = '' OR a.JOB_InchargeWrk = @Incharge)
                            AND (@JOBID = '' OR a.JOBID = @JOBID)
                            AND YEAR(j.CreatedDate) = @Year
                            AND MONTH(j.CreatedDate) = @Month
                          ORDER BY a.EventOn DESC, a.Id DESC", conn))
                    {
                        trailCmd.Parameters.AddWithValue("@LockEvent", JobApprovalLock.EventWindowMissedLock);
                        trailCmd.Parameters.AddWithValue("@RelockEvent", JobApprovalLock.EventShieldExpiredRelock);
                        trailCmd.Parameters.AddWithValue("@UnlockEvent", JobApprovalLock.EventAdminUnlock);
                        trailCmd.Parameters.AddWithValue("@Incharge", incharge);
                        trailCmd.Parameters.AddWithValue("@JOBID", jobid);
                        trailCmd.Parameters.AddWithValue("@Year", year);
                        trailCmd.Parameters.AddWithValue("@Month", month);
                        DataTable trail = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(trailCmd))
                        {
                            da.Fill(trail);
                        }
                        gv_trail.DataSource = trail;
                        gv_trail.DataBind();
                    }
                }
                lbl_msg.Text = "Miss counts are WINDOW_MISSED_LOCK plus SHIELD_EXPIRED_RELOCK. Month filter uses JOBID Date.";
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
