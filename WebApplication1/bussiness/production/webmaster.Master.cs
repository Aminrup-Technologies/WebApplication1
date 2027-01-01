/* When: 2026-12-02 | Why: The payroll state/region/company lock lived only on pyrl_managedashbrd, so J8 had to open that page before other screens could read Session["Changer"]. | What: The same locker now sits on webmaster.Master for ExportPayroll users. Lock writes {state, region, company, "1"}; Un-Lock restores the employee's own STATE/REGION/COMPANY_CODE with "0" and reloads the current page. */
/* When: 2026-09-29 | Why: SU-P1-02 — logout while switched must mark the original authenticated user offline and must not change the target employee's LoginStatus or LastLogout. | What: btn_lgout_Click and LogoutUser resolve the presence login id and Workman through ImpersonationAudit.GetLogoutPresenceIdentity before the existing muster updates. Normal logout still uses the effective session user. */
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication1.bussiness.production;

namespace WebApplication1.gentelella_master.production
{
    public partial class webmaster : System.Web.UI.MasterPage
    {
        DB_Utility_OH4Y dbcl = new DB_Utility_OH4Y();

        protected int IdleTimeoutMinutes { get; set; } = 10; // Default fallback
        protected string AutoLogoutUrl { get; set; } = "https://atswork.in/"; // Default fallback
        protected bool ShowHomeLoader;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[SessionKeys.ShowHomeLoader] != null)
            {
                ShowHomeLoader = true;
                Session.Remove(SessionKeys.ShowHomeLoader);
            }

            BindImpersonationChrome();
            ApplyRegionLockerVisibility();

