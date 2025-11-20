namespace ProductWebApp.Models
{
    public class FinancialSummary
    {
        public decimal ProductRevenue { get; set; }
        public decimal ProductCost { get; set; }
        public decimal ProductProfit { get; set; }
        public decimal OrderRevenue { get; set; }
        public decimal OrderCost { get; set; }
        public decimal OrderProfit { get; set; }
        public decimal TotalProfit { get; set; }
        public int TotalStock { get; set; }
        public int TotalUnitsSold { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
    }
}

