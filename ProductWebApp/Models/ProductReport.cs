using System;

namespace ProductWebApp.Models
{
    public class ProductReport
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentStock { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal InventoryValue { get; set; }
        public DateTime LastUpdated { get; set; }
        public decimal Profit => Revenue - Cost;
    }
}

