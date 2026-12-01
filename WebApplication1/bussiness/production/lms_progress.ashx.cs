/* When: 2026-12-01 | Why: Correct adjudicated eLMS P1 security and progress-integrity defects | What: Encode learner-facing question text and derive progress mode from persisted topic/player configuration instead of trusting client input. */
using System;
using System.Data;
using System.Web;
using System.Web.SessionState;

namespace WebApplication1.bussiness.production
{
    public class lms_progress : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                context.Response.Write("{\"ok\":false,\"message\":\"POST required.\"}");
                return;
            }
            Uri referrer = context.Request.UrlReferrer;
            if (referrer == null || !string.Equals(referrer.Host, context.Request.Url.Host, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 403;
                context.Response.Write("{\"ok\":false,\"message\":\"Open the lesson page first.\"}");
                return;
            }
            if (context.Session == null || context.Session["WORKMAN"] == null)
            {
                context.Response.StatusCode = 401;
                context.Response.Write("{\"ok\":false,\"message\":\"Sign in again.\"}");
                return;
            }

            int topicId;
            int reported;
            int.TryParse(context.Request.Form["topic"], out topicId);
            int.TryParse(context.Request.Form["progress"], out reported);
            string requestedMode = context.Request.Form["mode"] ?? "";
            string workman = context.Session["WORKMAN"].ToString().Trim();
            DataRow topic = LmsStore.LearnerTopic(workman, topicId);
            string persistedMode = topic == null
                ? string.Empty
                : LmsStore.PlayerKind(Convert.ToString(topic["ContentType"]), Convert.ToString(topic["ContentUrl"]));
            if (!string.Equals(requestedMode, persistedMode, StringComparison.OrdinalIgnoreCase))
            {
                requestedMode = persistedMode;
            }
            LmsMilestoneResult result = LmsStore.RecordMilestone(workman, topicId, requestedMode, reported);
            bool ok = string.IsNullOrEmpty(result.Message);
            context.Response.Write("{\"ok\":" + (ok ? "true" : "false")
                + ",\"progress\":" + result.Progress.ToString()
                + ",\"complete\":" + (result.Complete ? "true" : "false")
                + ",\"message\":\"" + JsonEscape(result.Message) + "\"}");
        }

        public bool IsReusable
        {
            get { return false; }
        }

        private static string JsonEscape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
