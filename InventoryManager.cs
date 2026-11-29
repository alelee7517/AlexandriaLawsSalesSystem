
namespace AlexandriaLaws
{
    public class InventoryManager
    {
        private List<Product> products;

        public List<Product> Products
        {
            get { return products; }
        }

        public InventoryManager()
        {
            products = new List<Product>();
        }

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (products.Any(p => p.ProductID == product.ProductID))
                throw new InvalidOperationException("Product ID already exists.");

            products.Add(product);
        }

        public void RemoveProduct(int productID)
        {
            Product? product = products.FirstOrDefault(
    p => p.ProductID == productID);

            if (product == null)
                throw new InvalidOperationException("Product not found.");

            products.Remove(product);
        }

        public void UpdateProduct(int productID, string name,
                                  string description, decimal price)
        {
            Product? product = products.FirstOrDefault(
    p => p.ProductID == productID);

            if (product == null)
                throw new InvalidOperationException("Product not found.");

            product.UpdateProduct(name, description, price);
        }

        public void DisplayInventory()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Inventory is currently empty.");
                return;
            }

            foreach (Product product in products)
            {
                product.DisplayProduct();
                Console.WriteLine("-------------------------");
            }
        }

        public List<Product> CheckLowStock(int minimumStock = 5)
        {
            return products
                .Where(p => p.QuantityInStock <= minimumStock)
                .ToList();
        }
    }
}
