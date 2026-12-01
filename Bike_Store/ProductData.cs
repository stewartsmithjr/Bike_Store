
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Bike_Store
{
    public class ProductData
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "Bike_Store_DB"].ConnectionString;

        private DataTable GetTable(string sql)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public DataTable GetProducts()
        {
            return GetTable(
                @"SELECT ProductID, ProductNumber, Name,
                  ListPrice, ProductCategoryID, ProductModelID
                  FROM SalesLT.Product
                  ORDER BY Name");
        }

        public DataTable GetCategories()
        {
            return GetTable(
                @"SELECT ProductCategoryID, Name
                  FROM SalesLT.ProductCategory
                  ORDER BY Name");
        }

        public DataTable GetModels()
        {
            return GetTable(
                @"SELECT ProductModelID, Name
                  FROM SalesLT.ProductModel
                  ORDER BY Name");
        }

        public void AddProduct(string number, string name,
            decimal price, decimal cost, int category, int model)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO SalesLT.Product
                    (ProductNumber, Name, ListPrice,
                     StandardCost, ProductCategoryID,
                     ProductModelID, SellStartDate)
                    VALUES
                    (@Number, @Name, @Price, @Cost,
                     @Category, @Model, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Number", number);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Cost", cost);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Model", model);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(int id, string number,
            string name, decimal price, int category, int model)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string sql = @"UPDATE SalesLT.Product
                    SET ProductNumber = @Number,
                        Name = @Name,
                        ListPrice = @Price,
                        ProductCategoryID = @Category,
                        ProductModelID = @Model,
                        ModifiedDate = GETDATE()
                    WHERE ProductID = @ID";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@Number", number);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Model", model);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
