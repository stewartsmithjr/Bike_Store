using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Store
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }

        private static string connectionString
        {
            get
            {
                var settings =
                    ConfigurationManager.ConnectionStrings["Bike_Store_DB"];

                if (settings == null)
                {
                    throw new Exception(
                        "'Bike_Store_DB' connection string is missing.");
                }

                return settings.ConnectionString;
            }
        }

        public Customer()
        {

        }
        public static DataTable SearchCustomers(
                string firstName,
                string lastName,
                string email)
        {
            DataTable customers = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("dbo.usp_Customer_Search", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@FirstName", SqlDbType.NVarChar, 50).Value = firstName;

                    command.Parameters.Add(
                        "@LastName", SqlDbType.NVarChar, 50).Value = lastName;

                    command.Parameters.Add(
                        "@EmailAddress", SqlDbType.NVarChar, 50).Value = email;

                    connection.Open();

          

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(customers);
                    }
                }
            }

            return customers;
        }

        public int AddCustomer()
        {
            byte[] randomHash = new byte[32];
            byte[] randomSalt = new byte[6];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomHash);
                rng.GetBytes(randomSalt);
            }

            string passwordHash = Convert.ToBase64String(randomHash);
            string passwordSalt = Convert.ToBase64String(randomSalt);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("dbo.usp_Customer_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;
                    command.Parameters.Add("@EmailAddress", SqlDbType.NVarChar, 50).Value = EmailAddress;
                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value = Phone;
                    command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 128).Value = passwordHash;
                    command.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, 10).Value = passwordSalt;

                    connection.Open();

                    CustomerID = Convert.ToInt32(command.ExecuteScalar());

                    return CustomerID;
                }
            }
        }

        public bool UpdateCustomer()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("dbo.usp_Customer_Update", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;
                    command.Parameters.Add("@EmailAddress", SqlDbType.NVarChar, 50).Value = EmailAddress;
                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value = Phone;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected > 0;
                }
            }
        }
    }
}

