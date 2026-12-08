using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Bike_Store
{
    public class ErrorLogEntry
    {
        public int ErrorLogID { get; set; }
        public DateTime ErrorTime { get; set; }
        public string UserName { get; set; }
        public int ErrorNumber { get; set; }
        public int? ErrorSeverity { get; set; }
        public int? ErrorState { get; set; }
        public string ErrorProcedure { get; set; }
        public int? ErrorLine { get; set; }
        public string ErrorMessage { get; set; }
    }

    // Use ErrorLog.Handle(ex, "message") in catch blocks to show and log an error.
    public static class ErrorLog
    {
        private const int MaxProcedureLength = 126;
        private const int MaxMessageLength = 4000;
        private const int MaxUserNameLength = 128;

        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;

        // Used when the database can't be reached.
        public static readonly string FallbackFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Bike_Store", "ErrorLog.txt");

        public static void Handle(
            Exception ex,
            string userMessage,
            string title = "Error",
            [CallerFilePath] string callerFile = "",
            [CallerMemberName] string callerMember = "")
        {
            LogError(ex, Path.GetFileNameWithoutExtension(callerFile) + "." + callerMember);

            MessageBox.Show(
                userMessage + Environment.NewLine + Environment.NewLine + ex.GetBaseException().Message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static void LogError(Exception ex, string source)
        {
            try
            {
                InsertIntoDatabase(ex, source);
            }
            catch (Exception logException)
            {
                WriteToFallbackFile(ex, source, logException);
            }
        }

        // Errors from the start of this month.
        public static List<ErrorLogEntry> GetErrors()
        {
            DateTime today = DateTime.Today;
            return FilterErrors(new DateTime(today.Year, today.Month, 1), today.AddDays(1));
        }

        public static List<ErrorLogEntry> FilterErrors(DateTime startTime, DateTime endTimeExclusive)
        {
            List<ErrorLogEntry> errors = new List<ErrorLogEntry>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.usp_ErrorLog_GetByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = startTime;
                command.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = endTimeExclusive;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        errors.Add(new ErrorLogEntry
                        {
                            ErrorLogID = (int)reader["ErrorLogID"],
                            ErrorTime = (DateTime)reader["ErrorTime"],
                            UserName = (string)reader["UserName"],
                            ErrorNumber = (int)reader["ErrorNumber"],
                            ErrorSeverity = reader["ErrorSeverity"] as int?,
                            ErrorState = reader["ErrorState"] as int?,
                            ErrorProcedure = reader["ErrorProcedure"] as string,
                            ErrorLine = reader["ErrorLine"] as int?,
                            ErrorMessage = (string)reader["ErrorMessage"]
                        });
                    }
                }
            }
            return errors;
        }

        private static void InsertIntoDatabase(Exception ex, string source)
        {
            Exception baseException = ex.GetBaseException();
            SqlException sqlException = baseException as SqlException;

            int errorNumber = 0;
            int? severity = null;
            int? state = null;
            int? line = null;
            string procedure = source;
            string message;

            if (sqlException != null)
            {
                errorNumber = sqlException.Number;
                severity = sqlException.Class;
                state = sqlException.State;
                if (sqlException.LineNumber > 0)
                    line = sqlException.LineNumber;
                if (!string.IsNullOrEmpty(sqlException.Procedure))
                    procedure = source + " > " + sqlException.Procedure;
                message = sqlException.Message;
            }
            else
            {
                message = baseException.GetType().Name + ": " + baseException.Message;
            }

            // Short timeout so a down database doesn't make the user wait twice.
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString)
            {
                ConnectTimeout = 5
            };

            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.usp_ErrorLog_Insert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserName", SqlDbType.NVarChar, MaxUserNameLength).Value =
                    Truncate(Session.DisplayUserName, MaxUserNameLength);
                command.Parameters.Add("@ErrorNumber", SqlDbType.Int).Value = errorNumber;
                command.Parameters.Add("@ErrorSeverity", SqlDbType.Int).Value = (object)severity ?? DBNull.Value;
                command.Parameters.Add("@ErrorState", SqlDbType.Int).Value = (object)state ?? DBNull.Value;
                command.Parameters.Add("@ErrorProcedure", SqlDbType.NVarChar, MaxProcedureLength).Value =
                    Truncate(procedure, MaxProcedureLength);
                command.Parameters.Add("@ErrorLine", SqlDbType.Int).Value = (object)line ?? DBNull.Value;
                command.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, MaxMessageLength).Value =
                    Truncate(message, MaxMessageLength);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void WriteToFallbackFile(Exception ex, string source, Exception logException)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FallbackFilePath));
                File.AppendAllText(FallbackFilePath,
                    "==== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    " | " + Session.DisplayUserName + " | " + source + Environment.NewLine +
                    ex + Environment.NewLine +
                    "-- Could not write to the database error log: " + logException.Message +
                    Environment.NewLine + Environment.NewLine);
            }
            catch
            {
                // Nowhere left to log it.
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value ?? "";
            return value.Substring(0, maxLength);
        }
    }
}
