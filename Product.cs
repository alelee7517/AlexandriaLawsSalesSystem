
namespace AlexandriaLaws
{
    public class Product : InventoryItem, IDisplayable
    {
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int QuantityInStock { get; private set; }

        public Product(int productID, string name, string description,
                       decimal price, int quantityInStock)
            : base(productID, name)
        {
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (quantityInStock < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            Description = description;
            Price = price;
            QuantityInStock = quantityInStock;
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            QuantityInStock += quantity;
        }

        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (quantity > QuantityInStock)
                throw new InvalidOperationException("Not enough stock available.");

            QuantityInStock -= quantity;
        }

        public void UpdateProduct(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            Name = name;
            Description = description;
            Price = price;
        }

        public void DisplayProduct()
        {
            Console.WriteLine(GetDisplayText());
        }

        public override string GetDisplayText()
        {
            return $"Product ID: {ProductID}\n" +
                   $"Name: {Name}\n" +
                   $"Description: {Description}\n" +
                   $"Price: {Price:C}\n" +
                   $"Quantity in Stock: {QuantityInStock}";
        }
    }
}
