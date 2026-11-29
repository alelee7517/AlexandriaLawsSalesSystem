
namespace AlexandriaLaws
{
    public class Sale : IDisplayable
    {
        private List<SaleItem> saleItems;

        public int SaleID { get; private set; }
        public DateTime SaleDate { get; private set; }
        public int ProductID
        {
            get
            {
                return saleItems.Count > 0 ? saleItems[0].ProductID : 0;
            }
        }

        public int QuantitySold
        {
            get
            {
                return saleItems.Sum(item => item.QuantitySold);
            }
        }

        public decimal TotalAmount { get; private set; }

        public Sale(int saleID)
        {
            SaleID = saleID;
            SaleDate = DateTime.Now;
            saleItems = new List<SaleItem>();
            TotalAmount = 0;
        }

        public void AddSaleItem(SaleItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            saleItems.Add(item);
            CalculateTotal();
        }

        public decimal CalculateTotal()
        {
            TotalAmount = saleItems.Sum(item => item.CalculateLineTotal());
            return TotalAmount;
        }

        public void DisplaySale()
        {
            Console.WriteLine(GetDisplayText());
        }

        public string GetDisplayText()
        {
            return $"Sale ID: {SaleID}\n" +
                   $"Sale Date: {SaleDate}\n" +
                   $"Number of Items: {saleItems.Count}\n" +
                   $"Total Quantity: {QuantitySold}\n" +
                   $"Total Amount: {TotalAmount:C}";
        }
    }
}
