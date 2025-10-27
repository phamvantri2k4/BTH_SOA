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
    }
}
