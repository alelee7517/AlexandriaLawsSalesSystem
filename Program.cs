
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Main application menu for the Small Business
 *              Sales and Inventory Management System.
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace AlexandriaLaws
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create and initialize the SQLite database
            SQLiteDatabase database = new SQLiteDatabase();
            database.InitializeDatabase();

            // Create inventory and sales managers
            InventoryManager inventory = new InventoryManager();
            SaleDatabase saleDatabase = new SaleDatabase();

            List<Sale> sales = new List<Sale>();

            int nextSaleID = saleDatabase.GetNextSaleID();
int nextSaleItemID = saleDatabase.GetNextSaleItemID();

            Console.WriteLine("==========================================");
            Console.WriteLine(" SMALL BUSINESS SALES AND INVENTORY SYSTEM");
            Console.WriteLine("             Alexandria Laws");
            Console.WriteLine("==========================================");

            bool running = true;

            while (running)
            {
                DisplayMainMenu();

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            // Add a new product
                            Console.Write("Enter Product ID: ");
                            int productID = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter Product Name: ");
                            string name = Console.ReadLine() ?? "";

                            Console.Write("Enter Description: ");
                            string description = Console.ReadLine() ?? "";

                            Console.Write("Enter Price: ");
                            decimal price = decimal.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter Quantity in Stock: ");
                            int quantity = int.Parse(Console.ReadLine() ?? "0");

                            Product newProduct = new Product(
                                productID,
                                name,
                                description,
                                price,
                                quantity
                            );

                            inventory.AddProduct(newProduct);

                            Console.WriteLine("Product added successfully!");
                            break;

                        case "2":
                            // View all products
                            Console.WriteLine("\n===== INVENTORY =====");
                            inventory.DisplayInventory();
                            break;

                        case "3":
                            // Update product information
                            Console.Write("Enter Product ID to update: ");
                            int updateID = int.Parse(Console.ReadLine() ?? "0");

                            Console.Write("Enter New Name: ");
                            string newName = Console.ReadLine() ?? "";

                            Console.Write("Enter New Description: ");
                            string newDescription = Console.ReadLine() ?? "";

                            Console.Write("Enter New Price: ");
                            decimal newPrice = decimal.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            inventory.UpdateProduct(
                                updateID,
                                newName,
                                newDescription,
                                newPrice
                            );

                            Console.WriteLine("Product updated successfully!");
                            break;

                        case "4":
                            // Remove a product
                            Console.Write("Enter Product ID to remove: ");
                            int removeID = int.Parse(Console.ReadLine() ?? "0");

                            inventory.RemoveProduct(removeID);

                            Console.WriteLine("Product removed successfully!");
                            break;

                        case "5":
                            // Add stock
                            Console.Write("Enter Product ID: ");
                            int addStockID = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            Product? addProduct = inventory.Products
                                .FirstOrDefault(
                                    p => p.ProductID == addStockID
                                );

                            if (addProduct == null)
                            {
                                Console.WriteLine("Product not found.");
                                break;
                            }

                            Console.Write("Enter quantity to add: ");
                            int addQuantity = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            addProduct.AddStock(addQuantity);
                            inventory.SaveProduct(addProduct);

                            Console.WriteLine("Stock added successfully!");
                            break;

                        case "6":
                            // Remove stock
                            Console.Write("Enter Product ID: ");
                            int removeStockID = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            Product? stockProduct = inventory.Products
                                .FirstOrDefault(
                                    p => p.ProductID == removeStockID
                                );

                            if (stockProduct == null)
                            {
                                Console.WriteLine("Product not found.");
                                break;
                            }

                            Console.Write("Enter quantity to remove: ");
                            int removeQuantity = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            stockProduct.RemoveStock(removeQuantity);
                            inventory.SaveProduct(stockProduct);

                            Console.WriteLine("Stock removed successfully!");
                            break;

                        case "7":
                            // Check low stock
                            Console.WriteLine("\n===== LOW STOCK PRODUCTS =====");

                            List<Product> lowStockProducts =
                                inventory.CheckLowStock();

                            if (lowStockProducts.Count == 0)
                            {
                                Console.WriteLine(
                                    "No products currently have low stock."
                                );
                            }
                            else
                            {
                                foreach (Product product in lowStockProducts)
                                {
                                    product.DisplayProduct();
                                }
                            }
                            break;

                        case "8":
                            // Record a sale
                            Console.Write("Enter Product ID: ");
                            int saleProductID = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            Product? saleProduct = inventory.Products
                                .FirstOrDefault(
                                    p => p.ProductID == saleProductID
                                );

                            if (saleProduct == null)
                            {
                                Console.WriteLine("Product not found.");
                                break;
                            }

                            Console.Write("Enter Quantity Sold: ");
                            int quantitySold = int.Parse(
                                Console.ReadLine() ?? "0"
                            );

                            if (quantitySold <= 0)
                            {
                                Console.WriteLine(
                                    "Quantity sold must be greater than zero."
                                );
                                break;
                            }

                            if (quantitySold > saleProduct.QuantityInStock)
                            {
                                Console.WriteLine(
                                    "Not enough stock available."
                                );
                                break;
                            }

                            Sale sale = new Sale(nextSaleID);

                            SaleItem saleItem = new SaleItem(
                                nextSaleItemID,
                                saleProduct.ProductID,
                                quantitySold,
                                saleProduct.Price
                            );

                            saleProduct.RemoveStock(quantitySold);

                            sale.AddSaleItem(saleItem);
                            sale.CalculateTotal();

                            // Save the sale and its item to SQLite
                            saleDatabase.AddSale(sale, saleItem);

                            // Save the updated inventory quantity
                            inventory.SaveProduct(saleProduct);

                            sales.Add(sale);

                            nextSaleID++;
                            nextSaleItemID++;

                            Console.WriteLine("Sale recorded successfully!");
                            Console.WriteLine(
                                $"Sale Total: {sale.TotalAmount:C}"
                            );
                            break;

                        case "9":
    // View all sales saved in the database
    Console.WriteLine("\n===== SALES HISTORY =====");

    List<Sale> savedSales = saleDatabase.GetAllSales();

    if (savedSales.Count == 0)
    {
        Console.WriteLine("No sales have been recorded.");
    }
    else
    {
        foreach (Sale recordedSale in savedSales)
        {
            recordedSale.DisplaySale();
            Console.WriteLine("-------------------------");
        }
    }

    break;

                        case "10":
                            // Exit application
                            running = false;
                            Console.WriteLine(
                                "Thank you for using the inventory system!"
                            );
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Please select 1 through 10."
                            );
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine();
            }
        }

        // Display the main application menu
        private static void DisplayMainMenu()
        {
            Console.WriteLine("\n============== MAIN MENU ==============");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Inventory");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Add Stock");
            Console.WriteLine("6. Remove Stock");
            Console.WriteLine("7. Check Low Stock");
            Console.WriteLine("8. Record Sale");
            Console.WriteLine("9. View Sales");
            Console.WriteLine("10. Exit");
            Console.WriteLine("=======================================");
        }
    }
}
