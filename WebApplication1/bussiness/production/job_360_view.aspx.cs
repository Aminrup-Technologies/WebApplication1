/* When: 2026-12-03 | Why: Post-approval attendance corrections + V2 IN/OUT parity on JOB 360 | What: Admin add/modify manpower with FindEmployeeDataforInPunch, PO skill, SafetyPass, Lunch/Calc_OT */
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class job_360_view : System.Web.UI.Page
    {
        DB_Utility_OH4Y dbcl = new DB_Utility_OH4Y();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Core Security & Session Validation
                if (Session["USERID"] == null || Session["USERNAME"] == null || Session["WORKMAN"] == null)
                {
                    Response.Redirect("~/login.aspx", false);
                    return;
                }

                // 2. NEW: Auto-Load Logic (Catches the hyperlink from the Exceptions Dashboard)
                if (Request.QueryString["jobid"] != null)
                {
                    string incomingJobId = Request.QueryString["jobid"].ToString().Trim();

                    // Populate the text box so the user sees what they are looking at
                    txt_jobid.Text = incomingJobId;

                    // Immediately fire the core data loader
                    Load360View(incomingJobId);
                }
                else
                {
                    // Only set focus to the search box if they arrived manually without a URL parameter
                    txt_jobid.Focus();
                }
            }
        }

        // =================================================================================
        // ADMIN AUTHORIZATION HELPER
        // =================================================================================
        protected bool IsAdmin()
        {
            return AuthorizationService.CanAccess(AuthorizationFeatureCodes.Job360Override);
        }

        private void ShowNotification(string title, string message, string type)
        {
            NotificationHelper.Show(this, title, message, type, NotificationHelper.EscapeMode.Full);
        }

        protected void btn_search_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_jobid.Text))
            {
                Load360View(txt_jobid.Text.Trim());
            }
            else
            {
                ShowNotification("Validation", "Please enter a JOBID to search.", "warning");
                txt_jobid.Focus();
            }
        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {
            txt_jobid.Text = "";
            MainDashboardRow.Visible = false;
            ClearJob360Logs();
        }

        private void Load360View(string jobid)
        {
            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                string query = "SELECT * FROM tbl_jobs WHERE JOBID = @JOBID";
                using (SqlCommand cmd = new SqlCommand(query, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtJob = new DataTable();
                        da.Fill(dtJob);

                        if (dtJob.Rows.Count > 0)
                        {
                            MainDashboardRow.Visible = true;
                            DataRow row = dtJob.Rows[0];

                            // 1. CORE DETAILS & BACKDATED BADGE
                            DateTime dtCreatedDate = Convert.ToDateTime(row["CreatedDate"]);
                            DateTime dtTimeStamp = Convert.ToDateTime(row["TimeStamp"]);

                            string backdatedBadge = "";
                            if (dtCreatedDate.Date < dtTimeStamp.Date)
                            {
                                backdatedBadge = $" <span class='badge bg-danger' title='System Recorded On: {dtTimeStamp.ToString("dd-MMM-yyyy hh:mm tt")}'>Backdated</span>";
                            }

                            lbl_jobdate.Text = dtCreatedDate.ToString("dd-MMM-yyyy") + backdatedBadge;
                            lbl_creator.Text = GetSafeString(row, "Creator_Name", "") + " [" + GetSafeString(row, "Creator_Workman", "") + "]";
                            lbl_worksite.Text = GetSafeString(row, "JOB_Site", "");
                            lbl_title.Text = GetSafeString(row, "JOB_Title", "");
                            lbl_shift.Text = GetSafeString(row, "JOB_Shift", "");
                            lbl_wo.Text = GetSafeString(row, "WorkOrderNo", "");
                            lbl_filecount.Text = GetSafeString(row, "FileCount", "0");
                            lbl_jobstatus.Text = GetSafeString(row, "JOB_Status", "");

                            // =========================================================
                            // EXTENDED ADMIN / FINANCIAL BINDINGS (Now Bulletproof)
                            // =========================================================
                            lbl_billingstatus.Text = GetSafeString(row, "Billing_Status", "Pending");
                            lbl_l1billing.Text = GetSafeString(row, "Level1_BillingCode", "N/A");
                            lbl_emc.Text = GetSafeString(row, "EMC_Number", "N/A");

                            string lumpSum = GetSafeString(row, "Lumpsum_Amount", "N/A");
                            lbl_lumpsum.Text = lumpSum == "N/A" ? "N/A" : "₹" + lumpSum;

                            lbl_tbtverifiedby.Text = GetSafeString(row, "TBT_VerifiedBy", "N/A");
                            lbl_originalpermit.Text = GetSafeString(row, "JOB_PermitNo_Original", "N/A");

                            // ---------------------------------------------------------
                            // NEW: GPS COORDINATES & GOOGLE MAPS GENERATOR
                            // ---------------------------------------------------------
                            string lat = GetSafeString(row, "GPS_Latitude", "");
                            string lon = GetSafeString(row, "GPS_Longitude", "");

                            if (!string.IsNullOrEmpty(lat) && !string.IsNullOrEmpty(lon) && lat != "N/A" && lon != "N/A")
                            {
                                // Generate a clickable Google Maps link pointing to the exact coordinates
                                lbl_gps.Text = $"<a href='https://www.google.com/maps/search/?api=1&query={lat},{lon}' " +
                                               $"target='_blank' class='text-primary font-weight-bold' style='text-decoration: none;' " +
                                               $"title='Click to view physical location on Google Maps'>" +
                                               $"<i class='fa fa-map-marker text-danger fa-lg mr-1'></i> {lat}, {lon}</a>";
                            }
                            else
                            {
                                lbl_gps.Text = "<span class='text-muted font-italic'><i class='fa fa-map-marker'></i> Not Captured</span>";
                            }

                            if (row.Table.Columns.Contains("UnblockedUntil") && row["UnblockedUntil"] != DBNull.Value)
                            {
                                DateTime unblockedTime = Convert.ToDateTime(row["UnblockedUntil"]);
                                if (unblockedTime > DateTime.Now)
                                    lbl_unblockeduntil.Text = unblockedTime.ToString("dd-MMM-yyyy hh:mm tt") + " <span class='badge bg-green'>Active</span>";
                                else
                                    lbl_unblockeduntil.Text = unblockedTime.ToString("dd-MMM-yyyy hh:mm tt") + " <span class='badge bg-red'>Expired</span>";
                            }
                            else
                            {
                                lbl_unblockeduntil.Text = "N/A";
                            }

                            // 2. BIND ALL GRIDS
                            LoadPermits(jobid);
                            LoadTBT(jobid);
                            LoadSOP(jobid);
                            LoadManpower(jobid);

                            // 3. EVALUATE LIFECYCLE & ACTION BAR
                            EvaluateSmartLifecycle(row, jobid, dtTimeStamp);

                            ShowNotification("Loaded", "JOB details loaded successfully.", "success");
                        }
                        else
                        {
                            MainDashboardRow.Visible = false;
                            ClearJob360Logs();
                            ShowNotification("Not Found", "JOBID not found in the database!", "info");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowNotification("Database Error", "Core Load Failed: " + ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        // =================================================================================
        // DATA GRID BINDERS
        // =================================================================================
        private void LoadPermits(string jobid)
        {
            string query = "SELECT Id, Name, UploadType, Extension, TimeStamp, Submitter_Name, Submitter_Wrk, DownloadStatus FROM tbl_jobspermit WHERE JOBID = @JOBID AND DeleteStatus=0 ORDER BY TimeStamp ASC";
            using (SqlCommand cmd = new SqlCommand(query, dbcl.Conn))
            {
                cmd.Parameters.AddWithValue("@JOBID", jobid);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable(); da.Fill(dt);
                    gvPermits.DataSource = dt; gvPermits.DataBind();
                }
            }
        }

        private void LoadTBT(string jobid)
        {
            string query = "SELECT TBT_ID, TimeStamp, TBT_SupvName, ContractEmployees, SafetySupvApprovalStatus FROM tbl_tbt WHERE Ref_JOBID = @JOBID ORDER BY TimeStamp ASC";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable(); da.Fill(dt);
                        gvTBT.DataSource = dt; gvTBT.DataBind();
                    }
                }
            }
            catch { }
        }

        private void LoadSOP(string jobid)
        {
            string query = "SELECT SOP_ID, SOPTitle, SOPTrainer, SOPDuration, SafetySupvApprovalStatus FROM tbl_sop WHERE Ref_JOBID = @JOBID ORDER BY TimeStamp ASC";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable(); da.Fill(dt);
                        gvSOP.DataSource = dt; gvSOP.DataBind();
                    }
                }
            }
            catch { }
        }

        protected void chk_ShowDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_jobid.Text))
            {
                try
                {
                    dbcl.Sqlconnection();
                    dbcl.ConnectDb();
                    LoadManpower(txt_jobid.Text.Trim());
                }
                catch (Exception ex)
                {
                    ShowNotification("Error", "Could not reload manpower: " + ex.Message, "error");
                }
                finally
                {
                    dbcl.DisconnectDb();
                }
            }
        }

        private void LoadManpower(string jobid)
        {
            string deleteFilter = chk_ShowDeleted.Checked ? "" : " AND (DeleteStatus = 0 OR DeleteStatus IS NULL)";

            string query = $@"SELECT Id, EmployeeName, EmployeeWrk, EmpDesignation, Inpunch_Time, Outpunch_Time, 
                                     TimeStamp, LastModified, WorkedHours, Calc_OT, ProvidedOT, 
                                     AttendanceStatus, AttendanceCode, DeleteStatus 
                              FROM tbl_attendance 
                              WHERE JOBID = @JOBID {deleteFilter} 
                              ORDER BY Inpunch_Time ASC";

            using (SqlCommand cmd = new SqlCommand(query, dbcl.Conn))
            {
                cmd.Parameters.AddWithValue("@JOBID", jobid);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvManpower.DataSource = dt;
                    gvManpower.DataBind();
                }
            }
        }

        protected void gvManpower_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to modify manpower on JOB 360.", "error");
                return;
            }

            // GAP 4 IMPLEMENTATION: Granular Roster Purging (Soft Delete)
            if (e.CommandName == "InvalidateWorker")
            {
                string workmanWrk = e.CommandArgument.ToString();
                string jobid = txt_jobid.Text.Trim();
                string adminUser = Session["USERNAME"] != null ? Session["USERNAME"].ToString() : "ADMIN";

                try
                {
                    dbcl.Sqlconnection();
                    dbcl.ConnectDb();
                    SqlTransaction transaction = dbcl.Conn.BeginTransaction();

                    try
                    {
                        // 1. Invalidate the worker
                        string updAtt = @"UPDATE tbl_attendance 
                                      SET DeleteStatus = 1, 
                                          AttendanceStatus = 'Invalidated', 
                                          LastModified = GETDATE(), 
                                          ModifiedByName = @Admin 
                                      WHERE JOBID = @JOBID AND EmployeeWrk = @Workman";

                        using (SqlCommand cmdAtt = new SqlCommand(updAtt, dbcl.Conn, transaction))
                        {
                            cmdAtt.Parameters.AddWithValue("@Admin", adminUser);
                            cmdAtt.Parameters.AddWithValue("@JOBID", jobid);
                            cmdAtt.Parameters.AddWithValue("@Workman", workmanWrk);
                            cmdAtt.ExecuteNonQuery();
                        }

                        // 2. Recalculate Active Manpower Headcount on Master Table
                        // Same COUNT formula as job_inpunch_v2 (AttendanceStatus='Entry'). Do not change lifecycle columns.
                        string updJob = @"UPDATE tbl_jobs 
                                      SET ManpowerCount = (SELECT COUNT(*) FROM tbl_attendance WHERE JOBID=@JOBID AND AttendanceStatus='Entry') 
                                      WHERE JOBID = @JOBID";

                        using (SqlCommand cmdJob = new SqlCommand(updJob, dbcl.Conn, transaction))
                        {
                            cmdJob.Parameters.AddWithValue("@JOBID", jobid);
                            cmdJob.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        JobWorkflowLogger.LogAction(jobid, "ADMIN 360: WORKER INVALIDATED", Session["WORKMAN"].ToString(),
                            $"Worker={workmanWrk} invalidated and removed from the active roster.");
                        ShowNotification("Worker Removed", $"Worker {workmanWrk} has been invalidated and removed from the active roster.", "success");
                        Load360View(jobid); // Full refresh to sync state
                    }
                    catch (Exception exTransaction)
                    {
                        transaction.Rollback();
                        throw new Exception("Invalidate failed and rolled back. Reason: " + exTransaction.Message);
                    }
                }
                catch (Exception ex)
                {
                    ShowNotification("Error Invalidating Worker", ex.Message, "error");
                }
                finally
                {
                    dbcl.DisconnectDb();
                }
            }
            if (e.CommandName == "EditWorker")
            {
                string attendanceId = e.CommandArgument.ToString();
                try
                {
                    dbcl.Sqlconnection();
                    dbcl.ConnectDb();
                    string qry = "SELECT Id, EmployeeName, EmployeeWrk, Inpunch_Time, Outpunch_Time, ProvidedOT, AttendanceStatus, AttendanceCode, LunchFactor FROM tbl_attendance WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", attendanceId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                hf_EditWorkerId.Value = rdr["Id"].ToString();
                                lbl_EditWorkerName.InnerText = $"{rdr["EmployeeName"]} [{rdr["EmployeeWrk"]}]";

                                // Format specifically for HTML5 datetime-local inputs (yyyy-MM-ddTHH:mm)
                                txt_EditInTime.Text = rdr["Inpunch_Time"] != DBNull.Value ? Convert.ToDateTime(rdr["Inpunch_Time"]).ToString("yyyy-MM-ddTHH:mm") : "";
                                txt_EditOutTime.Text = rdr["Outpunch_Time"] != DBNull.Value ? Convert.ToDateTime(rdr["Outpunch_Time"]).ToString("yyyy-MM-ddTHH:mm") : "";

                                txt_EditOT.Text = rdr["ProvidedOT"].ToString();

                                string lunch = rdr["LunchFactor"] == DBNull.Value || string.IsNullOrWhiteSpace(rdr["LunchFactor"].ToString())
                                    ? "No"
                                    : rdr["LunchFactor"].ToString();
                                if (ddl_EditLunch.Items.FindByValue(lunch) != null)
                                    ddl_EditLunch.SelectedValue = lunch;
                                else
                                    ddl_EditLunch.SelectedValue = "No";

                                string status = rdr["AttendanceStatus"].ToString();
                                if (ddl_EditStatus.Items.FindByValue(status) == null)
                                    ddl_EditStatus.Items.Add(new ListItem(status, status));
                                ddl_EditStatus.ClearSelection();
                                ddl_EditStatus.Items.FindByValue(status).Selected = true;

                                string code = rdr["AttendanceCode"] == DBNull.Value ? "P" : rdr["AttendanceCode"].ToString();
                                if (ddl_EditCode.Items.FindByValue(code) == null)
                                    ddl_EditCode.Items.Add(new ListItem(code, code));
                                ddl_EditCode.ClearSelection();
                                ddl_EditCode.Items.FindByValue(code).Selected = true;

                                // Trigger Modal
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowEdit", "$('#modalEditWorker').modal('show');", true);
                            }
                        }
                    }
                }
                catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
                finally { dbcl.DisconnectDb(); }
            }
        }


        protected void gvManpower_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the data
                DateTime inPunch = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "Inpunch_Time"));
                DateTime systemLog = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "TimeStamp"));

                // If system log is > 30 minutes AFTER the claimed in-punch, it's backdated
                if (systemLog > inPunch.AddMinutes(30))
                {
                    e.Row.BackColor = System.Drawing.Color.MistyRose; // Soft red highlight
                    e.Row.ToolTip = "Backdated Entry Detected!";
                }
            }
        }

        protected void btn_EditCoreDetails_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                // Pre-fill the textboxes with the current data from the screen
                txt_EditShift.Text = lbl_shift.Text;
                txt_EditTitle.Text = lbl_title.Text;

                // Trigger the modal to open via JavaScript
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowCoreEdit", "$('#modalEditCoreDetails').modal('show');", true);
            }
            catch (Exception ex)
            {
                ShowNotification("Error", "Could not open edit menu: " + ex.Message, "error");
            }
        }

        protected void btn_SaveCoreDetails_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                string qry = @"UPDATE tbl_jobs 
                       SET JOB_Shift = @Shift, 
                           JOB_Title = @Title, 
                           UpdatedOn = GETDATE(),
                           UpdatedBy = @Admin
                       WHERE JOBID = @JOBID";

                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmd.Parameters.AddWithValue("@Shift", txt_EditShift.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@Title", txt_EditTitle.Text);
                    cmd.Parameters.AddWithValue("@Admin", Session["USERNAME"].ToString());

                    cmd.ExecuteNonQuery();
                }
                string coreJobId = (txt_jobid.Text ?? "").Trim();
                JobWorkflowLogger.LogAction(coreJobId, "ADMIN 360: CORE DETAILS UPDATED", Session["WORKMAN"].ToString(),
                    $"Shift={txt_EditShift.Text.ToUpper()}, Title={txt_EditTitle.Text}.");
                ShowNotification("Success", "Core JOB details updated.", "success");
                Load360View(txt_jobid.Text);
            }
            catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }


        protected void btn_SaveWorkerEdit_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to modify manpower on JOB 360.", "error");
                return;
            }

            try
            {
                string jobid = txt_jobid.Text.Trim();
                object inTimeObj = string.IsNullOrEmpty(txt_EditInTime.Text) ? (object)DBNull.Value : Convert.ToDateTime(txt_EditInTime.Text);
                object outTimeObj = string.IsNullOrEmpty(txt_EditOutTime.Text) ? (object)DBNull.Value : Convert.ToDateTime(txt_EditOutTime.Text);

                int workedMins = 0;
                decimal workedHours = 0m;
                if (inTimeObj != DBNull.Value && outTimeObj != DBNull.Value)
                {
                    string inFmt = Convert.ToDateTime(inTimeObj).ToString("yyyy-MM-dd hh:mm:ss tt", CultureInfo.InvariantCulture);
                    string outFmt = Convert.ToDateTime(outTimeObj).ToString("yyyy-MM-dd hh:mm:ss tt", CultureInfo.InvariantCulture);
                    dbcl.FindEmployeeWorkedTime(inFmt, outFmt, ref workedMins, ref workedHours);
                }

                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                string lunch = string.IsNullOrEmpty(ddl_EditLunch.SelectedValue) ? "No" : ddl_EditLunch.SelectedValue;
                decimal providedOt = string.IsNullOrEmpty(txt_EditOT.Text) ? 0m : Convert.ToDecimal(txt_EditOT.Text);
                decimal calcOt = providedOt;

                // Recompute Calc_OT the same way OUT-Punch V2 does when both punches exist.
                if (inTimeObj != DBNull.Value && outTimeObj != DBNull.Value)
                {
                    int shiftHours = 8;
                    using (SqlCommand hrsCmd = new SqlCommand("SELECT TOP 1 ISNULL(WourkHours, 8) FROM tbl_attendance WHERE Id=@Id", dbcl.Conn))
                    {
                        hrsCmd.Parameters.AddWithValue("@Id", hf_EditWorkerId.Value);
                        object hrsObj = hrsCmd.ExecuteScalar();
                        if (hrsObj != null && hrsObj != DBNull.Value)
                            int.TryParse(hrsObj.ToString(), out shiftHours);
                    }
                    if (shiftHours <= 0) shiftHours = 8;

                    string jobRegion = "";
                    using (SqlCommand rgnCmd = new SqlCommand("SELECT TOP 1 JOB_Region FROM tbl_jobs WHERE JOBID=@JOBID", dbcl.Conn))
                    {
                        rgnCmd.Parameters.AddWithValue("@JOBID", jobid);
                        object rgnObj = rgnCmd.ExecuteScalar();
                        if (rgnObj != null && rgnObj != DBNull.Value)
                            jobRegion = rgnObj.ToString();
                    }

                    int shiftMins = shiftHours * 60;
                    if (string.Equals(jobRegion, "NINL", StringComparison.OrdinalIgnoreCase))
                        dbcl.CalculateOvertimeRev(shiftMins, workedMins, lunch, ref calcOt);
                    else
                        dbcl.CalculateOvertime(shiftMins, workedMins, lunch, ref calcOt);
                }

                string qry = @"UPDATE tbl_attendance 
                       SET Inpunch_Time = @InTime, 
                           Outpunch_Time = @OutTime, 
                           ProvidedOT = @OT, 
                           Calc_OT = @CalcOT,
                           LunchFactor = @Lunch,
                           AttendanceStatus = @Status,
                           AttendanceCode = @Code,
                           WorkedTime = @WorkedTime,
                           WorkedHours = @WorkedHours,
                           LastModified = GETDATE(),
                           ModifiedByName = @Admin,
                           ModifiedByWrk = @AdminWrk
                       WHERE Id = @Id AND JOBID = @JOBID";

                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@Id", hf_EditWorkerId.Value);
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    cmd.Parameters.AddWithValue("@InTime", inTimeObj);
                    cmd.Parameters.AddWithValue("@OutTime", outTimeObj);
                    cmd.Parameters.AddWithValue("@OT", providedOt);
                    cmd.Parameters.AddWithValue("@CalcOT", calcOt);
                    cmd.Parameters.AddWithValue("@Lunch", lunch);
                    cmd.Parameters.AddWithValue("@Status", ddl_EditStatus.SelectedValue);
                    cmd.Parameters.AddWithValue("@Code", ddl_EditCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@WorkedTime", workedMins);
                    cmd.Parameters.AddWithValue("@WorkedHours", workedHours);
                    cmd.Parameters.AddWithValue("@Admin", Session["USERNAME"].ToString());
                    cmd.Parameters.AddWithValue("@AdminWrk", Session["WORKMAN"].ToString());

                    cmd.ExecuteNonQuery();
                }

                JobWorkflowLogger.LogAction(jobid, "ADMIN 360: ATTENDANCE EDITED", Session["WORKMAN"].ToString(),
                    $"Id={hf_EditWorkerId.Value}, Status={ddl_EditStatus.SelectedValue}, Code={ddl_EditCode.SelectedValue}, Lunch={lunch}, OT={providedOt}, CalcOT={calcOt}, WorkedHrs={workedHours}.");

                ShowNotification("Worker Updated", "Attendance details updated successfully.", "success");
                Load360View(jobid);
            }
            catch (Exception ex) { ShowNotification("Update Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }

        protected void btn_AddManpower_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to add manpower on JOB 360.", "error");
                return;
            }

            ClearAddManpowerForm();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
        }

        protected void btn_LookupWorkman_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to add manpower on JOB 360.", "error");
                return;
            }

            string wrk = (txt_AddWorkman.Text ?? "").Trim();
            if (string.IsNullOrEmpty(wrk))
            {
                ShowNotification("Validation", "Enter a Workman SL to lookup.", "warning");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                return;
            }

            try
            {
                if (!dbcl.CheckEmployeeActiveStatus(wrk))
                {
                    ClearAddManpowerForm(keepWorkman: true);
                    ShowNotification("Not Found", $"No active muster data found for workman {wrk}.", "warning");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                    return;
                }

                string name = "", workhours = "", worksitename = "", worksitecode = "";
                string category = "", categorycode = "", designation = "", designationcode = "";
                string gpno = "", gpexp = "", sftyno = "", sftyexp = "", pvexp = "";

                // Same muster helper used by IN-Punch V2.
                dbcl.FindEmployeeDataforInPunch(wrk, ref name, ref workhours, ref worksitename, ref worksitecode,
                    ref category, ref categorycode, ref designation, ref designationcode,
                    ref gpno, ref gpexp, ref sftyno, ref sftyexp, ref pvexp);

                if (string.IsNullOrWhiteSpace(name))
                {
                    ClearAddManpowerForm(keepWorkman: true);
                    ShowNotification("Not Found", $"Workman {wrk} was not found in muster.", "warning");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                    return;
                }

                string poSkill = "", poSkillCode = "";
                EnsureWoSkillMatrixLoaded();
                PullPoSkill(designation, ref poSkill, ref poSkillCode);
                bool poMismatch = string.IsNullOrEmpty(poSkill) && string.IsNullOrEmpty(poSkillCode);
                if (poMismatch)
                {
                    poSkill = category;
                    poSkillCode = categorycode;
                    lbl_AddPoSkillNote.Text = "PO skill not mapped for this designation — fell back to muster category.";
                    lbl_AddPoSkillNote.CssClass = "text-warning small ml-2";
                }
                else
                {
                    lbl_AddPoSkillNote.Text = "PO skill mapped from Work Order matrix.";
                    lbl_AddPoSkillNote.CssClass = "text-muted small ml-2";
                }

                txt_AddWorkman.Text = wrk;
                txt_AddEmpName.Text = name.Trim();
                txt_AddDesignation.Text = designation;
                hf_AddDesignationDb.Value = designationcode;
                txt_AddCategory.Text = category;
                hf_AddCategoryDb.Value = categorycode;
                txt_AddPoCategory.Text = poSkill;
                hf_AddPoCategoryDb.Value = poSkillCode;
                txt_AddWorksite.Text = worksitename;
                hf_AddWorksiteCode.Value = worksitecode;
                txt_AddWorkHours.Text = string.IsNullOrWhiteSpace(workhours) ? "8" : workhours;
                txt_AddGatePass.Text = gpno;
                txt_AddSafetyPass.Text = sftyno;

                int gpDays = 0;
                FindGatePassDaysLeft(gpexp, ref gpDays);
                DateTime gpExpDt;
                if (!string.IsNullOrWhiteSpace(gpexp) && DateTime.TryParse(gpexp, out gpExpDt))
                {
                    if (gpDays < 0)
                    {
                        lbl_AddGpStatus.Text = $"Gate Pass expired ({Math.Abs(gpDays)} days ago) — {gpExpDt.ToString("dd-MMM-yyyy")}";
                        lbl_AddGpStatus.CssClass = "badge bg-danger";
                        ShowNotification("Expired", "Gate pass is expired. Review before adding.", "warning");
                    }
                    else
                    {
                        lbl_AddGpStatus.Text = $"Gate Pass active ({gpDays} days left) — {gpExpDt.ToString("dd-MMM-yyyy")}";
                        lbl_AddGpStatus.CssClass = "badge bg-success";
                    }
                }
                else
                {
                    lbl_AddGpStatus.Text = "Gate Pass expiry not available";
                    lbl_AddGpStatus.CssClass = "badge bg-secondary";
                }

                // Admin 360 path: warn if worker has open Entry elsewhere, but do NOT block (IN-Punch V2 would).
                string activeJobs = FindActiveEngagementJobIds(wrk, excludeJobId: (txt_jobid.Text ?? "").Trim());
                if (!string.IsNullOrEmpty(activeJobs))
                {
                    lbl_AddActiveEngagement.Text = $"Open Entry on: {activeJobs}. Admin add is still allowed (completed Present row); close that OUT separately if needed.";
                    lbl_AddActiveEngagement.CssClass = "text-warning small font-weight-bold";
                    ShowNotification("Active Engagement", $"Worker is Entry on {activeJobs}. Addition on this JOB is still allowed.", "warning");
                }
                else
                {
                    lbl_AddActiveEngagement.Text = "No open Entry on another JOBID.";
                    lbl_AddActiveEngagement.CssClass = "text-success small";
                }

                if (poMismatch)
                    ShowNotification("Notice", "PO Skill Mismatch detected. Muster category used as fallback.", "warning");
            }
            catch (Exception ex)
            {
                ShowNotification("Lookup Error", ex.Message, "error");
            }
            finally
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
            }
        }

        protected void btn_SaveAddManpower_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to add manpower on JOB 360.", "error");
                return;
            }

            string jobid = txt_jobid.Text.Trim();
            string wrk = (txt_AddWorkman.Text ?? "").Trim();
            string empName = (txt_AddEmpName.Text ?? "").Trim();

            if (string.IsNullOrEmpty(jobid) || string.IsNullOrEmpty(wrk) || string.IsNullOrEmpty(empName))
            {
                ShowNotification("Validation", "Lookup a valid workman before adding.", "warning");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                return;
            }

            if (string.IsNullOrEmpty(txt_AddInTime.Text) || string.IsNullOrEmpty(txt_AddOutTime.Text))
            {
                ShowNotification("Validation", "IN and OUT times are required.", "warning");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                return;
            }

            try
            {
                DateTime inTime = Convert.ToDateTime(txt_AddInTime.Text);
                DateTime outTime = Convert.ToDateTime(txt_AddOutTime.Text);
                if (outTime <= inTime)
                {
                    ShowNotification("Validation", "OUT time must be after IN time.", "warning");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                    return;
                }

                int workedMins = 0;
                decimal workedHours = 0m;
                string inFmt = inTime.ToString("yyyy-MM-dd hh:mm:ss tt", CultureInfo.InvariantCulture);
                string outFmt = outTime.ToString("yyyy-MM-dd hh:mm:ss tt", CultureInfo.InvariantCulture);
                dbcl.FindEmployeeWorkedTime(inFmt, outFmt, ref workedMins, ref workedHours);

                decimal providedOt = string.IsNullOrEmpty(txt_AddOT.Text) ? 0m : Convert.ToDecimal(txt_AddOT.Text);
                int shiftHours = 8;
                int.TryParse(txt_AddWorkHours.Text, out shiftHours);
                if (shiftHours <= 0) shiftHours = 8;

                string lunch = string.IsNullOrEmpty(ddl_AddLunch.SelectedValue) ? "No" : ddl_AddLunch.SelectedValue;
                string poCategory = string.IsNullOrWhiteSpace(txt_AddPoCategory.Text) ? txt_AddCategory.Text : txt_AddPoCategory.Text;
                string poCategoryCode = string.IsNullOrWhiteSpace(hf_AddPoCategoryDb.Value) ? hf_AddCategoryDb.Value : hf_AddPoCategoryDb.Value;
                string worksiteName = string.IsNullOrWhiteSpace(txt_AddWorksite.Text) ? "" : txt_AddWorksite.Text.Trim();
                string worksiteCode = string.IsNullOrWhiteSpace(hf_AddWorksiteCode.Value) ? "" : hf_AddWorksiteCode.Value.Trim();

                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                // Prevent duplicate active rows for same worker on this JOB only.
                // Open Entry on a *different* JOBID is intentionally NOT a blocker here (admin correction path).
                using (SqlCommand dup = new SqlCommand(@"SELECT COUNT(1) FROM tbl_attendance
                                                         WHERE JOBID=@JOBID AND EmployeeWrk=@Wrk
                                                           AND ISNULL(DeleteStatus,0)=0", dbcl.Conn))
                {
                    dup.Parameters.AddWithValue("@JOBID", jobid);
                    dup.Parameters.AddWithValue("@Wrk", wrk);
                    if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                    {
                        ShowNotification("Duplicate", $"Worker {wrk} already exists on this JOB. Edit the existing row instead.", "warning");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
                        return;
                    }
                }

                string activeElsewhere = FindActiveEngagementJobIds(wrk, excludeJobId: jobid);

                DataRow job;
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 1 * FROM tbl_jobs WHERE JOBID=@JOBID", dbcl.Conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@JOBID", jobid);
                    DataTable dtJob = new DataTable();
                    da.Fill(dtJob);
                    if (dtJob.Rows.Count == 0)
                    {
                        ShowNotification("Error", "JOB header not found.", "error");
                        return;
                    }
                    job = dtJob.Rows[0];
                }

                string jobRegion = GetSafeString(job, "JOB_Region", "");
                decimal calcOt = 0m;
                int shiftMins = shiftHours * 60;
                if (string.Equals(jobRegion, "NINL", StringComparison.OrdinalIgnoreCase))
                    dbcl.CalculateOvertimeRev(shiftMins, workedMins, lunch, ref calcOt);
                else
                    dbcl.CalculateOvertime(shiftMins, workedMins, lunch, ref calcOt);

                string approval = GetSafeString(job, "Incharge_Approval", "Pending");
                bool isApproved = string.Equals(approval, "Approved", StringComparison.OrdinalIgnoreCase);

                using (SqlCommand cmd = new SqlCommand("SP_Insert_EmployeeAttendance", dbcl.Conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CreatedDate", Convert.ToDateTime(job["CreatedDate"]));
                    cmd.Parameters.AddWithValue("@Creator_Name", GetSafeString(job, "Creator_Name", ""));
                    cmd.Parameters.AddWithValue("@Creator_Workman", GetSafeString(job, "Creator_Workman", ""));
                    cmd.Parameters.AddWithValue("@Creator_Region", GetSafeString(job, "Creator_Region", ""));
                    cmd.Parameters.AddWithValue("@Creator_Company", GetSafeString(job, "Creator_Company", ""));
                    cmd.Parameters.AddWithValue("@Creator_SiteName", GetSafeString(job, "Creator_Site", ""));
                    cmd.Parameters.AddWithValue("@Creator_SiteCode", GetSafeString(job, "Creator_SiteCode", ""));
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    cmd.Parameters.AddWithValue("@WorkOrderNo", GetSafeString(job, "WorkOrderNo", ""));
                    cmd.Parameters.AddWithValue("@PermitNo", GetSafeString(job, "JOB_PermitNo", "N/A"));
                    cmd.Parameters.AddWithValue("@JOB_Region", jobRegion);
                    cmd.Parameters.AddWithValue("@JOB_Company", GetSafeString(job, "JOB_Company", ""));
                    cmd.Parameters.AddWithValue("@JOB_SiteName", GetSafeString(job, "JOB_Site", ""));
                    cmd.Parameters.AddWithValue("@JOB_SiteCode", GetSafeString(job, "JOB_SiteCode", ""));
                    cmd.Parameters.AddWithValue("@JOB_InchargeWrk", GetSafeString(job, "JOB_InchargeWrk", ""));
                    cmd.Parameters.AddWithValue("@JOB_InchargeName", GetSafeString(job, "JOB_InchargeName", ""));
                    cmd.Parameters.AddWithValue("@JOB_Dept", GetSafeString(job, "JOB_Dept", ""));
                    cmd.Parameters.AddWithValue("@JOB_Location", GetSafeString(job, "JOB_Location", ""));
                    cmd.Parameters.AddWithValue("@SiteIncharge_Approval", isApproved ? "Approved" : approval);
                    cmd.Parameters.AddWithValue("@SubmitterName", Session["USERNAME"].ToString());
                    cmd.Parameters.AddWithValue("@SubmitterWrk", Session["WORKMAN"].ToString());
                    cmd.Parameters.AddWithValue("@SubmitterStatus", "Exit");
                    cmd.Parameters.AddWithValue("@EmployeeName", empName);
                    cmd.Parameters.AddWithValue("@EmployeeWrk", wrk);
                    cmd.Parameters.AddWithValue("@EmpCategory", txt_AddCategory.Text);
                    cmd.Parameters.AddWithValue("@Category_DB", hf_AddCategoryDb.Value);
                    cmd.Parameters.AddWithValue("@PO_SkillCategory", poCategory);
                    cmd.Parameters.AddWithValue("@PO_SkillCategoryCode", poCategoryCode);
                    cmd.Parameters.AddWithValue("@EmpDesignation", txt_AddDesignation.Text);
                    cmd.Parameters.AddWithValue("@Designation_DB", hf_AddDesignationDb.Value);
                    cmd.Parameters.AddWithValue("@GatePassNo", string.IsNullOrEmpty(txt_AddGatePass.Text) ? (object)DBNull.Value : txt_AddGatePass.Text);
                    cmd.Parameters.AddWithValue("@Employee_Worksite", string.IsNullOrEmpty(worksiteName) ? GetSafeString(job, "JOB_Site", "") : worksiteName);
                    cmd.Parameters.AddWithValue("@Employee_WorksiteCode", string.IsNullOrEmpty(worksiteCode) ? GetSafeString(job, "JOB_SiteCode", "") : worksiteCode);
                    cmd.Parameters.AddWithValue("@WourkHours", shiftHours);
                    cmd.Parameters.AddWithValue("@Inpunch_Time", inTime);
                    cmd.Parameters.AddWithValue("@AttendanceStatus", "Present");
                    cmd.Parameters.AddWithValue("@AttendanceCode", ddl_AddCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@Outpunch_Time", outTime);
                    cmd.Parameters.AddWithValue("@WorkedTime", workedMins);
                    cmd.Parameters.AddWithValue("@WorkedHours", workedHours);
                    cmd.Parameters.AddWithValue("@LunchFactor", lunch);
                    cmd.Parameters.AddWithValue("@Calc_OT", calcOt);
                    cmd.Parameters.AddWithValue("@ProvidedOT", providedOt);
                    cmd.Parameters.AddWithValue("@LastModified", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Approval_Date", isApproved ? (object)DateTime.Now : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                // SP_Insert_EmployeeAttendance has no SafetyPassNo param — mirror V2 by post-updating the column.
                if (!string.IsNullOrWhiteSpace(txt_AddSafetyPass.Text))
                {
                    using (SqlCommand sfty = new SqlCommand(@"UPDATE tbl_attendance
                                                              SET SafetyPassNo = @SafetyPassNo,
                                                                  ModifiedByName = @Admin,
                                                                  ModifiedByWrk = @AdminWrk,
                                                                  LastModified = GETDATE()
                                                              WHERE JOBID = @JOBID AND EmployeeWrk = @Wrk
                                                                AND ISNULL(DeleteStatus,0)=0", dbcl.Conn))
                    {
                        sfty.Parameters.AddWithValue("@SafetyPassNo", txt_AddSafetyPass.Text.Trim());
                        sfty.Parameters.AddWithValue("@JOBID", jobid);
                        sfty.Parameters.AddWithValue("@Wrk", wrk);
                        sfty.Parameters.AddWithValue("@Admin", Session["USERNAME"].ToString());
                        sfty.Parameters.AddWithValue("@AdminWrk", Session["WORKMAN"].ToString());
                        sfty.ExecuteNonQuery();
                    }
                }

                using (SqlCommand updCount = new SqlCommand(@"UPDATE tbl_jobs
                                                              SET ManpowerCount = (SELECT COUNT(1) FROM tbl_attendance WHERE JOBID=@JOBID AND ISNULL(DeleteStatus,0)=0)
                                                              WHERE JOBID=@JOBID", dbcl.Conn))
                {
                    updCount.Parameters.AddWithValue("@JOBID", jobid);
                    updCount.ExecuteNonQuery();
                }

                string engagementNote = string.IsNullOrEmpty(activeElsewhere)
                    ? "No open Entry elsewhere."
                    : $"Open Entry elsewhere ignored (allowed): {activeElsewhere}.";

                JobWorkflowLogger.LogAction(jobid, "ADMIN 360: ATTENDANCE ADDED", Session["WORKMAN"].ToString(),
                    $"Worker={wrk} ({empName}), Code={ddl_AddCode.SelectedValue}, Lunch={lunch}, In={inFmt}, Out={outFmt}, ProvidedOT={providedOt}, CalcOT={calcOt}, PO={poCategory}, SafetyPass={txt_AddSafetyPass.Text}. {engagementNote}");

                string successMsg = $"{empName} [{wrk}] added to the JOB roster.";
                if (!string.IsNullOrEmpty(activeElsewhere))
                    successMsg += $" Note: still Entry on {activeElsewhere}.";

                ShowNotification("Manpower Added", successMsg, "success");
                ClearAddManpowerForm();
                Load360View(jobid);
            }
            catch (Exception ex)
            {
                ShowNotification("Add Error", ex.Message, "error");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAddManpower", "$('#modalAddManpower').modal('show');", true);
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        private void ClearAddManpowerForm(bool keepWorkman = false)
        {
            if (!keepWorkman)
                txt_AddWorkman.Text = "";
            txt_AddEmpName.Text = "";
            txt_AddDesignation.Text = "";
            hf_AddDesignationDb.Value = "";
            txt_AddCategory.Text = "";
            hf_AddCategoryDb.Value = "";
            txt_AddPoCategory.Text = "";
            hf_AddPoCategoryDb.Value = "";
            txt_AddWorksite.Text = "";
            hf_AddWorksiteCode.Value = "";
            txt_AddWorkHours.Text = "8";
            txt_AddGatePass.Text = "";
            txt_AddSafetyPass.Text = "";
            lbl_AddGpStatus.Text = "";
            lbl_AddGpStatus.CssClass = "badge bg-secondary";
            lbl_AddPoSkillNote.Text = "";
            lbl_AddActiveEngagement.Text = "";
            lbl_AddActiveEngagement.CssClass = "text-info small";
            txt_AddInTime.Text = "";
            txt_AddOutTime.Text = "";
            txt_AddOT.Text = "0";
            if (ddl_AddLunch.Items.FindByValue("No") != null)
                ddl_AddLunch.SelectedValue = "No";
            if (ddl_AddCode.Items.FindByValue("P") != null)
                ddl_AddCode.SelectedValue = "P";
        }

        private void EnsureWoSkillMatrixLoaded()
        {
            if (ViewState["dt1"] != null)
                return;

            string jobid = (txt_jobid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(jobid))
                return;

            string region = "", company = "", workOrder = "";
            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 JOB_Region, JOB_Company, WorkOrderNo FROM tbl_jobs WHERE JOBID=@JOBID", dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            region = rdr["JOB_Region"] == DBNull.Value ? "" : rdr["JOB_Region"].ToString();
                            company = rdr["JOB_Company"] == DBNull.Value ? "" : rdr["JOB_Company"].ToString();
                            workOrder = rdr["WorkOrderNo"] == DBNull.Value ? "" : rdr["WorkOrderNo"].ToString();
                        }
                    }
                }
            }
            finally
            {
                dbcl.DisconnectDb();
            }

            if (string.IsNullOrWhiteSpace(region) || string.IsNullOrWhiteSpace(company) || string.IsNullOrWhiteSpace(workOrder))
            {
                ViewState["dt1"] = new DataTable();
                return;
            }

            string cmdString = "Select Designation_Type, Designation_DB, WO_Category_Type, WO_Category_Code from tlb_WO_SkillCategory where Work_Region_Code=@rgn and Company_Code=@comp and WO_Number=@wo order by Id";
            SqlParameter[] p = {
                new SqlParameter("@rgn", region),
                new SqlParameter("@comp", company),
                new SqlParameter("@wo", workOrder)
            };
            ViewState["dt1"] = dbcl.SPreturn_dt(cmdString, p);
        }

        private void PullPoSkill(string designation, ref string poSkill, ref string poSkillCode)
        {
            poSkill = "";
            poSkillCode = "";
            DataTable dtSkills = ViewState["dt1"] as DataTable;
            if (dtSkills == null || string.IsNullOrWhiteSpace(designation))
                return;

            foreach (DataRow row in dtSkills.Rows)
            {
                if (string.Equals(designation, row["Designation_Type"].ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    poSkill = row["WO_Category_Type"].ToString();
                    poSkillCode = row["WO_Category_Code"].ToString();
                    break;
                }
            }
        }

        private void FindGatePassDaysLeft(string expiryDate, ref int days)
        {
            days = 0;
            DateTime expDate;
            if (DateTime.TryParse(expiryDate, out expDate))
                days = expDate.Subtract(DateTime.Now).Days;
        }

        /// <summary>
        /// Returns comma-separated JOBIDs where the worker still has AttendanceStatus='Entry' and no Outpunch.
        /// Used only for advisory messaging — JOB 360 admin add does not block on this.
        /// </summary>
        private string FindActiveEngagementJobIds(string workman, string excludeJobId = null)
        {
            if (string.IsNullOrWhiteSpace(workman))
                return "";

            var jobs = new System.Collections.Generic.List<string>();
            bool openedHere = false;
            try
            {
                if (dbcl.Conn == null || dbcl.Conn.State != ConnectionState.Open)
                {
                    dbcl.Sqlconnection();
                    dbcl.ConnectDb();
                    openedHere = true;
                }

                string qry = @"SELECT DISTINCT JOBID
                               FROM tbl_attendance
                               WHERE EmployeeWrk = @Wrk
                                 AND AttendanceStatus = 'Entry'
                                 AND Outpunch_Time IS NULL
                                 AND (DeleteStatus = 0 OR DeleteStatus IS NULL)";
                if (!string.IsNullOrWhiteSpace(excludeJobId))
                    qry += " AND JOBID <> @ExcludeJobId";

                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@Wrk", workman);
                    if (!string.IsNullOrWhiteSpace(excludeJobId))
                        cmd.Parameters.AddWithValue("@ExcludeJobId", excludeJobId);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                            jobs.Add(rdr["JOBID"].ToString());
                    }
                }
            }
            catch
            {
                // Advisory only — never fail the add path because engagement lookup failed.
            }
            finally
            {
                if (openedHere)
                    dbcl.DisconnectDb();
            }

            return jobs.Count == 0 ? "" : string.Join(", ", jobs);
        }

        protected void gvPermits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DownloadDoc")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    string jobid = (txt_jobid.Text ?? "").Trim();
                    string fileName = "";
                    if (string.IsNullOrEmpty(jobid)) return;

                    dbcl.Sqlconnection(); dbcl.ConnectDb();
                    using (SqlCommand cmd = new SqlCommand("SELECT Name FROM tbl_jobspermit WHERE Id=@Id AND JOBID=@JOBID", dbcl.Conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@JOBID", jobid);
                        fileName = cmd.ExecuteScalar()?.ToString();
                    }

                    using (SqlCommand cmdUpd = new SqlCommand("UPDATE tbl_jobspermit SET DownloadStatus=1 WHERE Id=@Id AND JOBID=@JOBID", dbcl.Conn))
                    {
                        cmdUpd.Parameters.AddWithValue("@Id", id);
                        cmdUpd.Parameters.AddWithValue("@JOBID", jobid);
                        cmdUpd.ExecuteNonQuery();
                    }
                    dbcl.DisconnectDb();

                    string actorWrk = Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "";
                    JobWorkflowLogger.LogAction(jobid, "ADMIN 360: PERMIT DOWNLOADED", actorWrk,
                        $"Permit Id={id}, File={fileName}.");

                    if (!string.IsNullOrEmpty(fileName))
                    {
                        Response.Clear();
                        Response.ContentType = "application/octet-stream";
                        Response.AppendHeader("content-disposition", "attachment; filename=" + fileName);
                        Response.TransmitFile(Path.Combine(Server.MapPath("~/erp_images/Permits/"), fileName));
                        Response.End();
                    }
                }
                catch (Exception ex) { ShowNotification("Download Error", ex.Message, "error"); }
            }
        }
        private string GetSafeString(DataRow row, string colName, string defaultVal = "N/A")
        {
            try
            {
                if (row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value)
                {
                    string val = row[colName].ToString().Trim();
                    return string.IsNullOrEmpty(val) ? defaultVal : val;
                }
            }
            catch { }
            return defaultVal;
        }

        // =================================================================================
        // DATA-RICH PIPELINE EVALUATION ENGINE (Bulletproofed)
        // =================================================================================
        private void EvaluateSmartLifecycle(DataRow row, string jobid, DateTime dtMasterJobSysCreation)
        {
            // 1. Reset Stepper Classes First
            step1.Attributes["class"] = "stepper-item"; step2.Attributes["class"] = "stepper-item";
            step3.Attributes["class"] = "stepper-item"; step4.Attributes["class"] = "stepper-item";
            step5.Attributes["class"] = "stepper-item"; step6.Attributes["class"] = "stepper-item";

            lit_step1_details.Text = lit_step2_details.Text = lit_step3_details.Text = "";
            lit_step4_details.Text = lit_step5_details.Text = lit_step6_details.Text = "";
            divBottleneck.Attributes["class"] = "alert alert-warning text-dark font-weight-bold";

            try
            {
                ClearAuditTimeline();

                // 2. Extract Master Row Data Safely
                string permitUploadReq = GetSafeString(row, "PermitUpload", "No");
                string csmReq = GetSafeString(row, "CSM_Documents", "No");
                string entryExitStatus = GetSafeString(row, "EntryExit", "Created");
                string inchargeApproval = GetSafeString(row, "Incharge_Approval", "Pending");
                string finalUpldStatus = GetSafeString(row, "FinalUpldStatus", "No");

                int fileCount = row.Table.Columns.Contains("FileCount") && row["FileCount"] != DBNull.Value ? Convert.ToInt32(row["FileCount"]) : 0;
                int tbtCount = row.Table.Columns.Contains("TBT_Count") && row["TBT_Count"] != DBNull.Value ? Convert.ToInt32(row["TBT_Count"]) : 0;
                int sopCount = row.Table.Columns.Contains("SOP_Count") && row["SOP_Count"] != DBNull.Value ? Convert.ToInt32(row["SOP_Count"]) : 0;

                string creatorName = GetSafeString(row, "Creator_Name", "Unknown");
                string creatorWrk = GetSafeString(row, "Creator_Workman", "Unknown");
                string inchargeName = GetSafeString(row, "JOB_InchargeName", "Unknown");
                string inchargeWrk = GetSafeString(row, "JOB_InchargeWrk", "Unknown");

                // 3. Extract Timestamps
                DateTime? dtPermit = row.Table.Columns.Contains("PermitUploadDate") ? ParseDateSafe(row["PermitUploadDate"]) : null;
                DateTime? dtApproval = row.Table.Columns.Contains("Incharge_ApprovalDate") ? ParseDateSafe(row["Incharge_ApprovalDate"]) : null;

                DateTime? dtFirstInPunchLogic = null;
                DateTime? dtFirstInPunchSys = null;
                DateTime? dtLastOutPunchUpdated = null;
                int actualWorkerCount = 0;
                decimal totalOT = 0;

                // 4. Aggregated Attendance Data
                string attQuery = @"SELECT MIN(Inpunch_Time), MIN(TimeStamp), MAX(LastModified), COUNT(Id), SUM(ISNULL(ProvidedOT,0)) 
                            FROM tbl_attendance 
                            WHERE JOBID=@JOBID AND (DeleteStatus = 0 OR DeleteStatus IS NULL)";
                using (SqlCommand cmd = new SqlCommand(attQuery, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read() && rdr[3] != DBNull.Value && Convert.ToInt32(rdr[3]) > 0)
                        {
                            dtFirstInPunchLogic = ParseDateSafe(rdr[0]);
                            dtFirstInPunchSys = ParseDateSafe(rdr[1]);
                            dtLastOutPunchUpdated = ParseDateSafe(rdr[2]);
                            actualWorkerCount = Convert.ToInt32(rdr[3]);
                            totalOT = rdr[4] != DBNull.Value ? Convert.ToDecimal(rdr[4]) : 0;
                        }
                    }
                }

                int currentStep = 1;

                // --- STEP 1: CREATE ---
                step1.Attributes["class"] = "stepper-item completed";
                lit_step1_details.Text = $"<div class='step-details'>" +
                                         $"<strong>By:</strong> {creatorName} [{creatorWrk}]<br/>" +
                                         $"<strong>System Log:</strong> {FormatDate(dtMasterJobSysCreation)}<br/>" +
                                         $"<strong>Type:</strong> {GetSafeString(row, "Workorder_Type")} | {GetSafeString(row, "BillingType")}" +
                                         $"</div>";
                currentStep = 2;

                // --- STEP 2: PERMIT UPLOAD ---
                if (permitUploadReq != "Yes" && permitUploadReq != "Bypassed")
                {
                    step2.Attributes["class"] = "stepper-item skipped";
                    lit_step2_details.Text = "<div class='step-details text-muted'><em>Skipped (Not Req.)</em></div>";
                    currentStep = 3;
                }
                else
                {
                    if (fileCount > 0 || finalUpldStatus == "Yes")
                    {
                        step2.Attributes["class"] = "stepper-item completed";
                        string byPassNotice = permitUploadReq == "Bypassed" ? "<span class='text-danger font-weight-bold'>[Bypassed]</span>" : $"<strong>Files:</strong> {fileCount} ({GetSafeString(row, "UploadType", "Doc")})";

                        lit_step2_details.Text = $"<div class='step-details'>" +
                                                 $"{byPassNotice}<br/>" +
                                                 $"<strong>System Log:</strong> {FormatDate(dtPermit)}<br/>" +
                                                 $"{GetTATBadge(dtMasterJobSysCreation, dtPermit, "TAT")}" +
                                                 $"</div>";
                        currentStep = 3;
                    }
                    else
                    {
                        step2.Attributes["class"] = "stepper-item active";
                        lbl_bottleneck.Text = $"Awaiting Safety Permit Upload by Creator: {creatorName}";
                    }
                }

                // --- STEP 3: IN-PUNCH ---
                if (currentStep == 3)
                {
                    if (actualWorkerCount > 0)
                    {
                        step3.Attributes["class"] = "stepper-item completed";

                        string timeNotice = "";
                        if (dtFirstInPunchLogic.HasValue && dtFirstInPunchSys.HasValue && (dtFirstInPunchSys.Value - dtFirstInPunchLogic.Value).TotalHours > 12)
                        {
                            timeNotice = $"<br/><span class='text-danger' style='font-size:10px;'><i class='fa fa-warning'></i> Backdated Entry</span>";
                        }

                        lit_step3_details.Text = $"<div class='step-details'>" +
                                                 $"<strong>Headcount:</strong> {actualWorkerCount} Workers<br/>" +
                                                 $"<strong>First IN:</strong> {FormatDate(dtFirstInPunchLogic)}{timeNotice}<br/>" +
                                                 $"{GetTATBadge(dtPermit ?? dtMasterJobSysCreation, dtFirstInPunchSys, "Delay")}" +
                                                 $"</div>";
                        currentStep = 4;
                    }
                    else
                    {
                        step3.Attributes["class"] = "stepper-item active";
                        if (GetSafeString(row, "JOB_Status") == "In-Punch Done" || entryExitStatus == "Entry")
                        {
                            divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                            lbl_bottleneck.Text = "EMPTY SHIFT DETECTED: Supervisor opened the shift but scanned 0 workers. Admin must IN-Punch manpower or Cancel the job.";
                        }
                        else
                        {
                            lbl_bottleneck.Text = $"Job is active. Ready for Manpower IN-Punch scanning.";
                        }
                    }
                }

                // --- STEP 4: SITE DOCS (CSM) ---
                if (currentStep == 4)
                {
                    if (csmReq != "Yes")
                    {
                        step4.Attributes["class"] = "stepper-item skipped";
                        lit_step4_details.Text = "<div class='step-details text-muted'><em>Skipped (Not Req.)</em></div>";
                        currentStep = 5;
                    }
                    else
                    {
                        if (tbtCount > 0 || sopCount > 0)
                        {
                            step4.Attributes["class"] = "stepper-item completed";
                            lit_step4_details.Text = $"<div class='step-details'>" +
                                                     $"<strong>TBT:</strong> {GetSafeString(row, "TBTID")}<br/>" +
                                                     $"<strong>SOP:</strong> {GetSafeString(row, "SOPID")}<br/>" +
                                                     $"<strong>Verified:</strong> {GetSafeString(row, "TBT_VerifiedBy")}" +
                                                     $"</div>";
                            currentStep = 5;
                        }
                        else
                        {
                            step4.Attributes["class"] = "stepper-item active";
                            lbl_bottleneck.Text = $"Awaiting mandatory Site Documents (TBT / SOP).";
                        }
                    }
                }

                // --- STEP 5: OUT-PUNCH ---
                if (currentStep == 5)
                {
                    if (entryExitStatus == "Exit" || dtLastOutPunchUpdated.HasValue)
                    {
                        step5.Attributes["class"] = "stepper-item completed";
                        DateTime? validOutTime = dtLastOutPunchUpdated ?? dtFirstInPunchSys;
                        lit_step5_details.Text = $"<div class='step-details'>" +
                                                 $"<strong>System Log:</strong> {FormatDate(validOutTime)}<br/>" +
                                                 $"<strong>Total OT Logged:</strong> {totalOT} Hrs<br/>" +
                                                 $"{GetTATBadge(dtFirstInPunchSys, validOutTime, "Shift Duration")}" +
                                                 $"</div>";
                        currentStep = 6;
                    }
                    else
                    {
                        step5.Attributes["class"] = "stepper-item active";
                        lbl_bottleneck.Text = "Job is actively running. Awaiting Shift Completion and OUT-Punch.";
                    }
                }

                // --- STEP 6: FINAL APPROVAL ---
                if (currentStep == 6)
                {
                    if (inchargeApproval == "Approved")
                    {
                        step6.Attributes["class"] = "stepper-item completed";
                        lit_step6_details.Text = $"<div class='step-details'>" +
                                                 $"<strong>By:</strong> {inchargeName} [{inchargeWrk}]<br/>" +
                                                 $"<strong>Approved On:</strong> {FormatDate(dtApproval)}<br/>" +
                                                 $"{GetTATBadge(dtLastOutPunchUpdated ?? dtFirstInPunchSys, dtApproval, "Approval TAT")}" +
                                                 $"</div>";
                        divBottleneck.Attributes["class"] = "alert alert-success text-dark font-weight-bold";
                        lbl_bottleneck.Text = $"Job Lifecycle Completed. Ready for Billing (Level 1 Code: {GetSafeString(row, "Level1_BillingCode")}).";
                    }
                    else if (inchargeApproval == "Rejected" || inchargeApproval == "Returned")
                    {
                        step6.Attributes["class"] = "stepper-item failed";
                        divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                        lbl_bottleneck.Text = $"Job was {inchargeApproval.ToUpper()} by Final Approver: {inchargeName}. Reason: {GetSafeString(row, "Incharge_Remarks")}";

                        lit_step6_details.Text = $"<div class='step-details text-danger'>" +
                                                 $"<strong>Status:</strong> {inchargeApproval}<br/>" +
                                                 $"<strong>By:</strong> {inchargeName}" +
                                                 $"</div>";
                    }
                    else
                    {
                        step6.Attributes["class"] = "stepper-item active";
                        lbl_bottleneck.Text = $"Awaiting Final Approval & Verification from: {inchargeName}";

                        lit_step6_details.Text = $"<div class='step-details text-muted'>" +
                                                 $"<strong>Pending:</strong> {inchargeName}" +
                                                 $"</div>";
                    }
                }

                // =========================================================
                // PIPELINE ABORT OVERRIDE (For Deleted/Cancelled Jobs)
                // =========================================================
                bool isDeleted = row.Table.Columns.Contains("DeleteStatus") && row["DeleteStatus"] != DBNull.Value && (row["DeleteStatus"].ToString() == "1" || row["DeleteStatus"].ToString().ToLower() == "true");
                string jobidStatus = GetSafeString(row, "JOBID_Status");

                if (isDeleted || jobidStatus == "Deleted" || jobidStatus == "Cancelled")
                {
                    if (currentStep == 2) step2.Attributes["class"] = "stepper-item failed";
                    else if (currentStep == 3) step3.Attributes["class"] = "stepper-item failed";
                    else if (currentStep == 4) step4.Attributes["class"] = "stepper-item failed";
                    else if (currentStep == 5) step5.Attributes["class"] = "stepper-item failed";
                    else if (currentStep == 6) step6.Attributes["class"] = "stepper-item failed";

                    divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                    lbl_bottleneck.Text = $"<i class='fa fa-ban'></i> PIPELINE ABORTED: This JOB was {jobidStatus.ToUpper()} on {FormatDate(ParseDateSafe(GetSafeString(row, "DeleteOn")))} by {GetSafeString(row, "DeletedBy")}.";
                }
                else if (row.Table.Columns.Contains("IsBlocked") && row["IsBlocked"] != DBNull.Value && Convert.ToBoolean(row["IsBlocked"]))
                {
                    divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                    lbl_bottleneck.Text = "SYSTEM ALERT: This JOBID has been administratively BLOCKED due to 72-Hour timeout.";
                }

                bool isBlocked = row.Table.Columns.Contains("IsBlocked") && row["IsBlocked"] != DBNull.Value && Convert.ToBoolean(row["IsBlocked"]);
                ActionBarRow.Visible = true;
                BindAuditTimeline(row, dtMasterJobSysCreation, dtFirstInPunchLogic, dtPermit, dtLastOutPunchUpdated, dtApproval);
                BindJob360Logs(jobid);
                EvaluateActionMatrix(row, currentStep, isBlocked, dtFirstInPunchLogic, ParseDateSafe(row["CreatedDate"]), actualWorkerCount);
            }
            catch (Exception ex)
            {
                // THIS CATCHES THE SILENT CRASH AND PRINTS IT IN THE YELLOW BOX!
                divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                lbl_bottleneck.Text = "PIPELINE RENDER ERROR: " + ex.Message;
            }
        }

        private void EvaluateActionMatrix(DataRow row, int pipelineStep, bool isBlocked, DateTime? dtFirstInPunchLogic, DateTime? dtCreatedDate, int actualWorkerCount)
        {
            ResetActionButtonVisibility();
            ApplyAdminConsoleVisibility();

            divBottleneck.Attributes["class"] = "d-none";
            lbl_bottleneck.Text = "";

            string approvalStatus = row["Incharge_Approval"].ToString();
            string entryExitStatus = row["EntryExit"].ToString();
            string masterCode = row["MasterStatusCode"].ToString();
            string jobStatus = row["JOBID_Status"].ToString();

            bool isDeleted = row["DeleteStatus"] != DBNull.Value &&
                             (row["DeleteStatus"].ToString() == "1" || row["DeleteStatus"].ToString().ToLower() == "true");

            if (isDeleted || jobStatus == "Deleted" || jobStatus == "Cancelled")
            {
                divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                lbl_bottleneck.Text = $"<i class='fa fa-ban'></i> ARCHIVED/VOID RECORD: This JOB was DELETED/CANCELLED. No further actions allowed.";
                ActionBarRow.Visible = false;
                if (btn_AddManpower != null)
                    btn_AddManpower.Visible = false;
                return;
            }

            ApplyAdminOverrideVisibility(approvalStatus, masterCode, actualWorkerCount);

            bool isWithin3Days = dtCreatedDate.HasValue && dtCreatedDate.Value.Date >= DateTime.Now.AddDays(-3).Date;
            DateTime? graceExpiry = row["UnblockedUntil"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["UnblockedUntil"]) : null;
            bool isGraceActive = graceExpiry.HasValue && DateTime.Now < graceExpiry.Value;
            bool windowOpen = isWithin3Days || isGraceActive;

            ApplyUnblockVisibility(isBlocked, jobStatus, entryExitStatus, approvalStatus, row);

            if (windowOpen)
            {
                if (isGraceActive)
                {
                    divBottleneck.Attributes["class"] = "alert alert-warning text-dark font-weight-bold";
                    lbl_bottleneck.Text = $"<i class='fa fa-clock-o'></i> GRACE PERIOD ACTIVE: Job unblocked until {graceExpiry.Value:dd-MMM HH:mm}";
                }

                ApplySupervisorHopVisibility(row, pipelineStep, entryExitStatus, actualWorkerCount);
                ApplyInWindowForceOutVisibility(entryExitStatus, dtFirstInPunchLogic, dtCreatedDate);
            }
            else
            {
                divBottleneck.Attributes["class"] = "alert alert-danger text-white font-weight-bold";
                lbl_bottleneck.Text = "SYSTEM LOCKOUT: Job is older than 3 days. Standard processing is disabled.";
                if (IsAdmin())
                    lbl_bottleneck.Text += " Admin / Office Staff can still add manpower from the Manpower tab.";
                ApplyLockoutForceOutVisibility(entryExitStatus, dtFirstInPunchLogic);
            }

            ApplyResubmitVisibility(approvalStatus);
            ApplyPrePunchOverrideVisibility(dtFirstInPunchLogic, windowOpen);

            ActionBarRow.Visible = btn_Act_UploadPermit.Visible
                || btn_Act_InPunch.Visible
                || btn_Act_AddDocs.Visible
                || btn_Act_OutPunch.Visible;
        }

        private void ResetActionButtonVisibility()
        {
            btn_Act_UploadPermit.Visible = false;
            btn_Act_InPunch.Visible = false;
            btn_Act_AddDocs.Visible = false;
            btn_Act_OutPunch.Visible = false;
            btn_Act_Unblock.Visible = false;
            btn_Act_Resubmit.Visible = false;
            btn_Act_ForceOut.Visible = false;
            btn_Act_SwapDate.Visible = false;
            btn_Act_Delete.Visible = false;
            btn_Act_ForcePermitBypass.Visible = false;
            btn_Act_ResetToCreated.Visible = false;
            btn_Act_CancelShift.Visible = false;
            btn_Act_AdminRollback.Visible = false;
            // Phase D: Inspector / Edit Core are enabled after reset via ApplyAdminConsoleVisibility (IsAdmin).
            btn_Act_ViewRawData.Visible = false;
            btn_EditCoreDetails.Visible = false;
            if (btn_Act_EditCoreAdmin != null)
                btn_Act_EditCoreAdmin.Visible = false;
            if (btn_AddManpower != null)
                btn_AddManpower.Visible = false;
        }

        /// <summary>
        /// Phase D: Inspector and Edit Core are visible only to Admin / Office Staff.
        /// Click handlers still re-check IsAdmin() at postback (same pattern as Phase C).
        /// </summary>
        private void ApplyAdminConsoleVisibility()
        {
            if (!IsAdmin())
                return;

            btn_Act_ViewRawData.Visible = true;
            btn_EditCoreDetails.Visible = true;
            if (btn_Act_EditCoreAdmin != null)
                btn_Act_EditCoreAdmin.Visible = true;
            if (btn_AddManpower != null)
                btn_AddManpower.Visible = true;
        }

        /// <summary>
        /// Phase D read-only audit timeline. Labels timestamps already loaded by
        /// EvaluateSmartLifecycle — no extra SQL, no new tables, no audit writes.
        /// </summary>
        private void BindAuditTimeline(
            DataRow row,
            DateTime dtMasterJobSysCreation,
            DateTime? dtFirstInPunchLogic,
            DateTime? dtPermit,
            DateTime? dtLastOutPunchUpdated,
            DateTime? dtApproval)
        {
            SetAuditNode(audit_created, lbl_audit_created, dtMasterJobSysCreation, null);
            SetAuditNode(audit_in, lbl_audit_in, dtFirstInPunchLogic, null);
            SetAuditNode(audit_permit, lbl_audit_permit, dtPermit, null);
            SetAuditNode(audit_out, lbl_audit_out, dtLastOutPunchUpdated, null);

            DateTime? closeTs = null;
            string closeFallback = null;
            if (string.Equals(GetSafeString(row, "EntryExit", ""), JobStatusConstants.EntryExitExit, StringComparison.OrdinalIgnoreCase))
            {
                closeTs = row.Table.Columns.Contains("UpdatedOn") ? ParseDateSafe(row["UpdatedOn"]) : null;
                if (!closeTs.HasValue)
                    closeFallback = "Recorded";
            }
            SetAuditNode(audit_close, lbl_audit_close, closeTs, closeFallback);
            SetAuditNode(audit_approval, lbl_audit_approval, dtApproval, null);
        }

        private void ClearAuditTimeline()
        {
            SetAuditNode(audit_created, lbl_audit_created, null, null);
            SetAuditNode(audit_in, lbl_audit_in, null, null);
            SetAuditNode(audit_permit, lbl_audit_permit, null, null);
            SetAuditNode(audit_out, lbl_audit_out, null, null);
            SetAuditNode(audit_close, lbl_audit_close, null, null);
            SetAuditNode(audit_approval, lbl_audit_approval, null, null);
        }

        private static void SetAuditNode(HtmlGenericControl node, Label label, DateTime? when, string completedFallback)
        {
            if (node == null || label == null)
                return;

            if (when.HasValue)
            {
                node.Attributes["class"] = "audit-node completed";
                label.Text = when.Value.ToString("dd-MMM HH:mm");
                return;
            }

            if (!string.IsNullOrEmpty(completedFallback))
            {
                node.Attributes["class"] = "audit-node completed";
                label.Text = completedFallback;
                return;
            }

            node.Attributes["class"] = "audit-node";
            label.Text = "Pending";
        }

        private void ApplyAdminOverrideVisibility(string approvalStatus, string masterCode, int actualWorkerCount)
        {
            if (!IsAdmin()) return;

            if (masterCode == JobStatusConstants.CodeCreated)
            {
                btn_Act_ForcePermitBypass.Visible = true;
                btn_Act_CancelShift.Visible = true;
            }

            if (masterCode == JobStatusConstants.CodeInPunch && actualWorkerCount == 0)
            {
                btn_Act_ResetToCreated.Visible = true;
                btn_Act_CancelShift.Visible = true;
            }

            if (approvalStatus == "Approved")
            {
                btn_Act_AdminRollback.Visible = true;
            }
        }

        private void ApplyUnblockVisibility(bool isBlocked, string jobStatus, string entryExitStatus, string approvalStatus, DataRow row)
        {
            if (entryExitStatus == JobStatusConstants.EntryExitExit)
            {
                bool approvalOpen = approvalStatus == "Pending" || approvalStatus == "Returned";
                DateTime windowStart = JobApprovalLock.ResolveWindowStart(
                    row.Table.Columns.Contains("ExitClosedOn") ? row["ExitClosedOn"] : null,
                    row["CreatedDate"]);
                bool windowElapsed = JobApprovalLock.IsWindowElapsed(windowStart, row["UnblockedUntil"]);
                if (AuthorizationService.IsAdmin() && approvalOpen && (isBlocked || windowElapsed))
                {
                    btn_Act_Unblock.Visible = true;
                }
                return;
            }

            if ((isBlocked || jobStatus == "Blocked") && IsAdmin())
            {
                btn_Act_Unblock.Visible = true;
            }
        }

        /// <summary>
        /// Overview hops follow the frozen M1–M6 order: Create → IN → Permit → OUT.
        /// Permit outstanding must not hide IN. V2 inboxes remain the write surface.
        /// </summary>
        private void ApplySupervisorHopVisibility(DataRow row, int pipelineStep, string entryExitStatus, int actualWorkerCount)
        {
            bool isCreated = entryExitStatus == JobStatusConstants.EntryExitCreated;
            bool isEntry = entryExitStatus == JobStatusConstants.EntryExitEntry;
            bool isExit = entryExitStatus == JobStatusConstants.EntryExitExit;

            if (isExit) return;

            // IN at Created (including permit-required). Empty Entry shift keeps the existing IN hop.
            if (isCreated || (isEntry && actualWorkerCount == 0))
            {
                btn_Act_InPunch.Visible = true;
            }

            // Permit: optional at Created while outstanding; always while Entry (PR #64 inbox).
            if ((isCreated && IsPermitOutstanding(row)) || isEntry)
            {
                btn_Act_UploadPermit.Visible = true;
            }

            // Add Docs: existing CSM step predicate (pipelineStep 4).
            if (pipelineStep == 4)
            {
                btn_Act_AddDocs.Visible = true;
            }

            // OUT while Entry with manpower (Close & Send stays on job_outpunch_v2).
            if (isEntry && actualWorkerCount > 0)
            {
                btn_Act_OutPunch.Visible = true;
            }
        }

        private static bool IsPermitOutstanding(DataRow row)
        {
            string permitUpload = row.Table.Columns.Contains("PermitUpload") ? row["PermitUpload"].ToString() : "";
            string finalUpldStatus = row.Table.Columns.Contains("FinalUpldStatus") ? row["FinalUpldStatus"].ToString() : "";
            int fileCount = 0;
            if (row.Table.Columns.Contains("FileCount") && row["FileCount"] != DBNull.Value)
            {
                int.TryParse(row["FileCount"].ToString(), out fileCount);
            }

            return permitUpload == "Yes" && fileCount == 0 && finalUpldStatus != "Yes";
        }

        private void ApplyInWindowForceOutVisibility(string entryExitStatus, DateTime? dtFirstInPunchLogic, DateTime? dtCreatedDate)
        {
            if (entryExitStatus == JobStatusConstants.EntryExitEntry && dtFirstInPunchLogic.HasValue && dtCreatedDate.HasValue && dtCreatedDate.Value.Date < DateTime.Now.Date)
            {
                btn_Act_ForceOut.Visible = true;
            }
        }

        private void ApplyLockoutForceOutVisibility(string entryExitStatus, DateTime? dtFirstInPunchLogic)
        {
            if ((entryExitStatus == JobStatusConstants.EntryExitEntry || entryExitStatus == JobStatusConstants.EntryExitCreated) && dtFirstInPunchLogic.HasValue)
            {
                if (IsAdmin()) btn_Act_ForceOut.Visible = true;
                lbl_bottleneck.Text += " Admin must Force OUT-Punch to close this shift.";
            }
        }

        private void ApplyResubmitVisibility(string approvalStatus)
        {
            if (approvalStatus == "Rejected" || approvalStatus == "Returned" || approvalStatus == "Cancelled")
            {
                btn_Act_Resubmit.Visible = true;
            }
        }

        private void ApplyPrePunchOverrideVisibility(DateTime? dtFirstInPunchLogic, bool windowOpen)
        {
            if (dtFirstInPunchLogic.HasValue) return;

            btn_Act_SwapDate.Visible = true;
            btn_Act_Delete.Visible = true;
            if (!windowOpen) lbl_bottleneck.Text += " No attendance logged. Swap Date or Delete.";
        }

        // =================================================================================
        // ACTION BUTTON EXECUTORS
        // =================================================================================
        // V2 pages DecodeJobID() (URL-safe Base64). Encode here; do not pass raw JOByyMMddXXX.
        protected void btn_Act_UploadPermit_Click(object sender, EventArgs e)
        {
            string jobid = (txt_jobid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(jobid)) return;
            Response.Redirect($"job_permitupload_v2.aspx?jobid={create_jobid_v2.EncodeJobID(jobid)}", false);
        }
        protected void btn_Act_InPunch_Click(object sender, EventArgs e)
        {
            string jobid = (txt_jobid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(jobid)) return;
            Response.Redirect($"job_inpunch_v2.aspx?jobid={create_jobid_v2.EncodeJobID(jobid)}", false);
        }
        protected void btn_Act_OutPunch_Click(object sender, EventArgs e)
        {
            string jobid = (txt_jobid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(jobid)) return;
            Response.Redirect($"job_outpunch_v2.aspx?jobid={create_jobid_v2.EncodeJobID(jobid)}", false);
        }
        protected void btn_Act_AddDocs_Click(object sender, EventArgs e) { Response.Redirect($"manage_compliance_docs.aspx?jobid={txt_jobid.Text}", false); }
        protected void btn_Act_SwapDate_Click(object sender, EventArgs e) { Response.Redirect($"swap_jobdate.aspx?jobid={txt_jobid.Text}", false); }

        protected void btn_Act_Unblock_Click(object sender, EventArgs e)
        {
            string jobid = (txt_jobid.Text ?? "").Trim();
            if (string.IsNullOrEmpty(jobid))
            {
                return;
            }

            try
            {
                dbcl.Sqlconnection(); dbcl.ConnectDb();
                string entryExit = "";
                using (SqlCommand readCmd = new SqlCommand("SELECT EntryExit FROM tbl_jobs WHERE JOBID = @JOBID", dbcl.Conn))
                {
                    readCmd.Parameters.AddWithValue("@JOBID", jobid);
                    object value = readCmd.ExecuteScalar();
                    entryExit = value == null || value == DBNull.Value ? "" : value.ToString();
                }

                if (entryExit == JobStatusConstants.EntryExitExit)
                {
                    if (!AuthorizationService.IsAdmin())
                    {
                        ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                        return;
                    }
                    int rows = JobApprovalLock.UnlockApprovalWindow(jobid);
                    if (rows > 0)
                    {
                        string actorWrk = Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "";
                        string actorName = Session["USERNAME"] != null ? Session["USERNAME"].ToString() : "";
                        JobApprovalLock.WriteAuditForJob(jobid, JobApprovalLock.EventAdminUnlock, actorWrk, actorName, "JOB360 admin unlock; JOBID_Status left Blocked.");
                        JobWorkflowLogger.LogAction(jobid, "ADMIN OVERRIDE: 72H UNLOCK", actorWrk, "24-hour approval shield granted. JOBID_Status left Blocked.");
                        ShowNotification("Unblocked", "JOB has been unblocked. A 24-hour approval window has been applied.", "success");
                    }
                    else
                    {
                        ShowNotification("Unblock", "This JOBID is not eligible for an approval unlock.", "warning");
                    }
                }
                else
                {
                    if (!IsAdmin())
                    {
                        ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                        return;
                    }
                    string qry = "UPDATE tbl_jobs SET IsBlocked = 0, JOBID_Status = 'Active', BlockedTimestamp = NULL, UnblockedUntil = DATEADD(HOUR, 24, GETDATE()) WHERE JOBID = @JOBID";
                    using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                    {
                        cmd.Parameters.AddWithValue("@JOBID", jobid);
                        cmd.ExecuteNonQuery();
                    }
                    string actorWrk = Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "";
                    JobWorkflowLogger.LogAction(jobid, "ADMIN OVERRIDE: UNBLOCK", actorWrk, "24-hour grace period granted. JOBID_Status set Active.");
                    ShowNotification("Unblocked", "JOB has been unblocked. A 24-hour grace period has been applied.", "success");
                }
                Load360View(jobid);
            }
            catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }

        // =================================================================================
        // ADMIN END-TO-END CONTROLS
        // =================================================================================

        // GAP 1: Emergency Compliance Bypass
        protected void btn_Act_ForcePermitBypass_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection(); dbcl.ConnectDb();
                string qry = "UPDATE tbl_jobs SET PermitUpload='Bypassed', FinalUpldStatus='Yes', JOB_Status='Permit Bypassed (Emergency)', MasterStatusCode='3', EntryExit='Entry' WHERE JOBID = @JOBID";
                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmd.ExecuteNonQuery();
                }
                string bypassJobId = (txt_jobid.Text ?? "").Trim();
                JobWorkflowLogger.LogAction(bypassJobId, "ADMIN OVERRIDE: PERMIT BYPASS", Session["WORKMAN"].ToString(),
                    "Safety permits bypassed. JOB unlocked for IN-Punch.");
                ShowNotification("Bypassed", "Safety Permits have been bypassed. The JOB is unlocked for IN-Punching.", "success");
                Load360View(txt_jobid.Text);
            }
            catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }

        // GAP 2: Granular State Rollback (Step 3 -> Step 1)
        protected void btn_Act_ResetToCreated_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection(); dbcl.ConnectDb();

                using (SqlCommand cmdDel = new SqlCommand("DELETE FROM tbl_jobspermit WHERE JOBID=@JOBID", dbcl.Conn))
                {
                    cmdDel.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmdDel.ExecuteNonQuery();
                }

                string qry = "UPDATE tbl_jobs SET PermitUpload='No', FinalUpldStatus='No', JOB_Status='Created', MasterStatusCode='1', EntryExit='Created', FileCount=0 WHERE JOBID = @JOBID";
                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmd.ExecuteNonQuery();
                }
                string resetJobId = (txt_jobid.Text ?? "").Trim();
                JobWorkflowLogger.LogAction(resetJobId, "ADMIN OVERRIDE: RESET TO CREATED", Session["WORKMAN"].ToString(),
                    "JOB rolled back to Step 1 (Created). Permit rows for this JOBID were deleted.");
                ShowNotification("Reset Successful", "JOB has been rolled back to Step 1 (Created). Permits must be re-uploaded.", "success");
                Load360View(txt_jobid.Text);
            }
            catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }

        // GAP 3: Shift Cancellation / Ghost Jobs
        protected void btn_Act_CancelShift_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection(); dbcl.ConnectDb();
                string qry = @"UPDATE tbl_jobs 
                               SET JOBID_Status='Cancelled', JOB_Status='Voided by Admin', 
                                   MasterStatusCode='6', EntryExit='Deleted', 
                                   DeleteStatus=1, DeleteOn=GETDATE(), DeletedBy=@User 
                               WHERE JOBID = @JOBID";
                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmd.Parameters.AddWithValue("@User", Session["USERNAME"].ToString());
                    cmd.ExecuteNonQuery();
                }
                string cancelJobId = (txt_jobid.Text ?? "").Trim();
                JobWorkflowLogger.LogAction(cancelJobId, "ADMIN OVERRIDE: CANCEL SHIFT", Session["WORKMAN"].ToString(),
                    "Shift cancelled. JOBID_Status=Cancelled, JOB_Status=Voided by Admin.");
                ShowNotification("Shift Voided", "The Ghost Shift has been cancelled and permanently archived.", "success");
                Load360View(txt_jobid.Text);
            }
            catch (Exception ex) { ShowNotification("Error", ex.Message, "error"); }
            finally { dbcl.DisconnectDb(); }
        }

        protected void btn_Act_Delete_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                string qry = @"UPDATE tbl_jobs 
                               SET DeleteStatus = 1, 
                                   DeleteOn = GETDATE(), 
                                   DeletedBy = @User,
                                   JOBID_Status = 'Deleted',
                                   MasterStatusCode = '0',
                                   JOB_Status = 'Deleted',
                                   EntryExit = 'Deleted',
                                   Incharge_Approval = 'Cancelled',
                                   IsBlocked = 0 

                               WHERE JOBID = @JOBID";

                using (SqlCommand cmd = new SqlCommand(qry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                    cmd.Parameters.AddWithValue("@User", Session["USERNAME"].ToString());
                    cmd.ExecuteNonQuery();
                }

                string deleteJobId = (txt_jobid.Text ?? "").Trim();
                JobWorkflowLogger.LogAction(deleteJobId, "ADMIN OVERRIDE: DELETE JOB", Session["WORKMAN"].ToString(),
                    "JOB soft-deleted. DeleteStatus=1, JOBID_Status=Deleted, EntryExit=Deleted.");
                ShowNotification("Deleted", "JOB has been securely deleted and completely removed from all active operational workflows.", "success");
                btn_reset_Click(null, null); // Clear the dashboard UI
            }
            catch (Exception ex)
            {
                ShowNotification("Error", ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        protected void btn_Act_Resubmit_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                // 1. INITIATE TRANSACTION
                SqlTransaction transaction = dbcl.Conn.BeginTransaction();

                try
                {
                    // 2. Execute State Rollback
                    string qryJob = @"UPDATE tbl_jobs 
                              SET MasterStatusCode = '3', 
                                  JOB_Status = 'Permit Uploaded', 
                                  EntryExit = 'Entry', 
                                  UpdatedBy = @AdminName, 
                                  UpdatedOn = GETDATE() 
                              WHERE JOBID = @JOBID";

                    using (SqlCommand cmdJob = new SqlCommand(qryJob, dbcl.Conn, transaction))
                    {
                        cmdJob.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                        cmdJob.Parameters.AddWithValue("@AdminName", Session["USERNAME"].ToString());
                        cmdJob.ExecuteNonQuery();
                    }

                    // 3. COMMIT TRANSACTION
                    transaction.Commit();

                    // 4. LOG THE ACTION USING YOUR NATIVE LOGGER
                    JobWorkflowLogger.LogAction(txt_jobid.Text, "ADMIN OVERRIDE: FIX & RESUBMIT", Session["WORKMAN"].ToString(), "JOB reset to Step 3 (IN-Punch phase) to allow supervisor adjustments.");

                    ShowNotification("Job Reset", "The JOBID has been reset to the IN-Punch phase.", "success");
                    Load360View(txt_jobid.Text);
                }
                catch (Exception exTransaction)
                {
                    transaction.Rollback();
                    throw new Exception("Reset failed: " + exTransaction.Message);
                }
            }
            catch (Exception ex)
            {
                ShowNotification("Critical Error", ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        protected void btn_Act_ForceOut_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                // 1. INITIATE TRANSACTION
                SqlTransaction transaction = dbcl.Conn.BeginTransaction();

                try
                {
                    // 2. Fetch Stuck Workers (Pass transaction to the command)
                    string getStuckWorkersQry = "SELECT Id, EmployeeWrk, Inpunch_Time, WourkHours, LunchFactor FROM tbl_attendance WHERE JOBID = @JOBID AND Outpunch_Time IS NULL AND (DeleteStatus = 0 OR DeleteStatus IS NULL)";

                    DataTable dtStuckWorkers = new DataTable();
                    using (SqlCommand cmdGet = new SqlCommand(getStuckWorkersQry, dbcl.Conn, transaction))
                    {
                        cmdGet.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                        using (SqlDataReader rdr = cmdGet.ExecuteReader())
                        {
                            dtStuckWorkers.Load(rdr);
                        }
                    }

                    // 3. Loop and Force Close EACH worker (Must use the transaction)
                    foreach (DataRow worker in dtStuckWorkers.Rows)
                    {
                        int id = Convert.ToInt32(worker["Id"]);
                        string empWrk = worker["EmployeeWrk"].ToString();
                        DateTime inTime = Convert.ToDateTime(worker["Inpunch_Time"]);
                        int standardHours = worker["WourkHours"] != DBNull.Value ? Convert.ToInt32(worker["WourkHours"]) : 8;
                        string lunchFactor = worker["LunchFactor"] != DBNull.Value ? worker["LunchFactor"].ToString() : "No";

                        DateTime outTime = inTime.AddHours(standardHours);
                        int workedTimeMins = standardHours * 60;
                        decimal workedHoursDec = Convert.ToDecimal(standardHours);

                        using (SqlCommand cmdSP = new SqlCommand("SP_Update_AttendancePunchOUT", dbcl.Conn, transaction))
                        {
                            cmdSP.CommandType = CommandType.StoredProcedure;
                            cmdSP.Parameters.AddWithValue("@Id", id);
                            cmdSP.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                            cmdSP.Parameters.AddWithValue("@SubmitterStatus", JobStatusConstants.EntryExitExit);
                            cmdSP.Parameters.AddWithValue("@EmployeeWrk", empWrk);
                            cmdSP.Parameters.AddWithValue("@Outpunch_Time", outTime);
                            cmdSP.Parameters.AddWithValue("@WorkedTime", workedTimeMins);
                            cmdSP.Parameters.AddWithValue("@WorkedHours", workedHoursDec);
                            cmdSP.Parameters.AddWithValue("@LunchFactor", lunchFactor);
                            cmdSP.Parameters.AddWithValue("@Calc_OT", 0);
                            cmdSP.Parameters.AddWithValue("@ProvidedOT", 0);
                            cmdSP.Parameters.AddWithValue("@LastModified", DateTime.Now);
                            cmdSP.Parameters.AddWithValue("@AttendanceStatus", "Present");
                            cmdSP.Parameters.AddWithValue("@AttendanceCode", "P");

                            cmdSP.ExecuteNonQuery();
                        }
                    }

                    // 4. Update the Master Job Status
                    string qryJob = "UPDATE tbl_jobs SET JOBID_Status = 'Active', JOB_Status = 'Out-Punch Done', MasterStatusCode = '4', EntryExit = 'Exit', ExitClosedOn = GETDATE() WHERE JOBID = @JOBID";
                    using (SqlCommand cmdJob = new SqlCommand(qryJob, dbcl.Conn, transaction))
                    {
                        cmdJob.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                        cmdJob.ExecuteNonQuery();
                    }

                    // 5. IF EVERYTHING SUCCEEDED, COMMIT THE DATABASE CHANGES
                    transaction.Commit();
                    JobWorkflowLogger.LogAction(txt_jobid.Text, "ADMIN OVERRIDE: FORCE OUT-PUNCH", Session["WORKMAN"].ToString(), "Admin forcefully closed shift for all active workers via 360 View.");
                    ShowNotification("Forced Closed", "All active manpower forcefully clocked out safely. JOB advanced to Approver queue.", "success");
                    Load360View(txt_jobid.Text);

                    // EMAIL NOTIFICATION INTEGRATION
                    // dbcl.SendEmail("supervisor_email@domain.com", $"ATS Alert: {txt_jobid.Text} Force Closed", emailBody);
                }
                catch (Exception exTransaction)
                {
                    // IF ANYTHING FAILS (Server crash, type mismatch), REVERT ALL CHANGES
                    transaction.Rollback();
                    throw new Exception("Transaction Failed and Rolled Back. Reason: " + exTransaction.Message);
                }
            }
            catch (Exception ex)
            {
                ShowNotification("Critical Error", ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        protected void btn_Act_AdminRollback_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                // 1. INITIATE TRANSACTION
                SqlTransaction transaction = dbcl.Conn.BeginTransaction();

                try
                {
                    string adminName = Session["USERNAME"] != null ? Session["USERNAME"].ToString() : "SYSTEM ADMIN";
                    string remark = $"ADMIN OVERRIDE: Approval revoked and returned for corrections by {adminName}.";

                    // 2. Roll the JOBID back to Step 4 (Out-Punch Done)
                    string qryJob = @"UPDATE tbl_jobs 
                              SET Incharge_Approval = 'Returned', 
                                  MasterStatusCode = '4', 
                                  JOB_Status = 'Out-Punch Done', 
                                  Incharge_Remarks = @Remark, 
                                  UpdatedBy = @AdminName, 
                                  UpdatedOn = GETDATE() 
                              WHERE JOBID = @JOBID";

                    using (SqlCommand cmdJob = new SqlCommand(qryJob, dbcl.Conn, transaction))
                    {
                        cmdJob.Parameters.AddWithValue("@JOBID", txt_jobid.Text);
                        cmdJob.Parameters.AddWithValue("@Remark", remark);
                        cmdJob.Parameters.AddWithValue("@AdminName", adminName);
                        cmdJob.ExecuteNonQuery();
                    }

                    // 3. COMMIT TRANSACTION
                    transaction.Commit();
                    JobWorkflowLogger.LogAction(txt_jobid.Text, "ADMIN OVERRIDE: APPROVAL REVOKED", Session["WORKMAN"].ToString(), "Pipeline rolled back from Step 6 to Step 4 for data correction.");

                    ShowNotification("Rollback Successful", "JOBID returned to Supervisor queue.", "success");
                    Load360View(txt_jobid.Text);
                }
                catch (Exception exTransaction)
                {
                    transaction.Rollback();
                    throw new Exception("Rollback failed: " + exTransaction.Message);
                }
            }
            catch (Exception ex)
            {
                ShowNotification("Critical Error", ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        // =================================================================================
        // DATE HELPERS
        // =================================================================================
        private DateTime? ParseDateSafe(object dbValue)
        {
            if (dbValue != null && dbValue != DBNull.Value)
            {
                DateTime dt;
                if (DateTime.TryParse(dbValue.ToString(), out dt))
                {
                    return dt;
                }
            }
            return null;
        }
        private string FormatDate(DateTime? dt) => dt.HasValue ? dt.Value.ToString("dd-MMM HH:mm") : "N/A";
        private string GetTATBadge(DateTime? start, DateTime? end, string prefix = "TAT") { if (!start.HasValue || !end.HasValue || start.Value > end.Value) return ""; TimeSpan ts = end.Value - start.Value; string tatString = ts.TotalDays >= 1 ? $"{(int)ts.TotalDays}d {ts.Hours}h {ts.Minutes}m" : ts.TotalHours >= 1 ? $"{ts.Hours}h {ts.Minutes}m" : $"{ts.Minutes}m"; return $"<span class='tat-badge'><i class='fa fa-clock-o'></i> {prefix}: {tatString}</span>"; }

        protected void btn_Act_ViewRawData_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                ShowNotification("Access Denied", "You do not have permission to perform this override.", "error");
                return;
            }

            string jobid = txt_jobid.Text.Trim();
            if (string.IsNullOrEmpty(jobid)) return;

            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();

                // 1. Load tbl_jobs
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_jobs WHERE JOBID = @JOBID", dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtJobs = new DataTable(); da.Fill(dtJobs);
                        gvRawJobs.DataSource = dtJobs; gvRawJobs.DataBind();
                    }
                }

                // 2. Load tbl_attendance
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_attendance WHERE JOBID = @JOBID ORDER BY Id ASC", dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtAtt = new DataTable(); da.Fill(dtAtt);
                        gvRawAttendance.DataSource = dtAtt; gvRawAttendance.DataBind();
                    }
                }

                // 3. Load tbl_jobspermit (Excluding the raw binary data column to prevent memory crashing)
                string permitQry = @"SELECT Id, JOBID, UploadType, Name, FileType, Extension, TimeStamp, Submitter_Name, 
                                    Submitter_Wrk, ViewStatus, DeleteStatus, DownloadStatus 
                             FROM tbl_jobspermit WHERE JOBID = @JOBID ORDER BY Id ASC";
                using (SqlCommand cmd = new SqlCommand(permitQry, dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtPerm = new DataTable(); da.Fill(dtPerm);
                        gvRawPermits.DataSource = dtPerm; gvRawPermits.DataBind();
                    }
                }

                // 4. Load tbl_tbt
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_tbt WHERE Ref_JOBID = @JOBID ORDER BY Id ASC", dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtTBT = new DataTable(); da.Fill(dtTBT);
                        gvRawTBT.DataSource = dtTBT; gvRawTBT.DataBind();
                    }
                }

                // 5. Load tbl_sop
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_sop WHERE Ref_JOBID = @JOBID ORDER BY Id ASC", dbcl.Conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dtSOP = new DataTable(); da.Fill(dtSOP);
                        gvRawSOP.DataSource = dtSOP; gvRawSOP.DataBind();
                    }
                }

                // Finally, trigger the modal via JavaScript
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowRawData", "$('#modalRawData').modal('show');", true);
                ShowNotification("Inspector Loaded", "Raw database tables retrieved successfully.", "info");
            }
            catch (Exception ex)
            {
                ShowNotification("Inspector Error", "Failed to load raw data: " + ex.Message, "error");
            }
            finally
            {
                dbcl.DisconnectDb();
            }
        }

        private void BindJob360Logs(string jobid)
        {
            BindLifecycleLogs(jobid);
            BindLockAuditLogs(jobid);
        }

        private void ClearJob360Logs()
        {
            if (gv_lifecycle_logs != null)
            {
                gv_lifecycle_logs.DataSource = null;
                gv_lifecycle_logs.DataBind();
            }
            if (pnl_lock_audit != null)
            {
                pnl_lock_audit.Visible = false;
            }
            if (lbl_lock_audit_msg != null)
            {
                lbl_lock_audit_msg.Text = "";
            }
            if (gv_lock_audit != null)
            {
                gv_lock_audit.DataSource = null;
                gv_lock_audit.DataBind();
            }
        }

        private void BindLifecycleLogs(string jobid)
        {
            DataTable table = CreateLifecycleLogTable();
            string safeJobId = SanitizeJobIdForLogFile(jobid);
            if (safeJobId.Length == 0)
            {
                gv_lifecycle_logs.DataSource = table;
                gv_lifecycle_logs.DataBind();
                return;
            }

            try
            {
                string logDirectory = Server.MapPath("~/Logs/Job_Workflow_Logs/");
                string filePath = Path.Combine(logDirectory, safeJobId + ".txt");
                if (File.Exists(filePath))
                {
                    List<LifecycleLogRow> rows = ParseLifecycleLogFile(filePath);
                    rows.Sort(CompareLifecycleNewestFirst);
                    int i;
                    for (i = 0; i < rows.Count; i++)
                    {
                        DataRow row = table.NewRow();
                        row["EventOn"] = rows[i].EventOn;
                        row["StepName"] = rows[i].StepName;
                        row["WorkmanId"] = rows[i].WorkmanId;
                        row["Detail"] = rows[i].Detail;
                        table.Rows.Add(row);
                    }
                }
            }
            catch
            {
                table = CreateLifecycleLogTable();
            }

            gv_lifecycle_logs.DataSource = table;
            gv_lifecycle_logs.DataBind();
        }

        private void BindLockAuditLogs(string jobid)
        {
            bool isAdmin = AuthorizationService.IsAdmin();
            pnl_lock_audit.Visible = isAdmin;
            lbl_lock_audit_msg.Text = "";
            gv_lock_audit.DataSource = null;
            gv_lock_audit.DataBind();
            if (!isAdmin)
            {
                return;
            }

            try
            {
                string constr = ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT EventOn, EventType, JOB_InchargeWrk, JOB_InchargeName, ActorWrk, ActorName, UnblockedUntil, Detail
                          FROM tbl_job_approval_lock_audit
                          WHERE JOBID = @JOBID
                          ORDER BY EventOn DESC, Id DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@JOBID", jobid);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        gv_lock_audit.DataSource = dt;
                        gv_lock_audit.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lbl_lock_audit_msg.Text = "Block/Unblock audit could not be loaded. " + ex.Message;
                gv_lock_audit.DataSource = null;
                gv_lock_audit.DataBind();
            }
        }

        private static DataTable CreateLifecycleLogTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("EventOn", typeof(DateTime));
            table.Columns.Add("StepName", typeof(string));
            table.Columns.Add("WorkmanId", typeof(string));
            table.Columns.Add("Detail", typeof(string));
            return table;
        }

        private static string SanitizeJobIdForLogFile(string jobid)
        {
            if (string.IsNullOrEmpty(jobid))
            {
                return "";
            }
            string trimmed = jobid.Trim();
            int i;
            for (i = 0; i < trimmed.Length; i++)
            {
                char c = trimmed[i];
                if (!char.IsLetterOrDigit(c))
                {
                    return "";
                }
            }
            return trimmed;
        }

        private static List<LifecycleLogRow> ParseLifecycleLogFile(string filePath)
        {
            List<LifecycleLogRow> rows = new List<LifecycleLogRow>();
            string[] lines = File.ReadAllLines(filePath);
            LifecycleLogRow current = null;
            StringBuilder detail = new StringBuilder();
            bool inDetails = false;
            int i;
            for (i = 0; i < lines.Length; i++)
            {
                string line = lines[i] ?? "";
                if (line.StartsWith("TIMESTAMP", StringComparison.OrdinalIgnoreCase))
                {
                    FinishLifecycleRow(rows, current, detail);
                    current = new LifecycleLogRow();
                    current.StepName = "";
                    current.WorkmanId = "";
                    current.Detail = "";
                    current.EventOn = DateTime.MinValue;
                    detail.Length = 0;
                    inDetails = false;
                    DateTime parsed;
                    string stamp = ReadLogValue(line);
                    if (DateTime.TryParseExact(stamp, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    {
                        current.EventOn = parsed;
                    }
                    else if (DateTime.TryParse(stamp, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    {
                        current.EventOn = parsed;
                    }
                    continue;
                }
                if (current == null)
                {
                    continue;
                }
                if (line.StartsWith("STEP", StringComparison.OrdinalIgnoreCase))
                {
                    current.StepName = ReadLogValue(line);
                    continue;
                }
                if (line.StartsWith("WORKMAN ID", StringComparison.OrdinalIgnoreCase))
                {
                    current.WorkmanId = ReadLogValue(line);
                    continue;
                }
                if (line.StartsWith("DETAILS:", StringComparison.OrdinalIgnoreCase))
                {
                    inDetails = true;
                    continue;
                }
                if (line.StartsWith("=====", StringComparison.Ordinal))
                {
                    continue;
                }
                if (inDetails)
                {
                    if (detail.Length > 0)
                    {
                        detail.Append(" ");
                    }
                    detail.Append(line.Trim());
                }
            }
            FinishLifecycleRow(rows, current, detail);
            return rows;
        }

        private static void FinishLifecycleRow(List<LifecycleLogRow> rows, LifecycleLogRow current, StringBuilder detail)
        {
            if (current == null)
            {
                return;
            }
            current.Detail = detail.ToString().Trim();
            rows.Add(current);
        }

        private static string ReadLogValue(string line)
        {
            int idx = line.IndexOf(':');
            if (idx < 0 || idx + 1 >= line.Length)
            {
                return "";
            }
            return line.Substring(idx + 1).Trim();
        }

        private static int CompareLifecycleNewestFirst(LifecycleLogRow left, LifecycleLogRow right)
        {
            return right.EventOn.CompareTo(left.EventOn);
        }

        private sealed class LifecycleLogRow
        {
            public DateTime EventOn;
            public string StepName;
            public string WorkmanId;
            public string Detail;
        }

    }
}