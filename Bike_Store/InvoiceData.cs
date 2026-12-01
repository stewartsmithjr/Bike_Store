using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Bike_Store
{
    public class InvoiceData
    {
        private static string connectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["Bike_Store_DB"].ConnectionString;
            }
        }

        public static DataTable GetHeader(int salesOrderID)
        {
            return GetInvoiceData("dbo.usp_Invoice_GetHeader", salesOrderID);
        }

        public static DataTable GetDetails(int salesOrderID)
        {
            return GetInvoiceData("dbo.usp_Invoice_GetDetails", salesOrderID);
        }

        private static DataTable GetInvoiceData(string procedureName, int salesOrderID)
        {
            DataTable result = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@SalesOrderID", SqlDbType.Int).Value = salesOrderID;
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(result);
                    }
                }
            }

            return result;
        }
    }
}