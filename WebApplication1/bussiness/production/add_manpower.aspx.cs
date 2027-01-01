using System;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace WebApplication1.bussiness.production
{
    public partial class add_manpower : System.Web.UI.Page
    {
        DB_Utility_OH4Y dbcl = new DB_Utility_OH4Y();
        CountChecker CC = new CountChecker();

        public static string region = string.Empty;
        public static string comp = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["USERID"] == null || Session["RolePermissionDB"] == null || Session["UserRoleDB"] == null || Session["USERNAME"] == null || Session["WORKMAN"] == null || Session["REGION"] == null)
                {
                    Response.Redirect("~/login.aspx");
                }
                else
                {

                    if (Session["Changer"] != null)
                    {
                        string[] retrievedArray = (string[])Session["Changer"];
                        region = retrievedArray[1].ToString();
                        comp = retrievedArray[2].ToString();
                        //Session["Changer"]= null;
                    }
                    else
                    {
                        region = Session["REGION"].ToString();
                        comp = Session["COMPANY_CODE"].ToString();
                    }

                    //string CmdString = "select BilingType, BillingCode from tlb_JOB_BillingType order by Id";
                    string CmdString = "SELECT DISTINCT b.BilingType, b.BillingCode FROM tlb_WorkRegion_BillingMapping m JOIN tlb_JOB_BillingType b ON m.BillingTypeId = b.Id WHERE m.Work_Region_Code = '" + Session["REGION"].ToString() + "' AND m.IsActive = 1;";
                    Bind_BillingType(CmdString);

                    DateTime now = DateTime.Now;

                    lbl_year.Text = DateTime.Now.Year.ToString();
                    lbl_monthcode.Text = DateTime.Now.Month.ToString();
                    lbl_month.Text = now.ToString("MMMM");

                    //string CmdString2 = "select * from tbl_jobs where Creator_Workman='" + Session["WORKMAN"].ToString() + "' and Creator_Name='" + Session["USERNAME"].ToString() + "' and YEAR(CreatedDate)='" + DateTime.Now.Year.ToString() + "' and MONTH(CreatedDate)='" + DateTime.Now.Month.ToString() + "' order by CreatedDate desc";
                    //BindGrid(CmdString2);

                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + DateTime.Now.Year.ToString() + "' and MONTH(CreatedDate)='" + DateTime.Now.Month.ToString() + "' and JOB_Region='"+ region + "' and JOB_Company='"+ comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);

                    string CmdString3 = "select distinct JOB_Site, JOB_SiteCode  from tbl_jobs where  YEAR(CreatedDate)='" + DateTime.Now.Year.ToString() + "' and MONTH(CreatedDate)='" + DateTime.Now.Month.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by JOB_Site";
                    Bind_Worksites(CmdString3);

                    string CmdString4 = "select distinct Creator_Name, Creator_Workman from tbl_jobs where YEAR(CreatedDate)='" + DateTime.Now.Year.ToString() + "' and MONTH(CreatedDate)='" + DateTime.Now.Month.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "'  order by Creator_Name";
                    Bind_Supervisor(CmdString4);
                }
            }
        }



        private void Bind_Worksites(string CmdString)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand Cmd = new SqlCommand(CmdString, dbcl.Conn);
            Cmd.CommandType = CommandType.Text;
            DDL_Worksites.DataSource = Cmd.ExecuteReader();
            DDL_Worksites.DataTextField = "JOB_Site";
            DDL_Worksites.DataValueField = "JOB_SiteCode";
            DDL_Worksites.DataBind();
            DDL_Worksites.Items.Insert(0, "Please Select Option");
            dbcl.DisconnectDb();
        }

        private void Bind_Supervisor(string CmdString)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand Cmd = new SqlCommand(CmdString, dbcl.Conn);
            Cmd.CommandType = CommandType.Text;
            DDL_Supervisor.DataSource = Cmd.ExecuteReader();
            DDL_Supervisor.DataTextField = "Creator_Name";
            DDL_Supervisor.DataValueField = "Creator_Workman";
            DDL_Supervisor.DataBind();
            DDL_Supervisor.Items.Insert(0, "Please Select Option");
            dbcl.DisconnectDb();
        }


        private void Bind_BillingType(string CmdString)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand Cmd = new SqlCommand(CmdString, dbcl.Conn);
            Cmd.CommandType = CommandType.Text;
            DDL_BillingType.DataSource = Cmd.ExecuteReader();
            DDL_BillingType.DataTextField = "BilingType";
            DDL_BillingType.DataValueField = "BillingCode";
            DDL_BillingType.DataBind();
            DDL_BillingType.Items.Insert(0, "Please Select Option");
            dbcl.DisconnectDb();
        }
        private void BindGrid(string cmdString)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand cmd = new SqlCommand(cmdString, dbcl.Conn);
            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            ad.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
            dbcl.Conn.Close();
        }
        protected void JOBID_Delete(string id, string dbcode)
        {
            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            try
            {
                Delete_from_JOBTable(id, dbcode);
                Delete_from_AttendanceTable(dbcode);
                Delete_from_PermitTable(dbcode);


                string title = "Notifications :";
                string body = "Data Deleted Successfully";
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
            }
            catch (Exception ex)
            {
                string title = "Notifications :";
                string body = ex.Message;
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
            }

            string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "'and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOB_Status='Out-Punch Done' and EntryExit='Exit' order by CreatedDate desc";
            BindGrid(CmdString2);
            Response.Redirect(Request.Url.AbsoluteUri, false);
        }
        private void Delete_from_JOBTable(string id, string dbcode)
        {
            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();
                string cmdString = "delete from tbl_jobs where Id='" + id + "' and JOBID='" + dbcode + "'  ";
                SqlCommand cmd = new SqlCommand(cmdString, dbcl.Conn);
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                dbcl.Conn.Close();
                JobWorkflowLogger.LogAction(dbcode, "JOB DELETED", Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "Unknown",
                    "JOB " + dbcode + " (Id=" + id + ") hard-deleted from add_manpower.aspx.");
            }
            catch (Exception ex)
            {

                string title = "Notifications :";
                string body = ex.Message;
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
            }
        }
        private void Delete_from_PermitTable(string dbcode)
        {
            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();
                string cmdString = "delete from tbl_jobspermit where JOBID='" + dbcode + "'  ";
                SqlCommand cmd = new SqlCommand(cmdString, dbcl.Conn);
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                dbcl.Conn.Close();
            }
            catch (Exception ex)
            {

                string title = "Notifications :";
                string body = ex.Message;
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
            }
        }
        private void Delete_from_AttendanceTable(string dbcode)
        {
            try
            {
                dbcl.Sqlconnection();
                dbcl.ConnectDb();
                string cmdString = "delete from tbl_attendance where JOBID='" + dbcode + "'  ";
                SqlCommand cmd = new SqlCommand(cmdString, dbcl.Conn);
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                dbcl.Conn.Close();
            }
            catch (Exception ex)
            {

                string title = "Notifications :";
                string body = ex.Message;
                ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
            }
        }
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                Label lbl_JOBID_Status = (Label)GridView1.Rows[i].FindControl("lbl_JOBID_Status");
                Label lbl_JOB_InchargeName = (Label)GridView1.Rows[i].FindControl("lbl_JOB_InchargeName");
                Label lbl_Incharge_Approval = (Label)GridView1.Rows[i].FindControl("lbl_Incharge_Approval");

                Label lbl_JOB_PermitNo = (Label)GridView1.Rows[i].FindControl("lbl_JOB_PermitNo");
                Label lbl_FinalUpldStatus = (Label)GridView1.Rows[i].FindControl("lbl_FinalUpldStatus");

                Button btn_status = (Button)GridView1.Rows[i].FindControl("btn_jobidstatus");

                string jobidstatus = lbl_JOBID_Status.Text.ToString();
                string approvalstatus = lbl_Incharge_Approval.Text.ToString();

                string lblupldstatus = lbl_FinalUpldStatus.Text.ToString();

                if (jobidstatus == "Active")
                {
                    btn_status.CssClass = "btn btn-success btn-sm";
                }
                else
                {
                    btn_status.CssClass = "btn btn-sm btn-danger";
                }

                if (approvalstatus == "Approved")
                {
                    lbl_Incharge_Approval.ForeColor = System.Drawing.Color.Green;
                    lbl_JOB_InchargeName.ForeColor = System.Drawing.Color.Green;
                    btn_status.Enabled = false;
                }
                else
                {
                    lbl_Incharge_Approval.ForeColor = System.Drawing.Color.Red;
                    lbl_JOB_InchargeName.ForeColor = System.Drawing.Color.Red;
                    btn_status.Enabled = true;
                }

                if (lblupldstatus == "Yes")
                {
                    lbl_JOB_PermitNo.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lbl_JOB_PermitNo.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //string jobid = Convert.ToString(e.CommandArgument);

            //Determine the RowIndex of the Row whose Button was clicked.
            int rowIndex = Convert.ToInt32(e.CommandArgument);

            //Reference the GridView Row.
            GridViewRow row = GridView1.Rows[rowIndex];

            //Fetch value of Name.
            string dbid = (row.FindControl("lbl_Id") as Label).Text;
            string jobid = (row.FindControl("lbl_JOBID") as Label).Text;
            string supv = (row.FindControl("lbl_Creator_Workman") as Label).Text;
            string jobidstatus = (row.FindControl("lbl_JOBID_Status") as Label).Text;

            if (e.CommandName == "Swap_JOBIDStatus")
            {
                if (jobidstatus == "Blocked")
                {
                    JOBID_Status_Swaper(jobid, dbid);
                    //Response.Redirect(Request.Url.AbsoluteUri);

                    string title = "Notification :";
                    string body = "JOBID Status Changed";
                    ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
                }
                else
                {
                    if (CC.CheckforPendingOUT(jobid, supv) == 0)
                    {
                        if (CC.CheckforPendingPermit(jobid, supv) == 0)
                        {
                            JOBID_Status_Swaper(jobid, dbid);
                            //Response.Redirect(Request.Url.AbsoluteUri);
                        }
                        else
                        {
                            string title = "Notification :";
                            string body = "Permit NOT Uploaded Yet";
                            ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
                        }
                    }
                    else
                    {
                        string title = "Notification :";
                        string body = "Their are Pending OUT Punch";
                        ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowPopup('" + title + "', '" + body + "');", true);
                    }
                }
            }
            else if (e.CommandName == "View_Details")
            {
                //Response.Redirect("view_jobdetails.aspx?JOBID=" + jobid + "");
                //string url = "view_jobdetails.aspx?JOBID=" + jobid;
                string url = "view_jobdetails_v2.aspx?JOBID=" + jobid + "&dbid=" + dbid + "&supv=" + supv;
                ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('" + url + "','_blank');", true);
            }
            else if (e.CommandName == "Delete")
            {
                JOBID_Delete(dbid, jobid);
            }
        }
        private void JOBID_Status_Swaper(string jobid, string dbid)
        {
            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            string statusdata = "";
            string statusdata1 = "";
            string cmdstring = "select JOBID_Status from tbl_jobs where JOBID='" + jobid + "' and Id = '" + dbid + "'";
            SqlCommand cmd = new SqlCommand(cmdstring, dbcl.Conn);
            SqlDataReader re = cmd.ExecuteReader();
            if (re.Read())
            {
                statusdata = re["JOBID_Status"].ToString();
            }


            if (statusdata == "Active")
            {
                statusdata1 = "Blocked";

                dbcl.executeRdr("update tbl_jobs set JOBID_Status ='" + statusdata1 + "' where JOBID='" + jobid + "' and Id = '" + dbid + "'");
            }
            else
            {
                statusdata1 = "Active";
                dbcl.executeRdr("update tbl_jobs set JOBID_Status ='" + statusdata1 + "' where JOBID='" + jobid + "' and Id = '" + dbid + "'");
            }
            dbcl.Conn.Close();

            JobWorkflowLogger.LogAction(jobid, "STATUS SWAP (BLOCK/UNBLOCK)", Session["WORKMAN"] != null ? Session["WORKMAN"].ToString() : "Unknown",
                "JOB " + jobid + " status changed to '" + statusdata1 + "'.");
            string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "'and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
            BindGrid(CmdString2);
        }
        protected void btn_prevmonth_Click(object sender, EventArgs e)
        {
            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            if (month == 01 || month == 1)
            {
                month = 12;
                year = year - 1;
            }
            else
            {
                month = month - 1;
            }

            string Year = Convert.ToString(year);
            string Month = "";
            if (month <= 9)
            {
                Month = "0" + month.ToString();
            }
            else
            {
                Month = month.ToString();
            }

            string CmdString3 = "select distinct JOB_Site, JOB_SiteCode  from tbl_jobs where  YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by JOB_Site";
            Bind_Worksites(CmdString3);

            string CmdString4 = "select distinct Creator_Name, Creator_Workman from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "'  order by Creator_Name";
            Bind_Supervisor(CmdString4);

            GridBinder(Year, Month);
        }
        protected void btn_currentdata_Click(object sender, EventArgs e)
        {

            string Year = DateTime.Now.Year.ToString();
            string Month = DateTime.Now.Month.ToString();

            string CmdString3 = "select distinct JOB_Site, JOB_SiteCode  from tbl_jobs where  YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by JOB_Site";
            Bind_Worksites(CmdString3);

            string CmdString4 = "select distinct Creator_Name, Creator_Workman from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "'  order by Creator_Name";
            Bind_Supervisor(CmdString4);

            GridBinder(Year, Month);
        }
        protected void btn_nextmonth_Click(object sender, EventArgs e)
        {
            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            if (month == 12)
            {
                month = 1;
                year = year + 1;
            }
            else
            {
                month = month + 1;
            }

            string Year = Convert.ToString(year);
            string Month = "";
            if (month <= 9)
            {
                Month = "0" + month.ToString();
            }
            else
            {
                Month = month.ToString();
            }

            string CmdString3 = "select distinct JOB_Site, JOB_SiteCode  from tbl_jobs where  YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by JOB_Site";
            Bind_Worksites(CmdString3);

            string CmdString4 = "select distinct Creator_Name, Creator_Workman from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "'  order by Creator_Name";
            Bind_Supervisor(CmdString4);

            GridBinder(Year, Month);
        }
        private void GridBinder(string Year, string Month)
        {
            string Monthname = "";
            dbcl.FindMonthName(Month, ref Monthname);
            lbl_month.Text = Monthname;
            lbl_year.Text = Year;
            lbl_monthcode.Text = Month;

            if (DDL_JobStatus.SelectedIndex == 0 && DDL_BillingType.SelectedIndex == 0)
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
            else if (DDL_JobStatus.SelectedIndex != 0 && DDL_BillingType.SelectedIndex == 0)
            {
                if (DDL_JobStatus.SelectedValue == "0")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "'and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "1")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOBID_Status='Active' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "2")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOBID_Status!='Active' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "3")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and FinalUpldStatus!='Yes' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "4")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and FinalUpldStatus='Yes' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "5")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Incharge_Approval='Pending' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "6")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Incharge_Approval='Approved' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "7")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Incharge_Approval='Returned' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "8")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Incharge_Approval='Rejected' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
            }
            else if (DDL_JobStatus.SelectedIndex == 0 && DDL_BillingType.SelectedIndex != 0)
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
            else if (DDL_JobStatus.SelectedIndex != 0 && DDL_BillingType.SelectedIndex != 0)
            {
                if (DDL_JobStatus.SelectedValue == "0")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "1")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOBID_Status='Active' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "2")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and JOBID_Status!='Active' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "3")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and FinalUpldStatus!='Yes' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "4")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and FinalUpldStatus='Yes' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "5")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and Incharge_Approval='Pending' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "6")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and Incharge_Approval='Approved' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "7")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and Incharge_Approval='Returned' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
                else if (DDL_JobStatus.SelectedValue == "8")
                {
                    string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + Year + "' and MONTH(CreatedDate)='" + Month + "' and Incharge_Approval='Rejected' and BillingCode='" + DDL_BillingType.SelectedValue.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                    BindGrid(CmdString2);
                }
            }
        }
        protected void btn_reset_Click(object sender, EventArgs e)
        {
            string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + DateTime.Now.Year.ToString() + "' and MONTH(CreatedDate)='" + DateTime.Now.Month.ToString() + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
            BindGrid(CmdString2);
        }
        protected void btn_submit_Click(object sender, EventArgs e)
        {
            string Year = lbl_year.Text.ToString();
            string Month = lbl_monthcode.Text.ToString();
            GridBinder(Year, Month);
        }

        protected void DDL_Worksites_SelectedIndexChanged(object sender, EventArgs e)
        {

            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            string ddlworksites = DDL_Worksites.SelectedValue;
            string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOB_SiteCode='"+ ddlworksites + "' order by CreatedDate desc";
            BindGrid(CmdString2);

            string CmdString4 = "select distinct Creator_Name, Creator_Workman from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOB_SiteCode='"+ ddlworksites + "' order by Creator_Name";
            Bind_Supervisor(CmdString4);
        }

        protected void DDL_Supervisor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int32 year = Convert.ToInt32(lbl_year.Text.ToString());
            Int32 month = Convert.ToInt32(lbl_monthcode.Text.ToString());

            string ddlworksites = DDL_Worksites.SelectedValue;
            string ddlsup = DDL_Supervisor.SelectedValue;

            if (DDL_Worksites.SelectedIndex != 0 && DDL_Supervisor.SelectedIndex == 0)
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and JOB_SiteCode='" + ddlworksites + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
            else if (DDL_Supervisor.SelectedIndex != 0 && DDL_Worksites.SelectedIndex == 0)
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Creator_Workman='" + ddlsup + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
            else if (DDL_Worksites.SelectedIndex != 0 && DDL_Supervisor.SelectedIndex != 0)
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' and Creator_Workman='" + ddlsup + "' and JOB_SiteCode='" + ddlworksites + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
            else
            {
                string CmdString2 = "select * from tbl_jobs where YEAR(CreatedDate)='" + year + "' and MONTH(CreatedDate)='" + month + "' and JOB_Region='" + region + "' and JOB_Company='" + comp + "' order by CreatedDate desc";
                BindGrid(CmdString2);
            }
        }
    }
}