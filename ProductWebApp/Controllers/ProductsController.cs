using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using QuanLySanPham.MVC.Models;
using System.Text;
using System.Text.Json;

namespace QuanLySanPham.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public ProductsController(IHttpClientFactory factory, IOptions<ApiSettings> settings)
        {
            _client = factory.CreateClient();
            _baseUrl = settings.Value.BaseUrl;
        }

        public async Task<IActionResult> Index()
        {
            var res = await _client.GetAsync($"{_baseUrl}/products");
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
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync($"{_baseUrl}/products", content);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var res = await _client.GetAsync($"{_baseUrl}/products/{id}");
            if (!res.IsSuccessStatusCode) return NotFound();
            var data = await res.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<Product>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PutAsync($"{_baseUrl}/products/{product.Id}", content);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"{_baseUrl}/products/{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var res = await _client.GetAsync($"{_baseUrl}/products/{id}");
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
