using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductWebApp.Models;
using ProductWebApp.Helpers;
using System.Net.Http.Json;
using QuanLySanPham.MVC.Models;

namespace ProductWebApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient client = new();
        private readonly IConfiguration _configuration;

        public OrderController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string GetRegistryUrl()
        {
            return _configuration.GetSection("ServiceRegistry:Url").Value ?? "https://localhost:7032";
        }

        private async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                var registryUrl = GetRegistryUrl();
                var productServiceUrl = await RegistryHelper.FindUrl("ProductService", registryUrl);
                if (string.IsNullOrEmpty(productServiceUrl))
                {
                    // Fallback về BaseUrl từ appsettings
                    var baseUrl = _configuration.GetSection("ApiSettings:BaseUrl").Value ?? "https://localhost:7063";
                    productServiceUrl = baseUrl;
                }

                var response = await client.GetAsync($"{productServiceUrl}/products");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var products = JsonConvert.DeserializeObject<List<Product>>(json);
                    return products ?? new List<Product>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy danh sách sản phẩm: {ex.Message}");
            }
            return new List<Product>();
        }

        public async Task<IActionResult> Index()
        {
            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService trong Service Registry!");

            try
            {
                var json = await client.GetStringAsync($"{url}/api/orders");
                var data = JsonConvert.DeserializeObject<List<Order>>(json);
                return View(data);
            }
            catch (Exception ex)
            {
                return Content($"⚠️ Lỗi khi gọi OrderService: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            var json = await client.GetStringAsync($"{url}/api/orders/{id}");
            var order = JsonConvert.DeserializeObject<Order>(json);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var products = await GetProductsAsync();
            ViewBag.Products = products;

            if (id == null)
            {
                var newOrder = new Order { OrderItems = new List<OrderItem>() };
                return View(newOrder);
            }

            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            var json = await client.GetStringAsync($"{url}/api/orders/{id}");
            var order = JsonConvert.DeserializeObject<Order>(json);
            if (order != null && order.OrderItems == null)
            {
                order.OrderItems = new List<OrderItem>();
            }
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Order order)
        {
            // Tính toán tổng tiền từ OrderItems
            if (order.OrderItems != null && order.OrderItems.Count > 0)
            {
                order.Amount = order.OrderItems.Sum(item => item.TotalPrice);
            }

            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            if (order.Id == 0)
                await client.PostAsJsonAsync($"{url}/api/orders", order);
            else
                await client.PutAsJsonAsync($"{url}/api/orders/{order.Id}", order);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            await client.DeleteAsync($"{url}/api/orders/{id}");
            return RedirectToAction("Index");
        }

        // ✅ Hoàn tất đơn hàng
        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            try
            {
                var response = await client.PostAsync($"{url}/api/orders/{id}/complete", null);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đơn hàng đã được hoàn tất thành công!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Lỗi: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi hoàn tất đơn hàng: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ✅ Hủy đơn hàng
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var registryUrl = GetRegistryUrl();
            var url = await RegistryHelper.FindUrl("OrderService", registryUrl);
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            try
            {
                var response = await client.PostAsync($"{url}/api/orders/{id}/cancel", null);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đơn hàng đã được hủy thành công!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Lỗi: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi hủy đơn hàng: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
