
namespace AlexandriaLaws
{
    public class SaleItem
    {
        public int SaleItemID { get; private set; }
        public int ProductID { get; private set; }
        public int QuantitySold { get; private set; }
        public decimal UnitPrice { get; private set; }

        public SaleItem(int saleItemID, int productID,
                        int quantitySold, decimal unitPrice)
        {
            if (quantitySold <= 0)
                throw new ArgumentException("Quantity sold must be greater than zero.");

            if (unitPrice < 0)
                throw new ArgumentException("Unit price cannot be negative.");

            SaleItemID = saleItemID;
            ProductID = productID;
            QuantitySold = quantitySold;
            UnitPrice = unitPrice;
        }

        public decimal CalculateLineTotal()
        {
            return QuantitySold * UnitPrice;
        }

        public void DisplaySaleItem()
        {
            Console.WriteLine(
                $"Product ID: {ProductID} | " +
                $"Quantity: {QuantitySold} | " +
                $"Unit Price: {UnitPrice:C} | " +
                $"Line Total: {CalculateLineTotal():C}");
        }
    }
}
