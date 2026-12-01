using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace Bike_Store
{
    internal class SalesReport
    {

        DateTimePicker startDate;
        DateTimePicker endDate;

        DataGridViewRowCollection salesRecords = null;


        float total = 0;
        static string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;
        public SalesReport(DateTimePicker startDate, DateTimePicker endDate, DataGridViewRowCollection salesRecords)
        {
            this.startDate = startDate;
            this.endDate = endDate;
            this.salesRecords = salesRecords;

        }


        public DataGridViewRowCollection GenerateReport()
        {
            if (!Validation_Helper.ValidDateTimeRange(startDate, startDate, endDate, endDate))
                return salesRecords;
            MessageBox.Show(
                "Report date and time range passed validation.",
                "Validation Successful!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);



            using (SqlConnection connection = new SqlConnection(connectionString))

            {
                connection.Open();

                string procedureName = "dbo.usp_SalesReport_GetByDateRange";


                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@startDate", startDate.Value);
                    command.Parameters.AddWithValue("@endDate", endDate.Value);


                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        salesRecords.Clear();
                        while (reader.Read())
                        {
                           
                            salesRecords.Add(new DataGridViewRow
                            {
                                Cells =
                                {
                                    new DataGridViewTextBoxCell { Value = reader["SalesOrderID"] },
                                    new DataGridViewTextBoxCell { Value = reader["ProductNumber"] },
                                    new DataGridViewTextBoxCell { Value = reader["ProductName"] },
                                    new DataGridViewTextBoxCell { Value = reader["OrderQty"] },
                                    new DataGridViewTextBoxCell { Value = reader["OrderDate"] },
                                    new DataGridViewTextBoxCell { Value = reader["LineTotal"] }

                                }
                            });

                            float lineTotal = float.Parse(reader["LineTotal"].ToString());
                            total += lineTotal;
                        }
                    }

                    return salesRecords;
                }
            }

        }

        public float GetTotalSold()
        {
            return total;
        }

        


        public DataGridViewRowCollection ExportReport()
        {
            if(salesRecords == null) {
                return null;
            }
            return salesRecords;
        }
    }
}
