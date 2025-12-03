using System.Text.Json.Serialization;

namespace ProductWebApp.Models
{
    public class FinancialSummary
    {
        [JsonPropertyName("orderRevenue")]
        public decimal OrderRevenue { get; set; }

        [JsonPropertyName("orderCost")]
        public decimal OrderCost { get; set; }

        [JsonPropertyName("orderProfit")]
        public decimal OrderProfit { get; set; }

        [JsonPropertyName("totalOrders")]
        public int TotalOrders { get; set; }

        [JsonPropertyName("completedOrders")]
        public int CompletedOrders { get; set; }

        [JsonPropertyName("pendingOrders")]
        public int PendingOrders { get; set; }

        [JsonPropertyName("processingOrders")]
        public int ProcessingOrders { get; set; }

        [JsonPropertyName("cancelledOrders")]
        public int CancelledOrders { get; set; }

        [JsonPropertyName("totalProducts")]
        public int TotalProducts { get; set; }

        [JsonPropertyName("totalStock")]
        public int TotalStock { get; set; }

        [JsonPropertyName("totalUnitsSold")]
        public int TotalUnitsSold { get; set; }

        [JsonPropertyName("totalInventoryValue")]
        public decimal TotalInventoryValue { get; set; }

        [JsonPropertyName("totalProfit")]
        public decimal TotalProfit { get; set; }

        [JsonPropertyName("averageOrderValue")]
        public decimal AverageOrderValue { get; set; }

        // Backward compatibility
        public decimal ProductRevenue => OrderRevenue;
        public decimal ProductCost => OrderCost;
        public decimal ProductProfit => OrderProfit;
    }
}

