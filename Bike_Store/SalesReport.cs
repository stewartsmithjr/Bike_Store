using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bike_Store
{
    internal class SalesReport
    {

        DateTimePicker startDate;
        DateTimePicker endDate;

        DataGridViewRowCollection salesRecords;

        static string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;
        SalesReport(DateTimePicker startDate, DateTimePicker endDate, DataGridViewRowCollection salesRecords)
        {
            this.startDate = startDate;
            this.endDate = endDate;
            this.salesRecords = salesRecords;

            
        }


        void GenerateReport()
        {
            if (!Validation_Helper.ValidDateTimeRange(startDate,startDate, endDate,endDate))
                return;
            MessageBox.Show(
                "Report date and time range passed validation.",
                "Validation Successful!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);



            using (SqlConnection connection = new SqlConnection(connectionString))
            
            {
                connection.Open();

                string query = "SELECT * FROM Sales WHERE SaleDate BETWEEN @startDate AND @endDate";
            }

        }


    }
}
