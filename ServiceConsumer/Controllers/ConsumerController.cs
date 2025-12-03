using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace ServiceConsumer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumerController : ControllerBase
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;

        public ConsumerController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _client = httpClientFactory.CreateClient();
            _configuration = configuration;
        }

        private string GetRegistryUrl()
        {
            return _configuration.GetSection("ServiceRegistry:Url").Value ?? "https://localhost:7032";
        }

        // 🔹 GỌI ProductService
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                if (registry == null || !registry.ContainsKey("ProductService"))
                    return NotFound("❌ ProductService chưa đăng ký trong Service Registry!");

                var productUrl = registry["ProductService"].TrimEnd('/');
                var products = await _client.GetFromJsonAsync<List<object>>($"{productUrl}/products");

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi ProductService: {ex.Message}" });
            }
        }

        // 🔹 GỌI OrderService
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                if (registry == null || !registry.ContainsKey("OrderService"))
                    return NotFound("❌ OrderService chưa đăng ký trong Service Registry!");

                var orderUrl = registry["OrderService"].TrimEnd('/');
                var orders = await _client.GetFromJsonAsync<List<object>>($"{orderUrl}/api/orders");

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi OrderService: {ex.Message}" });
            }
        }

        // 🔹 GỌI ReportingService để lấy tổng hợp tài chính
        [HttpGet("reports/financials")]
        public async Task<IActionResult> GetFinancialReports()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                if (registry == null || !registry.ContainsKey("ReportingService"))
                    return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

                var reportingUrl = registry["ReportingService"].TrimEnd('/');
                var summary = await _client.GetFromJsonAsync<object>($"{reportingUrl}/api/reports/financials");

                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi ReportingService: {ex.Message}" });
            }
        }

        [HttpGet("reports/products")]
        public async Task<IActionResult> GetProductReports()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                if (registry == null || !registry.ContainsKey("ReportingService"))
                    return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

                var reportingUrl = registry["ReportingService"].TrimEnd('/');
                var reports = await _client.GetFromJsonAsync<List<object>>($"{reportingUrl}/api/reports/products");

                return Ok(reports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi ReportingService: {ex.Message}" });
            }
        }

        [HttpGet("reports/orders")]
        public async Task<IActionResult> GetOrderReports()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                if (registry == null || !registry.ContainsKey("ReportingService"))
                    return NotFound("❌ ReportingService chưa đăng ký trong Service Registry!");

                var reportingUrl = registry["ReportingService"].TrimEnd('/');
                var reports = await _client.GetFromJsonAsync<List<object>>($"{reportingUrl}/api/reports/orders");

                return Ok(reports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi ReportingService: {ex.Message}" });
            }
        }

        // 🔹 Lấy danh sách tất cả services đã đăng ký
        [HttpGet("services")]
        public async Task<IActionResult> GetAllServices()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var registry = await _client.GetFromJsonAsync<Dictionary<string, string>>($"{registryUrl}/api/registry/all");

                return Ok(registry ?? new Dictionary<string, string>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi truy cập Service Registry: {ex.Message}" });
            }
        }
    }
}
