
namespace AlexandriaLaws
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InventoryManager inventory = new InventoryManager();

            List<Sale> sales = new List<Sale>();

            int nextSaleID = 1;
            int nextSaleItemID = 1;

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine(" SMALL BUSINESS SALES AND INVENTORY");
                Console.WriteLine("=================================");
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
                Console.WriteLine();
                Console.Write("Select an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                    {
                        Console.Write("Enter Product ID: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter Product Name: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Enter Product Description: ");
                        string description = Console.ReadLine()!;

                        Console.Write("Enter Product Price: ");
                        decimal price = decimal.Parse(Console.ReadLine()!);

                        Console.Write("Enter Quantity in Stock: ");
                        int quantity = int.Parse(Console.ReadLine()!);

                        try
                        {
                            Product newProduct = new Product(
                                productID, name, description, price, quantity);

                            inventory.AddProduct(newProduct);

                            Console.WriteLine("Product added successfully!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "2":
                    {
                        inventory.DisplayInventory();
                        break;
                    }

                    case "3":
                    {
                        Console.Write("Enter the Product ID to update: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter the new Product Name: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Enter the new Description: ");
                        string description = Console.ReadLine()!;

                        Console.Write("Enter the new Price: ");
                        decimal price = decimal.Parse(Console.ReadLine()!);

                        try
                        {
                            inventory.UpdateProduct(
                                productID, name, description, price);

                            Console.WriteLine("Product updated successfully!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "4":
                    {
                        Console.Write("Enter the Product ID to remove: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        try
                        {
                            inventory.RemoveProduct(productID);

                            Console.WriteLine("Product removed successfully!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "5":
                    {
                        Console.Write("Enter the Product ID: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter the quantity to add: ");
                        int quantity = int.Parse(Console.ReadLine()!);

                        Product? product = inventory.Products
                            .FirstOrDefault(p => p.ProductID == productID);

                        try
                        {
                            if (product == null)
                                throw new InvalidOperationException(
                                    "Product not found.");

                            product.AddStock(quantity);

                            Console.WriteLine("Stock added successfully!");
                            Console.WriteLine(
                                $"New quantity: {product.QuantityInStock}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "6":
                    {
                        Console.Write("Enter the Product ID: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter the quantity to remove: ");
                        int quantity = int.Parse(Console.ReadLine()!);

                        Product? product = inventory.Products
                            .FirstOrDefault(p => p.ProductID == productID);

                        try
                        {
                            if (product == null)
                                throw new InvalidOperationException(
                                    "Product not found.");

                            product.RemoveStock(quantity);

                            Console.WriteLine("Stock removed successfully!");
                            Console.WriteLine(
                                $"Remaining quantity: {product.QuantityInStock}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "7":
                    {
                        Console.WriteLine("Low Stock Products:");

                        List<Product> lowStock =
                            inventory.CheckLowStock();

                        if (lowStock.Count == 0)
                        {
                            Console.WriteLine("No low-stock products found.");
                        }
                        else
                        {
                            foreach (Product product in lowStock)
                            {
                                product.DisplayProduct();
                                Console.WriteLine("-------------------------");
                            }
                        }

                        break;
                    }

                    case "8":
                    {
                        Console.Write("Enter the Product ID: ");
                        int productID = int.Parse(Console.ReadLine()!);

                        Console.Write("Enter the quantity sold: ");
                        int quantity = int.Parse(Console.ReadLine()!);

                        Product? product = inventory.Products
                            .FirstOrDefault(p => p.ProductID == productID);

                        try
                        {
                            if (product == null)
                                throw new InvalidOperationException(
                                    "Product not found.");

                            Sale sale = new Sale(nextSaleID);

                            SaleItem saleItem = new SaleItem(
                                nextSaleItemID,
                                product.ProductID,
                                quantity,
                                product.Price
                            );

                            product.RemoveStock(quantity);

                            sale.AddSaleItem(saleItem);
                            sales.Add(sale);

                            nextSaleID++;
                            nextSaleItemID++;

                            Console.WriteLine("Sale recorded successfully!");
                            sale.DisplaySale();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    case "9":
                    {
                        if (sales.Count == 0)
                        {
                            Console.WriteLine(
                                "No sales have been recorded yet.");
                        }
                        else
                        {
                            Console.WriteLine("===== SALES HISTORY =====");

                            foreach (Sale sale in sales)
                            {
                                sale.DisplaySale();
                                Console.WriteLine("-------------------------");
                            }
                        }

                        break;
                    }

                    case "10":
                    {
                        running = false;
                        Console.WriteLine(
                            "Thank you for using the system!");
                        break;
                    }

                    default:
                    {
                        Console.WriteLine(
                            "Invalid selection. Try again.");
                        break;
                    }
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
    }
}

