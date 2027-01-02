using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication1.bussiness.production
{
    /// <summary>
    /// CR-FY2627Q4-010: V2 IN/OUT inbox CreatedDate window.
    /// Default remains 3 days. An active tlb_Backdate_Exceptions row may widen
    /// the window to Max_Backdate_Days so HR can punch jobs created under that
    /// backdate grant. Never narrows the frozen 3-day inbox.
    /// </summary>
    public static class JobInboxWindow
    {
        public const int DefaultInboxDays = 3;

        public static int GetInboxDays(string workman)
        {
            int days = DefaultInboxDays;
            if (string.IsNullOrWhiteSpace(workman))
            {
                return days;
            }

            try
            {
                string constr = ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(Max_Backdate_Days, @DefaultDays) FROM tlb_Backdate_Exceptions WHERE Employee_Workman = @Workman AND IsActive = 1",
                        conn))
                    {
                        cmd.Parameters.Add("@DefaultDays", SqlDbType.Int).Value = DefaultInboxDays;
                        cmd.Parameters.Add("@Workman", SqlDbType.NVarChar, 50).Value = workman.Trim();
                        object res = cmd.ExecuteScalar();
                        int dbLimit;
                        if (res != null && res != DBNull.Value && int.TryParse(res.ToString(), out dbLimit) && dbLimit > days)
                        {
                            days = dbLimit;
                        }
                    }
                }
            }
            catch
            {
                days = DefaultInboxDays;
            }

            return days;
        }
    }
}
