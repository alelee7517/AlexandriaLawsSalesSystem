
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Creates the SQLite database and its three related tables.
 */

using System.Data.SQLite;

namespace AlexandriaLaws
{
    public class SQLiteDatabase
    {
        private readonly string connectionString =
            "Data Source=AlexandriaLaws.db;Version=3;";

        public SQLiteConnection GetConnection()
        {
            SQLiteConnection connection =
                new SQLiteConnection(connectionString);

            connection.Open();

            using (SQLiteCommand command = new SQLiteCommand(
                "PRAGMA foreign_keys = ON;", connection))
            {
                command.ExecuteNonQuery();
            }

            return connection;
        }

        public void InitializeDatabase()
        {
            using (SQLiteConnection connection = GetConnection())
            {
                string createProducts = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        ProductID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT,
                        UnitPrice REAL NOT NULL,
                        QuantityInStock INTEGER NOT NULL
                    );";

                string createSales = @"
                    CREATE TABLE IF NOT EXISTS Sales (
                        SaleID INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleDate TEXT NOT NULL,
                        TotalAmount REAL NOT NULL
                    );";

                string createSaleItems = @"
                    CREATE TABLE IF NOT EXISTS SaleItems (
                        SaleItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleID INTEGER NOT NULL,
                        ProductID INTEGER NOT NULL,
                        QuantitySold INTEGER NOT NULL,
                        UnitPrice REAL NOT NULL,
                        FOREIGN KEY (SaleID) REFERENCES Sales(SaleID),
                        FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
                    );";

                using (SQLiteCommand command =
                    new SQLiteCommand(connection))
                {
                    command.CommandText = createProducts;
                    command.ExecuteNonQuery();

                    command.CommandText = createSales;
                    command.ExecuteNonQuery();

                    command.CommandText = createSaleItems;
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
