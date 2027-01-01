using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace WebApplication1.bussiness.production
{
    public static class EmployeePickerStore
    {
        public static DataTable Search(string query)
        {
            string text = (query ?? "").Trim();
            if (text.Length == 0) return EmptyTable();
            if (text.Length > 40) text = text.Substring(0, 40);

            string like = "%" + EscapeLike(text) + "%";
            return Query(@"SELECT TOP 25 WorkmanSL, FullName, WorkStatus
FROM dbo.tbl_Employee_Mustertable
WHERE WorkmanSL LIKE @Like OR FullName LIKE @Like
ORDER BY CASE WHEN WorkmanSL = @Exact THEN 0 ELSE 1 END, WorkmanSL",
                StrParam("@Like", like),
                StrParam("@Exact", text));
        }

        public static DataTable Resolve(string csv)
        {
            List<string> codes = SplitCodes(csv);
            if (codes.Count == 0) return EmptyTable();

            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT WorkmanSL, FullName, WorkStatus FROM dbo.tbl_Employee_Mustertable WHERE WorkmanSL IN (");
            List<SqlParameter> parameters = new List<SqlParameter>();
            for (int i = 0; i < codes.Count; i++)
            {
                if (i > 0) sql.Append(",");
                string name = "@C" + i.ToString();
                sql.Append(name);
                parameters.Add(StrParam(name, codes[i]));
            }
            sql.Append(") ORDER BY WorkmanSL");
            return Query(sql.ToString(), parameters.ToArray());
        }

        public static List<string> SplitCodes(string csv)
        {
            List<string> codes = new List<string>();
            if (string.IsNullOrWhiteSpace(csv)) return codes;
            string[] parts = csv.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string code = parts[i].Trim();
                if (code.Length == 0) continue;
                if (code.Length > 50) code = code.Substring(0, 50);
                bool exists = false;
                for (int j = 0; j < codes.Count; j++)
                {
                    if (string.Equals(codes[j], code, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists) codes.Add(code);
                if (codes.Count >= 50) break;
            }
            return codes;
        }

        private static string EscapeLike(string value)
        {
            return value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private static DataTable EmptyTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("WorkmanSL");
            table.Columns.Add("FullName");
            table.Columns.Add("WorkStatus");
            return table;
        }

        private static SqlParameter StrParam(string name, object value)
        {
            if (value == null || value == DBNull.Value) return new SqlParameter(name, DBNull.Value);
            return new SqlParameter(name, Convert.ToString(value));
        }

        private static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(DB_Utility_OH4Y.cnnString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    for (int i = 0; i < parameters.Length; i++) cmd.Parameters.Add(parameters[i]);
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}
