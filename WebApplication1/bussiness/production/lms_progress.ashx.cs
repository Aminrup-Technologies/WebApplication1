/* When: 2026-12-02 | Why: Bind LMS state-changing requests to the authenticated session to mitigate CSRF. | What: Added session-bound ViewState protection and a cryptographically random session token for progress requests without changing LMS business behavior. */
/* When: 2026-12-01 | Why: Correct adjudicated eLMS P1 security and progress-integrity defects | What: Encode learner-facing question text and derive progress mode from persisted topic/player configuration instead of trusting client input. */
using System;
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
            string submittedToken = context.Request.Form["token"];
            string expectedToken = context.Session[SessionKeys.LmsProgressToken] as string;
            if (string.IsNullOrEmpty(submittedToken) || string.IsNullOrEmpty(expectedToken) || !SameToken(submittedToken, expectedToken))
            {
                context.Response.StatusCode = 403;
                context.Response.Write("{\"ok\":false,\"message\":\"Request was rejected.\"}");
                return;
            }

            int topicId;
            int reported;
            int.TryParse(context.Request.Form["topic"], out topicId);
            int.TryParse(context.Request.Form["progress"], out reported);
            string requestedMode = context.Request.Form["mode"] ?? "";
            string workman = context.Session["WORKMAN"].ToString().Trim();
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

        private static bool SameToken(string submitted, string expected)
        {
            int difference = submitted.Length ^ expected.Length;
            int limit = expected.Length;
            for (int i = 0; i < limit; i++)
            {
                char left = i < submitted.Length ? submitted[i] : '\0';
                difference |= left ^ expected[i];
            }
            return difference == 0;
        }
    }
}
