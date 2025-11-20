using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace ServiceConsumer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumerController : ControllerBase
    {
        private readonly HttpClient _client = new();

        // 🔹 GỌI ProductService
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>("https://localhost:7032/api/registry/all");

            if (registry == null || !registry.ContainsKey("ProductService"))
                return NotFound("❌ ProductService chưa đăng ký trong Service Registry!");

            var productUrl = registry["ProductService"];
            var products = await _client.GetFromJsonAsync<List<object>>($"{productUrl}/api/products");

            return Ok(products);
        }

        // 🔹 GỌI OrderService
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>("https://localhost:7032/api/registry/all");

            if (registry == null || !registry.ContainsKey("OrderService"))
                return NotFound("❌ OrderService chưa đăng ký trong Service Registry!");

            var orderUrl = registry["OrderService"];
            var orders = await _client.GetFromJsonAsync<List<object>>($"{orderUrl}/api/orders");

            return Ok(orders);
        }

        // 🔹 GỌI ReportingService để lấy tổng hợp tài chính
        [HttpGet("reports/financials")]
        public async Task<IActionResult> GetFinancialReports()
        {
            var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>("https://localhost:7032/api/registry/all");

            if (registry == null || !registry.ContainsKey("ReportingService"))
                return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

            var reportingUrl = registry["ReportingService"];
            var summary = await _client.GetFromJsonAsync<object>($"{reportingUrl}/api/reports/financials");

            return Ok(summary);
        }

        [HttpGet("reports/products")]
        public async Task<IActionResult> GetProductReports()
        {
            var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>("https://localhost:7032/api/registry/all");

            if (registry == null || !registry.ContainsKey("ReportingService"))
                return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

            var reportingUrl = registry["ReportingService"];
            var reports = await _client.GetFromJsonAsync<List<object>>($"{reportingUrl}/api/reports/products");

            return Ok(reports);
        }

        [HttpGet("reports/orders")]
        public async Task<IActionResult> GetOrderReports()
        {
            var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>("https://localhost:7032/api/registry/all");

            if (registry == null || !registry.ContainsKey("ReportingService"))
                return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

            var reportingUrl = registry["ReportingService"];
            var reports = await _client.GetFromJsonAsync<List<object>>($"{reportingUrl}/api/reports/orders");

            return Ok(reports);
        }
    }
}
