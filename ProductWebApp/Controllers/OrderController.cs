using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductWebApp.Models;
using ProductWebApp.Helpers;
using System.Net.Http.Json;

namespace ProductWebApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient client = new();

        public async Task<IActionResult> Index()
        {
            var url = await RegistryHelper.FindUrl("OrderService");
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
            var url = await RegistryHelper.FindUrl("OrderService");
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
            if (id == null)
                return View(new Order());

            var url = await RegistryHelper.FindUrl("OrderService");
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            var json = await client.GetStringAsync($"{url}/api/orders/{id}");
            var order = JsonConvert.DeserializeObject<Order>(json);
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Save(Order order)
        {
            var url = await RegistryHelper.FindUrl("OrderService");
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
            var url = await RegistryHelper.FindUrl("OrderService");
            if (string.IsNullOrEmpty(url))
                return Content("❌ Không tìm thấy OrderService!");

            await client.DeleteAsync($"{url}/api/orders/{id}");
            return RedirectToAction("Index");
        }
    }
}
