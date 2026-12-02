/* When: 2026-12-02 | Why: Operators listed in SwitchUserAuthorizedUsers must switch to any Active employee without a second Targets CSV. | What: Empty SwitchUserAuthorizedTargets (or exactly *) allows any non-blank Active target; a non-empty CSV still restricts to listed WorkmanSLs. */
/* When: 2026-11-27 | Why: J1 must be able to switch to any Active employee without listing every WorkmanSL. | What: A SwitchUserAuthorizedTargets value of exactly * authorizes every non-blank target. An empty list still authorizes nobody. */
/* When: 2026-10-08 | Why: Correct Switch User target authorization and impersonation logout identity handling without changing the existing architecture. | What: Enforce configured target employee-code allowlisting at search and execution boundaries and align homepage logout presence handling with the existing original-user impersonation path. */
/* When: 2026-09-29 | Why: SU-P1-02 — logout while impersonating must update presence for the original authenticated user, and both logout pages must share that rule. | What: GetLogoutPresenceIdentity returns ORIGINAL_USERID and ORIGINAL_WORKMAN when IS_IMPERSONATING is set and both snapshot values are present; otherwise it returns the effective USERID and WORKMAN. */
/*
 * WHEN: 2026-09-06
 * WHY: PR #89 impersonation audit foundation; PR #90 adds the restore-gate helper.
 * WHAT: Dedicated IMPERSONATE / IMPERSONATE_RETURN writers against tbl_UserLoginAudit (LoginResult),
 *       snapshot helpers for ORIGINAL_* Session keys, IsOriginalIdentityCaptured (all six ORIGINAL_*
 *       keys must be present), and IsImpersonating / CanImpersonate / CanReturnFromImpersonation guards.
 *       Existing login InsertLoginAudit is untouched.
 */

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;

namespace WebApplication1.bussiness.production
{
    public static class ImpersonationAudit
    {
        public const string EventImpersonate = "IMPERSONATE";
        public const string EventImpersonateReturn = "IMPERSONATE_RETURN";
        public const string OutcomeSuccess = "SUCCESS";
        public const string OutcomeFailure = "FAILURE";
        public const string AuthorizedUsersAppSetting = "SwitchUserAuthorizedUsers";
        public const string AuthorizedTargetsAppSetting = "SwitchUserAuthorizedTargets";
        public const string AnyTargetToken = "*";
        public const string AdminUserType = "Admin";

        public static Guid NewCorrelationId()
        {
            return Guid.NewGuid();
        }

        public static bool IsImpersonating(HttpSessionState session)
        {
            if (session == null) return false;
            object flag = session[SessionKeys.IsImpersonating];
            if (flag is bool) return (bool)flag;
            if (flag == null || flag == DBNull.Value) return false;
            string text = flag.ToString().Trim();
            return text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        public static bool CanImpersonate(HttpSessionState session)
        {
            if (session == null) return false;
            if (IsImpersonating(session)) return false;
            if (string.IsNullOrWhiteSpace(Read(session, SessionKeys.UserID))) return false;
            if (string.IsNullOrWhiteSpace(Read(session, SessionKeys.WorkmanSL))) return false;
            return IsWorkmanAuthorized(Read(session, SessionKeys.WorkmanSL));
        }

        public static bool AllowsAnySwitchTarget()
        {
            string[] codes = ReadAllowlistCodes(AuthorizedTargetsAppSetting);
            if (codes.Length == 0) return true;
            return codes.Length == 1 && string.Equals(codes[0], AnyTargetToken, StringComparison.Ordinal);
        }

        public static bool IsTargetWorkmanAuthorized(string workmanSL)
        {
            if (string.IsNullOrWhiteSpace(workmanSL)) return false;
            if (AllowsAnySwitchTarget()) return true;
            return IsCodeOnAllowlist(workmanSL, AuthorizedTargetsAppSetting);
        }

        internal static string[] ReadAllowlistCodes(string appSettingKey)
        {
            string csv = ConfigurationManager.AppSettings[appSettingKey];
            if (string.IsNullOrEmpty(csv)) return new string[0];

            string[] parts = csv.Split(',');
            List<string> codes = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string code = parts[i].Trim();
                if (code.Length == 0) continue;

                bool seen = false;
                for (int j = 0; j < codes.Count; j++)
                {
                    if (string.Equals(codes[j], code, StringComparison.OrdinalIgnoreCase))
                    {
                        seen = true;
                        break;
                    }
                }
                if (!seen) codes.Add(code);
            }
            return codes.ToArray();
        }

