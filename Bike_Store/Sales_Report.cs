using System;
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

            DataGridViewRowCollection salesRecords = report.ExportReport();

            if(salesRecords == null)
            {
                MessageBox.Show("No report generated. Generate a report");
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
