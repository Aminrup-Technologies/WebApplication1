/* When: 2026-10-05 | Why: Restore the established legacy Bank Sheet export contract without changing payroll/business behavior | What: Restored the existing legacy export pathway and preserved the established bank-sheet format, structure, and presentation. */
/* When: 2026-11-03 | Why: Restore approved bank-sheet compatibility and prevent invalid exports. | What: Restore established bank-facing headers/layout, preserve account text formatting, and restrict export enablement to valid generated results. */
/* When: 2026-11-25 | Why: Prevent client-tampered bank-sheet exports. | What: Regenerate authoritative export HTML from the validated server-side payroll query and close the bank-sheet table structure. */
/* When: 2026-12-04 | Why: Support bank portals that require Excel, CSV, or TXT uploads. | What: Add multi-format authoritative export from a shared payroll DataTable (xls/csv/txt). */
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1.bussiness.production
{
    public partial class generate_banksheets : System.Web.UI.Page
    {
        private const string DebitAccountNo = "38233797214";

        private static readonly string[] BankSheetColumns =
        {
            "SL NO",
            "WL SO",
            "DEBIT ACCOUNT NO",
            "BENEFICIARY NAME",
            "CREDIT ACC NO",
            "BANK NAME",
            "IFSC CODE",
            "BRANCH NAME",
            "AMOUNT"
        };

        DB_Utility_OH4Y dbcl = new DB_Utility_OH4Y();

        int bankSheetRow;

        public static string state = string.Empty;
        public static string region = string.Empty;
        public static string comp = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!HasRequiredSession())
                {
                    Response.Redirect("~/login.aspx");
                }
                else
                {
                    ResolveAuthorizedContext();

                    string CmdString3 = "select Company_Name, Company_Code from tlb_workregion_company where Country_Code = 'IN' and State_Code ='" + state + "' and Work_Region_Code = '" + region + "' order by Id ";
                    BindCompany(CmdString3);

                    dbcl.BindMonthAndYearDropdowns(DDL_Month, DDL_Year);

                    SetExportControlsEnabled(false);
                }
            }
        }

        private bool HasRequiredSession()
        {
            return Session["USERID"] != null
                && Session["RolePermissionDB"] != null
                && Session["UserRoleDB"] != null
                && Session["USERNAME"] != null
                && Session["WORKMAN"] != null
                && Session["REGION"] != null;
        }

        private void ResolveAuthorizedContext()
        {
            if (Session["Changer"] != null)
            {
                string[] retrievedArray = (string[])Session["Changer"];
                region = retrievedArray[1].ToString();
                comp = retrievedArray[2].ToString();
                state = retrievedArray[0].ToString();
                Session["Changer"] = null;
                Session["Changer"] = retrievedArray;
            }
            else
            {
                region = Session["REGION"].ToString();
                comp = Session["COMPANY_CODE"].ToString();
                state = Session["STATE"].ToString();
                string[] Bindervalue = { state, region, comp, "1" };
                Session["Changer"] = null;
                Session["Changer"] = Bindervalue;
            }
        }

        private void SetExportControlsEnabled(bool enabled)
        {
            btnExport.Enabled = enabled;
            DDL_ExportFormat.Enabled = enabled;
        }

        private void BindCompany(string CmdString)
        {
            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand Cmd = new SqlCommand(CmdString, dbcl.Conn);
            Cmd.CommandType = CommandType.Text;
            DDL_Company.DataSource = Cmd.ExecuteReader();
            DDL_Company.DataTextField = "Company_Name";
            DDL_Company.DataValueField = "Company_Code";
            DDL_Company.DataBind();
            DDL_Company.Items.Insert(0, "Please Select Option");
            dbcl.DisconnectDb();
        }

        private string BuildBankSheetSelection(string year, string month, int reportTypeIndex, string workRegion)
        {
            return year + "|" + month + "|" + reportTypeIndex + "|" + workRegion;
        }

        private bool TryGetCurrentBankSheetSelection(out string year, out string monthValue, out int reportTypeIndex, out string selectionKey)
        {
            year = null;
            monthValue = null;
            reportTypeIndex = 0;
            selectionKey = null;

            if (DDL_Year.SelectedItem == null || DDL_Month.SelectedItem == null || DDL_ReportType.SelectedItem == null)
                return false;

            year = DDL_Year.SelectedItem.Text;
            monthValue = DDL_Month.SelectedValue;
            reportTypeIndex = DDL_ReportType.SelectedIndex;
            if (reportTypeIndex != 1 && reportTypeIndex != 2)
                return false;

            selectionKey = BuildBankSheetSelection(year, monthValue, reportTypeIndex, region);
            return true;
        }

        private static DataTable CreateBankSheetTable()
        {
            DataTable table = new DataTable();
            foreach (string column in BankSheetColumns)
                table.Columns.Add(column, typeof(string));
            return table;
        }

        private DataTable LoadAuthoritativeBankSheet(string year, string month, int reportTypeIndex, string workRegion)
        {
            bankSheetRow = 0;
            DataTable table = CreateBankSheetTable();

            if (reportTypeIndex != 1 && reportTypeIndex != 2)
                return table;

            string amountColumn = reportTypeIndex == 1 ? "b.NetPayFinal" : "b.NetPay2";
            string cmdString =
                "select ROW_NUMBER() OVER (ORDER BY b.Id) AS SrNo, b.WorkmanSL as WorkmanSL, " +
                DebitAccountNo + " as CreditAccount, b.FullName, " +
                "ISNULL((a.Payment_Account), 'N/A') as Payment_Account, " +
                "ISNULL((a.Payment_Bank), 'N/A') as Payment_Bank, " +
                "ISNULL((a.Payment_IFSC), 'N/A') as Payment_IFSC, " +
                "ISNULL((a.BankBranch), 'N/A') as BankBranch, " +
                amountColumn + " as Amount " +
                "from tbl_Employee_Mustertable a, tbl_trialpayroll b " +
                "where b.WorkmanSL = a.WorkmanSL and b.SalaryYear='" + year + "' and b.SalaryMonth='" + month +
                "' and b.WorkRegion='" + workRegion + "' and b.ViewMode=1 and b.DeleteMode=0 order by b.Id";

            dbcl.Sqlconnection();
            dbcl.ConnectDb();
            SqlCommand cmd = new SqlCommand(cmdString, dbcl.Conn);
            cmd.CommandType = CommandType.Text;
            using (SqlDataReader re = cmd.ExecuteReader())
            {
                while (re.Read())
                {
                    bankSheetRow++;
                    DataRow row = table.NewRow();
                    row["SL NO"] = re["SrNo"].ToString();
                    row["WL SO"] = re["WorkmanSL"].ToString();
                    row["DEBIT ACCOUNT NO"] = DebitAccountNo;
                    row["BENEFICIARY NAME"] = re["FullName"].ToString();
                    row["CREDIT ACC NO"] = re["Payment_Account"].ToString();
                    row["BANK NAME"] = re["Payment_Bank"].ToString();
                    row["IFSC CODE"] = re["Payment_IFSC"].ToString();
                    row["BRANCH NAME"] = re["BankBranch"].ToString();
                    row["AMOUNT"] = re["Amount"].ToString();
                    table.Rows.Add(row);
                }
            }

            return table;
        }

        private static string BuildBankSheetHtml(DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder();
            sb.Append("<table width='100%' style='border-collapse:collapse;'><tr>");
            foreach (string column in BankSheetColumns)
            {
                string width = column == "SL NO" || column == "WL SO" || column == "AMOUNT" ? "2%" : "5%";
                if (column == "CREDIT ACC NO") width = "8%";
                if (column == "BENEFICIARY NAME") width = "4%";
                sb.Append("<td width='").Append(width)
                    .Append("' style='background-color:#92d050; border:1px solid #595959; font:normal 12px/12px Century Gothic; font-weight: bold; padding:10px 0px 10px 0px;' align='center'>")
                    .Append(column)
                    .Append("</td>");
            }
            sb.Append("</tr>");

            foreach (DataRow row in table.Rows)
            {
                sb.Append("<tr>");
                AppendHtmlCell(sb, row["SL NO"], false);
                AppendHtmlCell(sb, row["WL SO"], false);
                AppendHtmlCell(sb, row["DEBIT ACCOUNT NO"], true);
                AppendHtmlCell(sb, row["BENEFICIARY NAME"], false);
                AppendHtmlCell(sb, row["CREDIT ACC NO"], true);
                AppendHtmlCell(sb, row["BANK NAME"], false);
                AppendHtmlCell(sb, row["IFSC CODE"], true);
                AppendHtmlCell(sb, row["BRANCH NAME"], false);
                AppendHtmlCell(sb, row["AMOUNT"], false);
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            return sb.ToString();
        }

        private static void AppendHtmlCell(StringBuilder sb, object value, bool asText)
        {
            string textFormat = asText ? " mso-number-format:\\@;" : string.Empty;
            sb.Append("<td style='border:1px solid #595959; font:normal 12px/12px Century Gothic; font-weight: bold; padding:10px 0px 10px 0px;")
                .Append(textFormat)
                .Append("' align='center'>")
                .Append(value == null || value == DBNull.Value ? string.Empty : value.ToString())
                .Append("</td>");
        }

        private static string BuildBankSheetDelimited(DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < BankSheetColumns.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(EscapeCsvField(BankSheetColumns[i]));
            }
            sb.Append("\r\n");

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < BankSheetColumns.Length; i++)
                {
                    if (i > 0) sb.Append(',');
                    object value = row[BankSheetColumns[i]];
                    sb.Append(EscapeCsvField(value == null || value == DBNull.Value ? string.Empty : value.ToString()));
                }
                sb.Append("\r\n");
            }

            return sb.ToString();
        }

        private static string EscapeCsvField(string value)
        {
            if (value == null)
                value = string.Empty;

            bool mustQuote = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
            if (!mustQuote)
                return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private string BuildExportFileName(string extension)
        {
            string month = DDL_Month.SelectedItem.Text;
            string yearText = DDL_Year.SelectedItem.Text;
            return "BankSheet_" + region + "_" + month + "_" + yearText + "." + extension;
        }

        private void WriteDownload(string content, string contentType, string fileName)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "utf-8";
            Response.ContentEncoding = Encoding.UTF8;
            Response.ContentType = contentType;
            Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
            if (contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
                || contentType.IndexOf("csv", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            }
            Response.Output.Write(content);
            Response.Flush();
            Response.End();
        }

        protected void btn_submit_Click(object sender, EventArgs e)
        {
            if (!HasRequiredSession())
            {
                SetExportControlsEnabled(false);
                ViewState["BankSheetSelection"] = null;
                Response.Redirect("~/login.aspx");
                return;
            }

            ResolveAuthorizedContext();

            string current_year = DDL_Year.SelectedItem.Text.ToString();
            string current_month2 = DDL_Month.SelectedValue.ToString();

            DataTable table = null;
            string html = string.Empty;
            if (DDL_ReportType.SelectedIndex == 1 || DDL_ReportType.SelectedIndex == 2)
            {
                table = LoadAuthoritativeBankSheet(current_year, current_month2, DDL_ReportType.SelectedIndex, region);
                html = BuildBankSheetHtml(table);
            }

            lblTotalData.Text = html;
            bool hasRows = table != null && table.Rows.Count > 0;
            SetExportControlsEnabled(hasRows);
            ViewState["BankSheetSelection"] = hasRows
                ? BuildBankSheetSelection(current_year, current_month2, DDL_ReportType.SelectedIndex, region)
                : null;
        }

        protected void btn_excelexport_Click(object sender, EventArgs e)
        {
            if (!HasRequiredSession())
            {
                SetExportControlsEnabled(false);
                ViewState["BankSheetSelection"] = null;
                Response.Redirect("~/login.aspx");
                return;
            }

            ResolveAuthorizedContext();

            string year;
            string monthValue;
            int reportTypeIndex;
            string currentSelection;
            string storedSelection = ViewState["BankSheetSelection"] as string;

            if (!btnExport.Enabled
                || !TryGetCurrentBankSheetSelection(out year, out monthValue, out reportTypeIndex, out currentSelection)
                || string.IsNullOrEmpty(storedSelection)
                || storedSelection != currentSelection)
            {
                SetExportControlsEnabled(false);
                ViewState["BankSheetSelection"] = null;
                return;
            }

            DataTable table = LoadAuthoritativeBankSheet(year, monthValue, reportTypeIndex, region);
            if (table == null || table.Rows.Count == 0)
            {
                SetExportControlsEnabled(false);
                ViewState["BankSheetSelection"] = null;
                lblTotalData.Text = string.Empty;
                return;
            }

            // Keep on-screen grid aligned with the authoritative export payload.
            string exportHtml = BuildBankSheetHtml(table);
            lblTotalData.Text = exportHtml;

            string format = DDL_ExportFormat.SelectedValue;
            if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
            {
                WriteDownload(BuildBankSheetDelimited(table), "text/csv", BuildExportFileName("csv"));
                return;
            }

            if (string.Equals(format, "txt", StringComparison.OrdinalIgnoreCase))
            {
                WriteDownload(BuildBankSheetDelimited(table), "text/plain", BuildExportFileName("txt"));
                return;
            }

            // Default / Excel: preserve established bank-facing HTML .xls layout.
            WriteDownload(exportHtml, "application/vnd.ms-excel", BuildExportFileName("xls"));
        }

        protected void btn_reset_Click(object sender, EventArgs e)
        {
            Response.Redirect("generate_banksheets.aspx");
        }

        protected void btn_cancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("pyrl_managedashbrd.aspx");
        }
    }
}
