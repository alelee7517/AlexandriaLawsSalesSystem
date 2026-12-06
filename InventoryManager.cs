
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Manages inventory products and saves changes
 *              to the SQLite database.
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace AlexandriaLaws
{
    public class InventoryManager
    {
        private List<Product> products;

        private readonly ProductDatabase productDatabase =
            new ProductDatabase();

        // Load saved products when the inventory manager starts
        public InventoryManager()
        {
            products = productDatabase.GetAllProducts();
        }

        // Allow the program to access the product list
        public List<Product> Products
        {
            get { return products; }
        }

        // Add a new product
        public void AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (products.Any(p => p.ProductID == product.ProductID))
                throw new ArgumentException(
                    "A product with this ID already exists.");

            productDatabase.AddProduct(product);
            products.Add(product);
        }

        // Remove a product
        public void RemoveProduct(int productID)
        {
            Product? product = products.FirstOrDefault(
                p => p.ProductID == productID);

            if (product == null)
                throw new ArgumentException("Product not found.");

            productDatabase.DeleteProduct(productID);
            products.Remove(product);
        }

        // Update an existing product
        public void UpdateProduct(
            int productID,
            string name,
            string description,
            decimal price)
        {
            Product? product = products.FirstOrDefault(
                p => p.ProductID == productID);

            if (product == null)
                throw new ArgumentException("Product not found.");

            product.UpdateProduct(name, description, price);

            productDatabase.UpdateProduct(product);
        }

        // Save changes to a product after stock adjustments
        public void SaveProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            productDatabase.UpdateProduct(product);
        }

        // Display all products
        public void DisplayInventory()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (Product product in products)
            {
                product.DisplayProduct();
            }
        }

        // Return products with stock below the minimum amount
        public List<Product> CheckLowStock(int minimumStock = 5)
        {
            return products
                .Where(p => p.QuantityInStock <= minimumStock)
                .ToList();
        }
    }
}
