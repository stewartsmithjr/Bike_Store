using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bike_Store
{
    public partial class Error_Log : Form
    {
        private const string HeadingText = "Logged Application Errors";

        public Error_Log()
        {
            InitializeComponent();
        }

        private void Error_Log_Load(object sender, EventArgs e)
        {
            Validation_Helper.ResetDateTimeRange(dtpStartDate, dtpStartTime, dtpEndDate, dtpEndTime);
            ShowErrors(ErrorLog.GetErrors);
        }

        private void btnFilterErrors_Click(object sender, EventArgs e)
        {
            if (!Validation_Helper.ValidDateTimeRange(dtpStartDate, dtpStartTime, dtpEndDate, dtpEndTime))
                return;

            DateTime start = Validation_Helper.CombineDateAndTime(dtpStartDate, dtpStartTime);
            // Include errors logged during the end minute.
            DateTime endExclusive = Validation_Helper.CombineDateAndTime(dtpEndDate, dtpEndTime).AddMinutes(1);

            ShowErrors(() => ErrorLog.FilterErrors(start, endExclusive));
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Validation_Helper.ResetDateTimeRange(dtpStartDate, dtpStartTime, dtpEndDate, dtpEndTime);
            ShowErrors(ErrorLog.GetErrors);
            dtpStartDate.Focus();
        }

        private void ShowErrors(Func<List<ErrorLogEntry>> getErrors)
        {
            List<ErrorLogEntry> errors;
            try
            {
                errors = getErrors();
            }
            catch (Exception ex)
            {
                dgvErrorLog.Rows.Clear();
                lblErrorsHeading.Text = HeadingText;
                ErrorLog.Handle(ex, "Unable to load the error log.", "|| Error Log ||");
                return;
            }

            dgvErrorLog.Rows.Clear();
            foreach (ErrorLogEntry error in errors)
            {
                int rowIndex = dgvErrorLog.Rows.Add(
                    error.ErrorLogID,
                    error.ErrorTime,
                    error.UserName,
                    error.ErrorNumber,
                    error.ErrorMessage);
                dgvErrorLog.Rows[rowIndex].Tag = error;
            }

            lblErrorsHeading.Text = errors.Count == 0
                ? HeadingText + " - no errors found in this range"
                : HeadingText + " (" + errors.Count + ")";

            ShowSelectedErrorDetails();
        }

        private void dgvErrorLog_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelectedErrorDetails();
        }

        private void ShowSelectedErrorDetails()
        {
            ErrorLogEntry error = dgvErrorLog.SelectedRows.Count == 0
                ? null
                : dgvErrorLog.SelectedRows[0].Tag as ErrorLogEntry;

            if (error == null)
            {
                txtErrorDetails.Clear();
                return;
            }

            txtErrorDetails.Text =
                Field("Error ID:", error.ErrorLogID) +
                    Field("Error Time:", error.ErrorTime.ToString("MM/dd/yyyy HH:mm:ss")) + Environment.NewLine +
                Field("User Name:", error.UserName) +
                    Field("Error Number:", error.ErrorNumber) + Environment.NewLine +
                Field("Severity:", DisplayValue(error.ErrorSeverity)) +
                    Field("State:", DisplayValue(error.ErrorState)) + Environment.NewLine +
                "Location:".PadRight(14) + DisplayValue(error.ErrorProcedure) +
                    (error.ErrorLine.HasValue ? " (line " + error.ErrorLine + ")" : "") + Environment.NewLine +
                Environment.NewLine +
                "Message:" + Environment.NewLine +
                error.ErrorMessage;
        }

        private static string Field(string label, object value)
        {
            return (label.PadRight(14) + value).PadRight(40);
        }

        private static string DisplayValue(object value)
        {
            string text = value == null ? "" : value.ToString();
            return text.Length == 0 ? "-" : text;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
