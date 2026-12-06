
/*
 * Name: Alexandria Laws
 * Date: December 6, 2026
 * Assignment: SDC320 Course Project - Database Implementation
 * Description: Represents a sale and its individual sale items.
 */

using System;
using System.Collections.Generic;
using System.Linq;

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
                return saleItems.Count > 0
                    ? saleItems[0].ProductID
                    : 0;
            }
        }

        public int QuantitySold
        {
            get
            {
                return saleItems.Sum(
                    item => item.QuantitySold);
            }
        }

        public decimal TotalAmount { get; private set; }

        // Constructor for creating a new sale
        public Sale(int saleID)
        {
            SaleID = saleID;
            SaleDate = DateTime.Now;
            saleItems = new List<SaleItem>();
            TotalAmount = 0;
        }

        // Constructor for loading a saved sale
        public Sale(int saleID, DateTime saleDate)
        {
            SaleID = saleID;
            SaleDate = saleDate;
            saleItems = new List<SaleItem>();
            TotalAmount = 0;
        }

        // Add an item to the sale
        public void AddSaleItem(SaleItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            saleItems.Add(item);
            CalculateTotal();
        }

        // Calculate the total sale amount
        public decimal CalculateTotal()
        {
            TotalAmount = saleItems.Sum(
                item => item.CalculateLineTotal());

            return TotalAmount;
        }

        // Display sale information
        public void DisplaySale()
        {
            Console.WriteLine(GetDisplayText());
        }

        // Return sale information as text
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
