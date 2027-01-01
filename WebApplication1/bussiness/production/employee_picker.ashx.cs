using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.SessionState;

namespace WebApplication1.bussiness.production
{
    public class employee_picker : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            if (!AuthorizationService.IsAuthenticated(context.Session))
            {
                context.Response.StatusCode = 401;
                context.Response.Write("{\"ok\":false,\"items\":[]}");
                return;
            }

            string codes = context.Request["codes"];
            DataTable table;
            if (!string.IsNullOrWhiteSpace(codes))
                table = EmployeePickerStore.Resolve(codes);
            else
                table = EmployeePickerStore.Search(context.Request["q"]);

            StringBuilder json = new StringBuilder();
            json.Append("{\"ok\":true,\"items\":[");
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if (i > 0) json.Append(",");
                json.Append("{\"workman\":\"");
                json.Append(Json(Convert.ToString(table.Rows[i]["WorkmanSL"])));
                json.Append("\",\"name\":\"");
                json.Append(Json(Convert.ToString(table.Rows[i]["FullName"])));
                json.Append("\",\"status\":\"");
                json.Append(Json(Convert.ToString(table.Rows[i]["WorkStatus"])));
                json.Append("\"}");
            }
            json.Append("]}");
            context.Response.Write(json.ToString());
        }

        private static string Json(string value)
        {
            if (value == null) return "";
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }
    }
}
