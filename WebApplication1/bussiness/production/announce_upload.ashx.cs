using System;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace WebApplication1.bussiness.production
{
    public class announce_upload : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            if (!AnnounceStore.CanAdminister())
            {
                context.Response.StatusCode = 403;
                context.Response.Write("{\"ok\":false}");
                return;
            }
            if (context.Request.Files.Count == 0)
            {
                context.Response.Write("{\"ok\":false}");
                return;
            }
            HttpPostedFile file = context.Request.Files[0];
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif" && ext != ".webp")
            {
                context.Response.Write("{\"ok\":false}");
                return;
            }
            string folder = context.Server.MapPath("~/erp_images/Announcements");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string name = Guid.NewGuid().ToString("N") + ext;
            file.SaveAs(Path.Combine(folder, name));
            string url = VirtualPathUtility.ToAbsolute("~/erp_images/Announcements/" + name);
            context.Response.Write("{\"ok\":true,\"url\":\"" + url + "\"}");
        }
    }
}
