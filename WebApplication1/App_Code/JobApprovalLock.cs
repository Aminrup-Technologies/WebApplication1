using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication1
{
    /// <summary>
    /// CR-2026Q4-036: 72-hour approval window starts at ExitClosedOn.
    /// Unlock leaves JOBID_Status Blocked. Misses are stored in tbl_job_approval_lock_audit.
    /// </summary>
    public static class JobApprovalLock
    {
        public const string EventWindowMissedLock = "WINDOW_MISSED_LOCK";
        public const string EventAdminUnlock = "ADMIN_UNLOCK";
        public const string EventShieldExpiredRelock = "SHIELD_EXPIRED_RELOCK";
        public const string EventLateApproval = "LATE_APPROVAL";

        public static int GetThresholdHours()
        {
            int hours;
            if (int.TryParse(ConfigurationManager.AppSettings["TimeThresholdHours"], out hours) && hours > 0)
            {
                return hours;
            }
            return 72;
        }

        public static DateTime ResolveWindowStart(object exitClosedOn, object createdDate)
        {
            if (exitClosedOn != null && exitClosedOn != DBNull.Value)
            {
                return Convert.ToDateTime(exitClosedOn);
            }
            if (createdDate != null && createdDate != DBNull.Value)
            {
                return Convert.ToDateTime(createdDate);
            }
            return DateTime.Now;
        }

        public static bool IsShieldActive(object unblockedUntilObj)
        {
            if (unblockedUntilObj == null || unblockedUntilObj == DBNull.Value)
            {
                return false;
            }
            return DateTime.Now <= Convert.ToDateTime(unblockedUntilObj);
        }

        public static bool IsWindowElapsed(DateTime windowStart, object unblockedUntilObj)
        {
            if (IsShieldActive(unblockedUntilObj))
            {
                return false;
            }
            return (DateTime.Now - windowStart).TotalHours >= GetThresholdHours();
        }

        public static void StampExitClosedOn(string jobid)
        {
            if (string.IsNullOrEmpty(jobid))
            {
                return;
            }
            ExecuteNonQuery(
                "UPDATE tbl_jobs SET ExitClosedOn = GETDATE() WHERE JOBID = @JOBID AND EntryExit = 'Exit'",
                new SqlParameter("@JOBID", jobid));
        }

        public static int UnlockApprovalWindow(string jobid)
        {
            if (string.IsNullOrEmpty(jobid))
            {
                return 0;
            }
            RecordMissIfNeeded(jobid);
            return ExecuteNonQuery(
                @"UPDATE tbl_jobs
                  SET IsBlocked = 0,
                      BlockedTimestamp = NULL,
                      UnblockedUntil = DATEADD(HOUR, 24, GETDATE())
                  WHERE JOBID = @JOBID
                    AND EntryExit = 'Exit'
                    AND Incharge_Approval IN ('Pending', 'Returned')
                    AND (
                        ISNULL(IsBlocked, 0) = 1
                        OR (
                            (UnblockedUntil IS NULL OR GETDATE() > UnblockedUntil)
                            AND ISNULL(ExitClosedOn, CreatedDate) IS NOT NULL
                            AND DATEADD(HOUR, @ThresholdHours, CAST(ISNULL(ExitClosedOn, CreatedDate) AS datetime)) <= GETDATE()
                        )
                    )",
                new SqlParameter("@JOBID", jobid),
                new SqlParameter("@ThresholdHours", GetThresholdHours()));
        }

        public static int UnlockApprovalWindowById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return 0;
            }
            string jobid = ReadJobIdByRowId(id);
            RecordMissIfNeeded(jobid);
            return ExecuteNonQuery(
                @"UPDATE tbl_jobs
                  SET IsBlocked = 0,
                      BlockedTimestamp = NULL,
                      UnblockedUntil = DATEADD(HOUR, 24, GETDATE())
                  WHERE Id = @ID
                    AND EntryExit = 'Exit'
                    AND Incharge_Approval IN ('Pending', 'Returned')
                    AND (
                        ISNULL(IsBlocked, 0) = 1
                        OR (
                            (UnblockedUntil IS NULL OR GETDATE() > UnblockedUntil)
                            AND ISNULL(ExitClosedOn, CreatedDate) IS NOT NULL
                            AND DATEADD(HOUR, @ThresholdHours, CAST(ISNULL(ExitClosedOn, CreatedDate) AS datetime)) <= GETDATE()
                        )
                    )",
                new SqlParameter("@ID", id),
                new SqlParameter("@ThresholdHours", GetThresholdHours()));
        }

        public static void RecordMissIfNeeded(string jobid)
        {
            if (string.IsNullOrEmpty(jobid) || HasMiss(jobid))
            {
                return;
            }
            try
            {
                using (SqlConnection conn = Open())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT IsBlocked, ExitClosedOn, CreatedDate, UnblockedUntil
                      FROM tbl_jobs WHERE JOBID = @JOBID", conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return;
                        }
                        bool isBlocked = reader["IsBlocked"] != DBNull.Value && Convert.ToBoolean(reader["IsBlocked"]);
                        DateTime windowStart = ResolveWindowStart(reader["ExitClosedOn"], reader["CreatedDate"]);
                        if (isBlocked || IsWindowElapsed(windowStart, reader["UnblockedUntil"]))
                        {
                            reader.Close();
                            WriteAuditForJob(jobid, EventWindowMissedLock, "SERVICE", "SERVICE", "Miss recorded because the 72-hour approval window elapsed.");
                        }
                    }
                }
            }
            catch
            {
                // Miss recording must not block a later unlock attempt.
            }
        }

        public static string ReadJobIdByRowId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return "";
            }
            object value = ExecuteScalar(
                "SELECT JOBID FROM tbl_jobs WHERE Id = @ID",
                new SqlParameter("@ID", id));
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        public static void WriteAuditForJob(string jobid, string eventType, string actorWrk, string actorName, string detail)
        {
            if (string.IsNullOrEmpty(jobid) || string.IsNullOrEmpty(eventType))
            {
                return;
            }
            try
            {
                using (SqlConnection conn = Open())
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO tbl_job_approval_lock_audit
                        (JOBID, JOB_InchargeWrk, JOB_InchargeName, EventType, EventOn, ActorWrk, ActorName, UnblockedUntil, Detail)
                      SELECT JOBID, JOB_InchargeWrk, JOB_InchargeName, @EventType, GETDATE(), @ActorWrk, @ActorName, UnblockedUntil, @Detail
                      FROM tbl_jobs WHERE JOBID = @JOBID", conn))
                {
                    cmd.Parameters.AddWithValue("@JOBID", jobid);
                    cmd.Parameters.AddWithValue("@EventType", eventType);
                    cmd.Parameters.AddWithValue("@ActorWrk", (object)actorWrk ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ActorName", (object)actorName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Detail", (object)detail ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Audit must not roll back the operational unlock / approval write.
            }
        }

        public static bool HasMiss(string jobid)
        {
            if (string.IsNullOrEmpty(jobid))
            {
                return false;
            }
            try
            {
                object value = ExecuteScalar(
                    @"SELECT COUNT(1) FROM tbl_job_approval_lock_audit
                      WHERE JOBID = @JOBID
                        AND EventType IN (@LockEvent, @RelockEvent)",
                    new SqlParameter("@JOBID", jobid),
                    new SqlParameter("@LockEvent", EventWindowMissedLock),
                    new SqlParameter("@RelockEvent", EventShieldExpiredRelock));
                return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
            }
            catch
            {
                return false;
            }
        }

        private static SqlConnection Open()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString);
            conn.Open();
            return conn;
        }

        private static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }

        private static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }
    }
}