            if (!IsPostBack)
            {
                if (Session["USERID"] == null || Session["RolePermissionDB"] == null || Session["UserRoleDB"] == null || Session["USERNAME"] == null || Session["WORKMAN"] == null)
                {
                    Response.Redirect("~/login.aspx");
                }
                else
                {
                    // 1. Load Configurations from web.config
                    LoadConfigurations();

                    // 2. Set User Interface Elements
                    Label lbl1 = (Label)Page.Master.FindControl("lbl_loginusername2");
                    lbl1.Text = Session["USERNAME"].ToString();

                    Label lbl2 = (Label)Page.Master.FindControl("lbl_loginusername1");
                    lbl2.Text = Session["USERFNAME"].ToString();

                    ProfilePic_1.Src = "../../erp_images/ProfilePhoto/" + Session["User_Photo"].ToString();
                    ProfilePic_2.Src = "../../erp_images/ProfilePhoto/" + Session["User_Photo"].ToString();

                    GetIpValue();

                    // 3. Load and Apply Permissions
                    DataTable permissions = LoadPermissions(Session["RolePermissionDB"].ToString());
                    ApplyPermissions(permissions);
                    // IR-2026Q4-006: e-LMS → My Learning is default chrome for every authenticated session.
                    // Admin / Assign remain gated by LMS_ADMIN (and optional sidebar rows).
                    eLMS.Visible = true;
                    LMS_Home.Visible = true;
                    LMS_MyLearning.Visible = true;
                    if (AuthorizationService.CanAccess(AuthorizationFeatureCodes.LmsAdmin))
                    {
                        LMS_Admin.Visible = true;
                        LMS_Assign.Visible = true;
                    }
                    AnnounceInbox.Visible = true;
                    AnnounceMenu.Visible = true;
                    if (AnnounceStore.CanAdminister())
                    {
                        AnnounceAdmin.Visible = true;
                    }
                    BindAnnouncePrompt();
                    if (pnl_regionLocker.Visible)
                    {
                        BindRegionLocker();
                    }
                }
            }
            else if (IsPostBack && Session["WORKMAN"] != null)
            {
                RestoreAnnouncePrompt();
            }
        }

        /// <summary>
        /// Session["Changer"] is { state, region, company, lockFlag }.
        /// "1" is a locked payroll context. "0" is the employee's own home context.
        /// </summary>
        private void ApplyRegionLockerVisibility()
        {
            pnl_regionLocker.Visible = AuthorizationService.CanUseRegionLocker();
        }

        private void BindRegionLocker()
        {
            string state;
            string region;
            string company;
            string lockFlag;
            ReadLockerContext(out state, out region, out company, out lockFlag);

            BindLockerList(DDL_LockerState,
                "SELECT State_Name, State_Code FROM tlb_work_state ORDER BY State_Name",
                null, "State_Name", "State_Code");
            SelectIfPresent(DDL_LockerState, state);

            BindRegionsForState(DDL_LockerState.SelectedValue);
            SelectIfPresent(DDL_LockerRegion, region);

            BindCompaniesForRegion(DDL_LockerRegion.SelectedValue);
            SelectIfPresent(DDL_LockerCompany, company);

            ApplyLockerButton(lockFlag == "1");
        }

        private void ReadLockerContext(out string state, out string region, out string company, out string lockFlag)
        {
            string[] changer = Session["Changer"] as string[];
            if (changer != null && changer.Length >= 4)
            {
                state = changer[0] ?? "";
                region = changer[1] ?? "";
                company = changer[2] ?? "";
                lockFlag = changer[3] ?? "0";
                return;
            }

            state = Session[SessionKeys.UserState].ToString();
            region = Session[SessionKeys.Region].ToString();
            company = Session[SessionKeys.CompanyCode].ToString();
            lockFlag = "0";
        }

        private void WriteLockerContext(string state, string region, string company, string lockFlag)
        {
            Session["Changer"] = new string[] { state ?? "", region ?? "", company ?? "", lockFlag ?? "0" };
        }

        private void BindRegionsForState(string stateCode)
        {
            if (string.IsNullOrWhiteSpace(stateCode))
            {
                DDL_LockerRegion.Items.Clear();
                DDL_LockerRegion.Items.Insert(0, new ListItem("Please Select Option", ""));
                return;
            }

            BindLockerList(DDL_LockerRegion,
                "SELECT Work_Region_Name, Work_Region_Code FROM tlb_work_state_region WHERE State_Code = @State ORDER BY Id",
                new SqlParameter[] { new SqlParameter("@State", stateCode) },
                "Work_Region_Name", "Work_Region_Code");
        }

        private void BindCompaniesForRegion(string regionCode)
        {
            if (string.IsNullOrWhiteSpace(regionCode))
            {
                DDL_LockerCompany.Items.Clear();
                DDL_LockerCompany.Items.Insert(0, new ListItem("Please Select Option", ""));
                return;
            }

            BindLockerList(DDL_LockerCompany,
                "SELECT Company_Name, Company_Code FROM tlb_workregion_company WHERE Work_Region_Code = @Region ORDER BY Id",
                new SqlParameter[] { new SqlParameter("@Region", regionCode) },
                "Company_Name", "Company_Code");
        }

        private void BindLockerList(DropDownList list, string query, SqlParameter[] parameters, string textField, string valueField)
        {
            DataTable table = dbcl.SPreturn_dt(query, parameters);
            list.Items.Clear();
            list.DataSource = table;
            list.DataTextField = textField;
            list.DataValueField = valueField;
            list.DataBind();
            list.Items.Insert(0, new ListItem("Please Select Option", ""));
        }

        private static void SelectIfPresent(DropDownList list, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            ListItem item = list.Items.FindByValue(value);
            if (item != null) list.SelectedValue = value;
        }

        private void ApplyLockerButton(bool locked)
        {
            DDL_LockerState.Enabled = !locked;
            DDL_LockerRegion.Enabled = !locked;
            DDL_LockerCompany.Enabled = !locked;
            btn_regionLocker.Text = locked ? "Un-Lock" : "Lock";
            btn_regionLocker.CssClass = locked ? "btn btn-danger btn-sm" : "btn btn-success btn-sm";
        }

        protected void DDL_LockerState_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRegionsForState(DDL_LockerState.SelectedValue);
            BindCompaniesForRegion("");
        }

        protected void DDL_LockerRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCompaniesForRegion(DDL_LockerRegion.SelectedValue);
        }

        protected void btn_regionLocker_Click(object sender, EventArgs e)
        {
            if (btn_regionLocker.Text == "Un-Lock")
            {
                WriteLockerContext(
                    Session[SessionKeys.UserState].ToString(),
                    Session[SessionKeys.Region].ToString(),
                    Session[SessionKeys.CompanyCode].ToString(),
                    "0");
            }
            else
            {
                string state = DDL_LockerState.SelectedValue;
                string region = DDL_LockerRegion.SelectedValue;
                string company = DDL_LockerCompany.SelectedValue;
                if (string.IsNullOrWhiteSpace(state) || string.IsNullOrWhiteSpace(region) || string.IsNullOrWhiteSpace(company))
                {
                    return;
                }
                WriteLockerContext(state, region, company, "1");
            }

            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BindImpersonationChrome()
        {
            bool impersonating = ImpersonationAudit.IsImpersonating(Session);
            bool canSwitch = AuthorizationService.CanAccess(AuthorizationFeatureCodes.SwitchUser);

            lnk_switchUser.Visible = impersonating || canSwitch;
            lnk_switchUser.InnerText = impersonating ? "Return to my account" : "Switch User";

            pnl_impersonationBanner.Visible = impersonating;
            if (!impersonating) return;

            lbl_impersonatedUser.Text = Session[SessionKeys.UserName] != null ? Session[SessionKeys.UserName].ToString() : "";
            lbl_impersonatedWorkman.Text = Session[SessionKeys.WorkmanSL] != null ? Session[SessionKeys.WorkmanSL].ToString() : "";
            lbl_originalAdmin.Text = Session[SessionKeys.OriginalUserName] != null ? Session[SessionKeys.OriginalUserName].ToString() : "";
        }

        private void LoadConfigurations()
        {
            string configTimeout = ConfigurationManager.AppSettings["AutoLogoutTimeoutMinutes"];
            int timeout;
            if (!string.IsNullOrEmpty(configTimeout) && int.TryParse(configTimeout, out timeout))
            {
                IdleTimeoutMinutes = timeout;
            }

            string configUrl = ConfigurationManager.AppSettings["AutoLogoutRedirectUrl"];
            if (!string.IsNullOrEmpty(configUrl))
            {
                AutoLogoutUrl = configUrl;
            }
        }

        private void GetIpValue()
        {
            string ipAdd = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (string.IsNullOrEmpty(ipAdd))
            {
                ipAdd = Request.ServerVariables["REMOTE_ADDR"];
            }
            lbl_IPAddress.Text = HttpUtility.HtmlEncode(ipAdd);
        }

        private DataTable LoadPermissions(string roleId)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();

            SqlDataAdapter sqlDa = new SqlDataAdapter("SELECT ParentKey, ChildKey, IsVisible FROM tlb_EmployeePermissions WHERE Emp_PermissionValue = @Emp_PermissionValue", dbcl.Conn);
            sqlDa.SelectCommand.Parameters.AddWithValue("@Emp_PermissionValue", roleId);
            sqlDa.SelectCommand.CommandType = CommandType.Text;
            DataTable dtbl = new DataTable();
            sqlDa.Fill(dtbl);
            dbcl.Conn.Close();

            return dtbl;
        }

        private void ApplyPermissions(DataTable permissions)
        {
            Dictionary<string, bool> parentVisibility = new Dictionary<string, bool>();

            foreach (DataRow row in permissions.Rows)
            {
                string parentKey = row["ParentKey"].ToString();
                bool isChildVisible = Convert.ToBoolean(row["IsVisible"]);
                string childKey = row["ChildKey"].ToString();

                if (isChildVisible)
                {
                    if (!parentVisibility.ContainsKey(parentKey))
                    {
                        parentVisibility[parentKey] = true;
                    }
                }

                if (parentVisibility.ContainsKey(parentKey))
                {
                    switch (parentKey)
                    {
                        case "HomePage": HomePage.Visible = parentVisibility[parentKey]; break;
                        case "DataMastering": DataMastering.Visible = parentVisibility[parentKey]; break;
                        case "JOBManpower": JOBManpower.Visible = parentVisibility[parentKey]; break;
                        case "Memo_Billing": Memo_Billing.Visible = parentVisibility[parentKey]; break;
                        case "CSM": CSM.Visible = parentVisibility[parentKey]; break;
                        case "loans_adeductions": loans_adeductions.Visible = parentVisibility[parentKey]; break;
                        case "leaves_attendance": leaves_attendance.Visible = parentVisibility[parentKey]; break;
                        case "Payroll": Payroll.Visible = parentVisibility[parentKey]; break;
                        case "Expenses": Expenses.Visible = parentVisibility[parentKey]; break;
                        case "Helpdesk": Helpdesk.Visible = parentVisibility[parentKey]; break;
                        case "Analytics": Analytics.Visible = parentVisibility[parentKey]; break;
                        case "eLMS": eLMS.Visible = parentVisibility[parentKey]; break;
                    }
                }

                if (!string.IsNullOrEmpty(childKey))
                {
                    Control parentControl = FindControlRecursive(this, parentKey);
                    if (parentControl != null)
                    {
                        Control childControl = parentControl.FindControl(childKey);
                        if (childControl != null)
                        {
                            try
                            {
                                childControl.Visible = isChildVisible;
                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"Failed to set visibility on child control '{childKey}' under parent '{parentKey}'.", ex);
                            }
                        }
                    }
                }
            }
        }

        private Control FindControlRecursive(Control root, string id)
        {
            if (root == null || string.IsNullOrEmpty(id))
                return null;

            if (string.Equals(root.ID, id, StringComparison.OrdinalIgnoreCase))
                return root;

            foreach (Control child in root.Controls)
            {
                Control found = FindControlRecursive(child, id);
                if (found != null)
                    return found;
            }

            return null;
        }

        protected void btn_lgout_Click(object sender, EventArgs e)
        {
            // 1. Write to log
            dbcl.WriteToFile("User :" + lbl_loginusername1.Text + " Signout Successfully");

            // 2. Execute DB updates BEFORE destroying the session.
            // While impersonating, presence is the original authenticated user.
            string presenceLoginId;
            string presenceWorkman;
            ImpersonationAudit.GetLogoutPresenceIdentity(Session, out presenceLoginId, out presenceWorkman);
            if (!string.IsNullOrEmpty(presenceWorkman) && !string.IsNullOrEmpty(presenceLoginId))
            {
                dbcl.UPDT_EmpMuster_LogoutInfo(presenceWorkman, presenceLoginId);
            }

            // 3. Finalize logout (This will clear sessions and redirect)
            LogoutUser(presenceLoginId);
        }

        private void BindAnnouncePrompt()
        {
            pnlAnnounce.Visible = false;
            phAnnounceSurvey.Controls.Clear();
            if (!AnnounceStore.TablesReady()) return;
            if (Session["WORKMAN"] == null) return;
            System.Data.DataRow campaign = AnnounceStore.NextPrompt(Session["WORKMAN"].ToString());
            if (campaign == null) return;
            int id = Convert.ToInt32(campaign["Id"]);
            AnnounceStore.MarkSeen(id, Session["WORKMAN"].ToString());
            hidAnnounceId.Value = id.ToString();
            lblAnnounceTitle.Text = Convert.ToString(campaign["Title"]);
            lblAnnounceMeta.Text = Convert.ToString(campaign["Priority"]) + " · " + Convert.ToString(campaign["ResponseMode"]);
            litAnnounceBody.Text = AnnounceStore.SanitizeHtml(Convert.ToString(campaign["BodyHtml"]));
            string mode = Convert.ToString(campaign["ResponseMode"]);
            bool allowRemind = Convert.ToBoolean(campaign["AllowRemind"]);
            btnAnnounceOnDuty.Visible = string.Equals(mode, AnnounceStore.ModeOnDutyThenAck, StringComparison.OrdinalIgnoreCase);
            btnAnnounceRemind.Visible = allowRemind;
            ddlAnnounceSnooze.Visible = allowRemind;
            btnAnnounceAck.Visible = !string.Equals(mode, AnnounceStore.ModeReadOnly, StringComparison.OrdinalIgnoreCase);
            if (string.Equals(mode, AnnounceStore.ModeReadOnly, StringComparison.OrdinalIgnoreCase))
            {
                btnAnnounceAck.Visible = true;
                btnAnnounceAck.Text = "Close";
            }
            if (string.Equals(Convert.ToString(campaign["CampaignType"]), AnnounceStore.TypeSurvey, StringComparison.OrdinalIgnoreCase)
                || string.Equals(mode, AnnounceStore.ModeSurveySubmit, StringComparison.OrdinalIgnoreCase))
            {
                BindAnnounceSurvey(id);
            }
            pnlAnnounce.Visible = true;
        }

        private void BindAnnounceSurvey(int campaignId)
        {
            System.Data.DataTable questions = AnnounceStore.Questions(campaignId);
            for (int i = 0; i < questions.Rows.Count; i++)
            {
                int qid = Convert.ToInt32(questions.Rows[i]["Id"]);
                string type = Convert.ToString(questions.Rows[i]["QuestionType"]);
                phAnnounceSurvey.Controls.Add(new System.Web.UI.LiteralControl("<div style=\"margin-top:10px;\"><strong>" + HttpUtility.HtmlEncode(Convert.ToString(questions.Rows[i]["QuestionText"])) + "</strong><br/>"));
                if (string.Equals(type, "Text", StringComparison.OrdinalIgnoreCase))
                {
                    System.Web.UI.WebControls.TextBox txt = new System.Web.UI.WebControls.TextBox();
                    txt.ID = "ann_q_" + qid.ToString();
                    txt.CssClass = "form-control";
                    txt.TextMode = System.Web.UI.WebControls.TextBoxMode.MultiLine;
                    phAnnounceSurvey.Controls.Add(txt);
                }
                else if (string.Equals(type, "Multi", StringComparison.OrdinalIgnoreCase))
                {
                    System.Web.UI.WebControls.CheckBoxList cbl = new System.Web.UI.WebControls.CheckBoxList();
                    cbl.ID = "ann_q_" + qid.ToString();
                    cbl.CssClass = "form-control";
                    System.Data.DataTable options = AnnounceStore.Options(qid);
                    for (int o = 0; o < options.Rows.Count; o++)
                        cbl.Items.Add(Convert.ToString(options.Rows[o]["OptionText"]));
                    phAnnounceSurvey.Controls.Add(cbl);
                }
                else
                {
                    System.Web.UI.WebControls.DropDownList ddl = new System.Web.UI.WebControls.DropDownList();
                    ddl.ID = "ann_q_" + qid.ToString();
                    ddl.CssClass = "form-control";
                    ddl.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select --", ""));
                    if (string.Equals(type, "YesNo", StringComparison.OrdinalIgnoreCase))
                    {
                        ddl.Items.Add("Yes");
                        ddl.Items.Add("No");
                    }
                    else
                    {
                        System.Data.DataTable options = AnnounceStore.Options(qid);
                        for (int o = 0; o < options.Rows.Count; o++)
                            ddl.Items.Add(Convert.ToString(options.Rows[o]["OptionText"]));
                    }
                    phAnnounceSurvey.Controls.Add(ddl);
                }
                phAnnounceSurvey.Controls.Add(new System.Web.UI.LiteralControl("</div>"));
            }
        }

        private System.Collections.Generic.Dictionary<int, string> ReadAnnounceAnswers()
        {
            System.Collections.Generic.Dictionary<int, string> answers = new System.Collections.Generic.Dictionary<int, string>();
            int campaignId;
            if (!int.TryParse(hidAnnounceId.Value, out campaignId)) return answers;
            System.Data.DataTable questions = AnnounceStore.Questions(campaignId);
            for (int i = 0; i < questions.Rows.Count; i++)
            {
                int qid = Convert.ToInt32(questions.Rows[i]["Id"]);
                string suffix = "ann_q_" + qid.ToString();
                string value = "";
                string[] keys = Request.Form.AllKeys;
                if (keys != null)
                {
                    for (int k = 0; k < keys.Length; k++)
                    {
                        if (keys[k] != null && keys[k].EndsWith(suffix, StringComparison.Ordinal))
                        {
                            value = Request.Form[keys[k]];
                            break;
                        }
                    }
                }
                answers[qid] = value ?? "";
            }
            return answers;
        }

        private System.Web.UI.Control FindAnnounceControl(System.Web.UI.Control parent, string id)
        {
            if (parent == null) return null;
            if (string.Equals(parent.ID, id, StringComparison.Ordinal)) return parent;
            for (int i = 0; i < parent.Controls.Count; i++)
            {
                System.Web.UI.Control found = FindAnnounceControl(parent.Controls[i], id);
                if (found != null) return found;
            }
            return null;
        }

        private void ApplyAnnounceAction(string action, int remindMinutes)
        {
            int campaignId;
            if (!int.TryParse(hidAnnounceId.Value, out campaignId) || Session["WORKMAN"] == null)
                return;
            string error = AnnounceStore.ApplyAction(campaignId, Session["WORKMAN"].ToString(), action, remindMinutes, ReadAnnounceAnswers());
            if (!string.IsNullOrEmpty(error))
            {
                lblAnnounceMsg.Text = error;
                RestoreAnnouncePrompt();
                return;
            }
            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void RestoreAnnouncePrompt()
        {
            pnlAnnounce.Visible = false;
            phAnnounceSurvey.Controls.Clear();
            if (!AnnounceStore.TablesReady()) return;
            int id;
            if (!int.TryParse(hidAnnounceId.Value, out id) || id <= 0) return;
            System.Data.DataRow campaign = AnnounceStore.Campaign(id);
            if (campaign == null) return;
            if (!string.Equals(Convert.ToString(campaign["Status"]), AnnounceStore.StatusLive, StringComparison.OrdinalIgnoreCase)) return;
            lblAnnounceTitle.Text = Convert.ToString(campaign["Title"]);
            lblAnnounceMeta.Text = Convert.ToString(campaign["Priority"]) + " · " + Convert.ToString(campaign["ResponseMode"]);
            litAnnounceBody.Text = AnnounceStore.SanitizeHtml(Convert.ToString(campaign["BodyHtml"]));
            string mode = Convert.ToString(campaign["ResponseMode"]);
            bool allowRemind = Convert.ToBoolean(campaign["AllowRemind"]);
            btnAnnounceOnDuty.Visible = string.Equals(mode, AnnounceStore.ModeOnDutyThenAck, StringComparison.OrdinalIgnoreCase);
            btnAnnounceRemind.Visible = allowRemind;
            ddlAnnounceSnooze.Visible = allowRemind;
            btnAnnounceAck.Visible = !string.Equals(mode, AnnounceStore.ModeReadOnly, StringComparison.OrdinalIgnoreCase);
            if (string.Equals(mode, AnnounceStore.ModeReadOnly, StringComparison.OrdinalIgnoreCase))
            {
                btnAnnounceAck.Visible = true;
                btnAnnounceAck.Text = "Close";
            }
            if (string.Equals(Convert.ToString(campaign["CampaignType"]), AnnounceStore.TypeSurvey, StringComparison.OrdinalIgnoreCase)
                || string.Equals(mode, AnnounceStore.ModeSurveySubmit, StringComparison.OrdinalIgnoreCase))
            {
                BindAnnounceSurvey(id);
            }
            pnlAnnounce.Visible = true;
        }

        protected void btnAnnounceOnDuty_Click(object sender, EventArgs e)
        {
            ApplyAnnounceAction(AnnounceStore.ActionOnDuty, 0);
        }

        protected void btnAnnounceRemind_Click(object sender, EventArgs e)
        {
            int minutes;
            int.TryParse(ddlAnnounceSnooze.SelectedValue, out minutes);
            ApplyAnnounceAction(AnnounceStore.ActionRemind, minutes);
        }

        protected void btnAnnounceAck_Click(object sender, EventArgs e)
        {
            int campaignId;
            if (int.TryParse(hidAnnounceId.Value, out campaignId))
            {
                System.Data.DataRow campaign = AnnounceStore.Campaign(campaignId);
                if (campaign != null && string.Equals(Convert.ToString(campaign["ResponseMode"]), AnnounceStore.ModeReadOnly, StringComparison.OrdinalIgnoreCase))
                {
                    AnnounceStore.MarkSeen(campaignId, Session["WORKMAN"].ToString());
                    Response.Redirect(Request.RawUrl, false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
            ApplyAnnounceAction(AnnounceStore.ActionAck, 0);
        }

        protected void LogoutUser(string presenceLoginId)
        {
            try
            {
                // Update User Audit Table
                dbcl.SPreturn_dt(
                    @"UPDATE tbl_UserLoginAudit
                      SET LogoutTime = GETDATE()
                      WHERE SessionID=@SID AND LogoutTime IS NULL",
                    new SqlParameter[]
                    {
                        new SqlParameter("@SID", Session.SessionID)
                    });

                // Update Muster Table Logout Status for the original user while impersonating.
                if (!string.IsNullOrEmpty(presenceLoginId))
                {
                    dbcl.SPreturn_dt(
                        "UPDATE tbl_Employee_Mustertable SET LastLogout=GETDATE(), LoginStatus=0 WHERE LoginID=@ID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@ID", presenceLoginId)
                        });
                }
            }
            catch (Exception ex)
            {
                // If a DB error occurs during logout, we still want to ensure the user is logged out below
                dbcl.WriteToFile("Logout DB Error: " + ex.Message);
            }
            finally
            {
                // 4. Destroy ALL session keys instantly (No need to clear them 1-by-1)
                Session.Clear();
                Session.Abandon();
                Response.Redirect("~/login.aspx", false);
            }
        }
    }
}