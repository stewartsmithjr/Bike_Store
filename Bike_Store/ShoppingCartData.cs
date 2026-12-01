
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;

namespace Bike_Store
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal
        {
            get { return Quantity * UnitPrice; }
        }
    }

    public class ShoppingCartData
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "Bike_Store_DB"].ConnectionString;

        public DataTable GetCustomers()
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string sql = @"SELECT CustomerID,
                    FirstName + ' ' + LastName AS CustomerName
                    FROM SalesLT.Customer
                    ORDER BY FirstName, LastName";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public DataTable SearchProducts(string search)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string sql = @"SELECT ProductID,
                    ProductNumber, Name, ListPrice
                    FROM SalesLT.Product
                    WHERE Name LIKE @Search
                    OR ProductNumber LIKE @Search
                    ORDER BY Name";

                using (SqlCommand cmd =
                    new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Search", "%" + search + "%");

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        public int SaveOrder(int customerID,
            List<CartItem> items, decimal tax)
        {
            if (items == null || items.Count == 0)
                throw new InvalidOperationException(
                    "The shopping cart is empty.");

            decimal subtotal = 0;

            foreach (CartItem item in items)
                subtotal += item.LineTotal;

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction())
                {
                    try
                    {
                        string headerSql = @"
                            INSERT INTO SalesLT.SalesOrderHeader
                            (CustomerID, OrderDate, DueDate,
                             ShipMethod, SubTotal, TaxAmt,
                             Freight, OnlineOrderFlag)
                            OUTPUT INSERTED.SalesOrderID
                            VALUES
                            (@CustomerID, GETDATE(),
                             DATEADD(day, 7, GETDATE()),
                             @ShipMethod, @SubTotal,
                             @TaxAmt, 0, 0)";

                        int orderID;

                        using (SqlCommand cmd =
                            new SqlCommand(headerSql,
                                con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@CustomerID", customerID);
                            cmd.Parameters.AddWithValue(
                                "@ShipMethod", "Store Pickup");
                            cmd.Parameters.AddWithValue(
                                "@SubTotal", subtotal);
                            cmd.Parameters.AddWithValue(
                                "@TaxAmt", tax);

                            orderID = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        foreach (CartItem item in items)
                        {
                            string detailSql = @"
                                INSERT INTO
                                SalesLT.SalesOrderDetail
                                (SalesOrderID, OrderQty,
                                 ProductID, UnitPrice,
                                 UnitPriceDiscount)
                                VALUES
                                (@OrderID, @Quantity,
                                 @ProductID, @UnitPrice, 0)";

                            using (SqlCommand cmd =
                                new SqlCommand(detailSql,
                                    con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@OrderID", orderID);
                                cmd.Parameters.AddWithValue(
                                    "@Quantity",
                                    (short)item.Quantity);
                                cmd.Parameters.AddWithValue(
                                    "@ProductID",
                                    item.ProductID);
                                cmd.Parameters.AddWithValue(
                                    "@UnitPrice",
                                    item.UnitPrice);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
