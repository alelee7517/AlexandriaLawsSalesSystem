
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Performs CRUD operations on the Products table.
 */

using System.Collections.Generic;
using System.Data.SQLite;

namespace AlexandriaLaws
{
    public class ProductDatabase
    {
        private readonly SQLiteDatabase database = new SQLiteDatabase();

        // Add a product
public void AddProduct(Product product)
{
    using (SQLiteConnection connection = database.GetConnection())
    using (SQLiteCommand command = new SQLiteCommand(
        @"INSERT INTO Products
        (ProductID, Name, Description, UnitPrice, QuantityInStock)
        VALUES (@ID, @Name, @Description, @Price, @Quantity)",
        connection))
    {
        command.Parameters.AddWithValue("@ID", product.ProductID);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Description", product.Description);
        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@Quantity", product.QuantityInStock);

        command.ExecuteNonQuery();
    }
}

        // Read all products
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SQLiteConnection connection = database.GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                "SELECT * FROM Products", connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(new Product(
                        Convert.ToInt32(reader["ProductID"]),
                        reader["Name"].ToString()!,
                        reader["Description"].ToString()!,
                        Convert.ToDecimal(reader["UnitPrice"]),
                        Convert.ToInt32(reader["QuantityInStock"])
                    ));
                }
            }

            return products;
        }

        // Read one product
        public Product? GetProduct(int id)
        {
            using (SQLiteConnection connection = database.GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                "SELECT * FROM Products WHERE ProductID = @ID", connection))
            {
                command.Parameters.AddWithValue("@ID", id);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product(
                            Convert.ToInt32(reader["ProductID"]),
                            reader["Name"].ToString()!,
                            reader["Description"].ToString()!,
                            Convert.ToDecimal(reader["UnitPrice"]),
                            Convert.ToInt32(reader["QuantityInStock"])
                        );
                    }
                }
            }

            return null;
        }

        // Update a product
        public void UpdateProduct(Product product)
        {
            using (SQLiteConnection connection = database.GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"UPDATE Products SET
                Name = @Name,
                Description = @Description,
                UnitPrice = @Price,
                QuantityInStock = @Quantity
                WHERE ProductID = @ID", connection))
            {
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Description", product.Description);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Quantity", product.QuantityInStock);
                command.Parameters.AddWithValue("@ID", product.ProductID);

                command.ExecuteNonQuery();
            }
        }

        // Delete a product
        public void DeleteProduct(int id)
        {
            using (SQLiteConnection connection = database.GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                "DELETE FROM Products WHERE ProductID = @ID", connection))
            {
                command.Parameters.AddWithValue("@ID", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
