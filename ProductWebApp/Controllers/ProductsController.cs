using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using QuanLySanPham.MVC.Models;
using ProductWebApp.Helpers;
using System.Text;
using System.Text.Json;

namespace QuanLySanPham.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;
        private readonly IConfiguration _configuration;

        public ProductsController(IHttpClientFactory factory, IOptions<ApiSettings> settings, IConfiguration configuration)
        {
            _client = factory.CreateClient();
            _baseUrl = settings.Value.BaseUrl;
            _configuration = configuration;
        }

        private async Task<string?> GetProductServiceUrl()
        {
            // Ưu tiên sử dụng ServiceRegistry nếu có
            var registryUrl = _configuration.GetSection("ServiceRegistry:Url").Value;
            if (!string.IsNullOrEmpty(registryUrl))
            {
                var serviceUrl = await RegistryHelper.FindUrl("ProductService", registryUrl);
                if (!string.IsNullOrEmpty(serviceUrl))
                {
                    return serviceUrl;
                }
            }
            // Fallback về BaseUrl từ appsettings
            return _baseUrl;
        }

        public async Task<IActionResult> Index()
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            var res = await _client.GetAsync($"{baseUrl}/products");
            if (!res.IsSuccessStatusCode) return View(new List<Product>());
            var data = await res.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<Product>>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(products);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync($"{baseUrl}/products", content);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            var res = await _client.GetAsync($"{baseUrl}/products/{id}");
            if (!res.IsSuccessStatusCode) return NotFound();
            var data = await res.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<Product>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PutAsync($"{baseUrl}/products/{product.Id}", content);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            await _client.DeleteAsync($"{baseUrl}/products/{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var baseUrl = await GetProductServiceUrl();
            if (string.IsNullOrEmpty(baseUrl)) baseUrl = _baseUrl;

            var res = await _client.GetAsync($"{baseUrl}/products/{id}");
            if (!res.IsSuccessStatusCode)
                return NotFound();

            var data = await res.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<Product>(data, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(product);
        }

    }
}
