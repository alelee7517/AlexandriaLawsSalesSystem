
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Saves and retrieves sales from SQLite.
 */

using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace AlexandriaLaws
{
    public class SaleDatabase
    {
        private readonly SQLiteDatabase database =
            new SQLiteDatabase();

        // Save a sale and its individual item together
        public void AddSale(Sale sale, SaleItem item)
        {
            using (SQLiteConnection connection =
                database.GetConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                try
                {
                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            @"INSERT INTO Sales
                            (SaleID, SaleDate, TotalAmount)
                            VALUES
                            (@SaleID, @SaleDate, @TotalAmount)",
                            connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@SaleID", sale.SaleID);

                        command.Parameters.AddWithValue(
                            "@SaleDate", sale.SaleDate.ToString("o"));

                        command.Parameters.AddWithValue(
                            "@TotalAmount", sale.TotalAmount);

                        command.ExecuteNonQuery();
                    }

                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            @"INSERT INTO SaleItems
                            (SaleItemID, SaleID, ProductID,
                             QuantitySold, UnitPrice)
                            VALUES
                            (@SaleItemID, @SaleID, @ProductID,
                             @QuantitySold, @UnitPrice)",
                            connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@SaleItemID", item.SaleItemID);

                        command.Parameters.AddWithValue(
                            "@SaleID", sale.SaleID);

                        command.Parameters.AddWithValue(
                            "@ProductID", item.ProductID);

                        command.Parameters.AddWithValue(
                            "@QuantitySold", item.QuantitySold);

                        command.Parameters.AddWithValue(
                            "@UnitPrice", item.UnitPrice);

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Find the next available sale ID
        public int GetNextSaleID()
        {
            using (SQLiteConnection connection =
                database.GetConnection())
            using (SQLiteCommand command =
                new SQLiteCommand(
                    "SELECT COALESCE(MAX(SaleID), 0) + 1 FROM Sales",
                    connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Find the next available sale item ID
        public int GetNextSaleItemID()
        {
            using (SQLiteConnection connection =
                database.GetConnection())
            using (SQLiteCommand command =
                new SQLiteCommand(
                    "SELECT COALESCE(MAX(SaleItemID), 0) + 1 FROM SaleItems",
                    connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Retrieve all saved sales and their items
        public List<Sale> GetAllSales()
        {
            List<Sale> sales = new List<Sale>();

            Dictionary<int, Sale> salesDictionary =
                new Dictionary<int, Sale>();

            using (SQLiteConnection connection =
                database.GetConnection())
            using (SQLiteCommand command =
                new SQLiteCommand(
                    @"SELECT
                        s.SaleID,
                        s.SaleDate,
                        si.SaleItemID,
                        si.ProductID,
                        si.QuantitySold,
                        si.UnitPrice
                      FROM Sales s
                      LEFT JOIN SaleItems si
                      ON s.SaleID = si.SaleID
                      ORDER BY s.SaleID",
                    connection))
            using (SQLiteDataReader reader =
                command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int saleID = Convert.ToInt32(
                        reader["SaleID"]);

                    if (!salesDictionary.ContainsKey(saleID))
                    {
                        DateTime saleDate = DateTime.Parse(
                            reader["SaleDate"].ToString()!);

                        Sale sale = new Sale(
                            saleID, saleDate);

                        salesDictionary.Add(saleID, sale);
                        sales.Add(sale);
                    }

                    if (!reader.IsDBNull(
                        reader.GetOrdinal("SaleItemID")))
                    {
                        SaleItem item = new SaleItem(
                            Convert.ToInt32(reader["SaleItemID"]),
                            Convert.ToInt32(reader["ProductID"]),
                            Convert.ToInt32(reader["QuantitySold"]),
                            Convert.ToDecimal(reader["UnitPrice"])
                        );

                        salesDictionary[saleID].AddSaleItem(item);
                    }
                }
            }

            return sales;
        }
    }
}