        public static bool IsOriginalIdentityCaptured(HttpSessionState session)
        {
            if (session == null) return false;
            return HasRequired(session, SessionKeys.OriginalUserID)
                && HasRequired(session, SessionKeys.OriginalWorkmanSL)
                && HasRequired(session, SessionKeys.OriginalUserName)
                && HasRequired(session, SessionKeys.OriginalUserType)
                && HasRequired(session, SessionKeys.OriginalUserRoleDB)
                && HasRequired(session, SessionKeys.OriginalRolePermissionDB);
        }

        public static bool CanReturnFromImpersonation(HttpSessionState session)
        {
            if (session == null) return false;
            if (!IsImpersonating(session)) return false;
            return IsOriginalIdentityCaptured(session);
        }

        public static void GetLogoutPresenceIdentity(HttpSessionState session, out string loginId, out string workmanSL)
        {
            loginId = Read(session, SessionKeys.UserID);
            workmanSL = Read(session, SessionKeys.WorkmanSL);
            if (!IsImpersonating(session)) return;

            string originalLoginId = Read(session, SessionKeys.OriginalUserID);
            string originalWorkman = Read(session, SessionKeys.OriginalWorkmanSL);
            if (string.IsNullOrWhiteSpace(originalLoginId) || string.IsNullOrWhiteSpace(originalWorkman)) return;

            loginId = originalLoginId;
            workmanSL = originalWorkman;
        }

        public static void StoreCorrelationId(HttpSessionState session, Guid correlationId)
        {
            if (session == null) return;
            session[SessionKeys.ImpersonationCorrelation] = correlationId.ToString("D");
        }

        public static Guid GetCorrelationId(HttpSessionState session)
        {
            Guid parsed;
            if (Guid.TryParse(Read(session, SessionKeys.ImpersonationCorrelation), out parsed))
            {
                return parsed;
            }
            return NewCorrelationId();
        }

        public static void CaptureOriginalIdentity(HttpSessionState session)
        {
            if (session == null) return;
            if (!string.IsNullOrWhiteSpace(Read(session, SessionKeys.OriginalWorkmanSL))) return;

            session[SessionKeys.OriginalUserID] = Read(session, SessionKeys.UserID);
            session[SessionKeys.OriginalWorkmanSL] = Read(session, SessionKeys.WorkmanSL);
            session[SessionKeys.OriginalUserName] = Read(session, SessionKeys.UserName);
            session[SessionKeys.OriginalUserType] = Read(session, SessionKeys.UserType);
            session[SessionKeys.OriginalUserRoleDB] = Read(session, SessionKeys.UserRoleDB);
            session[SessionKeys.OriginalRolePermissionDB] = Read(session, SessionKeys.RolePermissionDB);
        }

        public static void ClearOriginalIdentity(HttpSessionState session)
        {
            if (session == null) return;
            session.Remove(SessionKeys.IsImpersonating);
            session.Remove(SessionKeys.OriginalUserID);
            session.Remove(SessionKeys.OriginalWorkmanSL);
            session.Remove(SessionKeys.OriginalUserName);
            session.Remove(SessionKeys.OriginalUserType);
            session.Remove(SessionKeys.OriginalUserRoleDB);
            session.Remove(SessionKeys.OriginalRolePermissionDB);
            session.Remove(SessionKeys.ImpersonationCorrelation);
        }

