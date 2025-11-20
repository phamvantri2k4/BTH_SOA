using System;

namespace ProductWebApp.Models
{
    public class OrderReport
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? FulfilledAt { get; set; }
        public decimal Profit => TotalAmount - TotalCost;
    }
}

