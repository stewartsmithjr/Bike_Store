using System;
using System.IO;
using System.Windows.Forms;

namespace Bike_Store
{
    public partial class Sales_Report : Form
    {
        public Sales_Report()
        {
            InitializeComponent();
        }

        private void Sales_Report_Load(object sender, EventArgs e)
        {
            Validation_Helper.ResetDateTimeRange(dtpStartDate, dtpStartTime, dtpEndDate, dtpEndTime);

          
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (!Validation_Helper.ValidDateTimeRange(dtpStartDate, dtpStartTime, dtpEndDate, dtpEndTime))
                return;

            
            SalesReport report = new SalesReport(dtpStartDate, dtpEndDate, dgvSalesReport.Rows);

            DataGridViewRowCollection salesRecords = report.GenerateReport();

            outTotalSold.Text = report.GetTotalSold().ToString();


        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            SalesReport report = new SalesReport(dtpStartDate, dtpEndDate, dgvSalesReport.Rows);

            ExportReport();


        }

        private void ExportReport()
        {
            // Don't count the blank "new row" if the grid shows one
            int dataRows = dgvSalesReport.AllowUserToAddRows
                ? dgvSalesReport.Rows.Count - 1
                : dgvSalesReport.Rows.Count;

            if (dataRows <= 0)
            {
                MessageBox.Show("Generate a report before exporting.", "Nothing to Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = "SalesReport_" +
                dtpStartDate.Value.ToString("yyyy-MM-dd") + "_to_" +
                dtpEndDate.Value.ToString("yyyy-MM-dd");

            try
            {
                string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(folder, fileName + ".txt");

                // Get the grid as tab-separated text, with column headers
                dgvSalesReport.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
                dgvSalesReport.SelectAll();
                DataObject gridData = dgvSalesReport.GetClipboardContent();
                dgvSalesReport.ClearSelection();

                string gridText = (gridData != null)
                    ? gridData.GetText(TextDataFormat.UnicodeText)
                    : "";

                using (StreamWriter writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine("BIKE STORE - SALES REPORT");
                    writer.WriteLine("From: " + dtpStartDate.Value.ToString("MM/dd/yyyy") +
                                     "   To: " + dtpEndDate.Value.ToString("MM/dd/yyyy"));
                    writer.WriteLine();
                    writer.WriteLine(gridText);
                    writer.WriteLine();
                    writer.WriteLine("Total Sold: " + lblTotalSold.Text);
                }

                MessageBox.Show("Report exported to:\n" + filePath, "Export Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You don't have permission to save a file in this folder.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save the file. If it's open in another program, close it and try again.\n\n" + ex.Message,
                    "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSalesReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void grpReportRange_Enter(object sender, EventArgs e)
        {

        }
    }
}