        public static void Write(
            DB_Utility_OH4Y dbcl,
            string eventType,
            string adminLoginId,
            string adminWorkman,
            string targetLoginId,
            string targetWorkman,
            string outcome,
            string ipAddress,
            string userAgent,
            string sessionId,
            Guid correlationId)
        {
            if (dbcl == null) throw new ArgumentNullException("dbcl");
            if (eventType != EventImpersonate && eventType != EventImpersonateReturn)
            {
                throw new ArgumentOutOfRangeException("eventType");
            }

            string reason = "Corr=" + correlationId.ToString("D")
                + ";TargetUser=" + NullToEmpty(targetLoginId)
                + ";TargetWrk=" + NullToEmpty(targetWorkman)
                + ";Outcome=" + NullToEmpty(outcome);

            dbcl.SPreturn_dt(
                @"INSERT INTO tbl_UserLoginAudit (LoginID, WorkmanSL, LoginTime, LoginResult, FailureReason, IPAddress, UserAgent, SessionID)
                  VALUES (@LoginID, @WorkmanSL, GETDATE(), @Result, @Reason, @IP, @Agent, @SessionID)",
                new SqlParameter[]
                {
                    new SqlParameter("@LoginID", (object)NullToEmpty(adminLoginId)),
                    new SqlParameter("@WorkmanSL", string.IsNullOrEmpty(adminWorkman) ? (object)DBNull.Value : adminWorkman),
                    new SqlParameter("@Result", eventType),
                    new SqlParameter("@Reason", reason),
                    new SqlParameter("@IP", NullToEmpty(ipAddress)),
                    new SqlParameter("@Agent", NullToEmpty(userAgent)),
                    new SqlParameter("@SessionID", NullToEmpty(sessionId))
                });
        }

        public static void WriteFromRequest(
            DB_Utility_OH4Y dbcl,
            HttpRequest request,
            HttpSessionState session,
            string eventType,
            string targetLoginId,
            string targetWorkman,
            string outcome,
            Guid correlationId)
        {
            string adminLoginId = Read(session, SessionKeys.OriginalUserID);
            string adminWorkman = Read(session, SessionKeys.OriginalWorkmanSL);
            if (string.IsNullOrEmpty(adminLoginId)) adminLoginId = Read(session, SessionKeys.UserID);
            if (string.IsNullOrEmpty(adminWorkman)) adminWorkman = Read(session, SessionKeys.WorkmanSL);

            Write(
                dbcl,
                eventType,
                adminLoginId,
                adminWorkman,
                targetLoginId,
                targetWorkman,
                outcome,
                request != null ? (request.UserHostAddress ?? "") : "",
                request != null ? (request.UserAgent ?? "") : "",
                session != null ? session.SessionID : "",
                correlationId);
        }

        private static bool IsWorkmanAuthorized(string workmanSL)
        {
            return IsCodeOnAllowlist(workmanSL, AuthorizedUsersAppSetting);
        }

        private static bool IsCodeOnAllowlist(string workmanSL, string appSettingKey)
        {
            if (string.IsNullOrWhiteSpace(workmanSL) || string.IsNullOrEmpty(appSettingKey)) return false;
            string[] codes = ReadAllowlistCodes(appSettingKey);
            string needle = workmanSL.Trim();
            for (int i = 0; i < codes.Length; i++)
            {
                if (string.Equals(codes[i], needle, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private static bool HasRequired(HttpSessionState session, string key)
        {
            return !string.IsNullOrWhiteSpace(Read(session, key));
        }

        private static string Read(HttpSessionState session, string key)
        {
            if (session == null || session[key] == null) return "";
            return session[key].ToString();
        }

        private static string NullToEmpty(string value)
        {
            return value ?? "";
        }
    }
}
