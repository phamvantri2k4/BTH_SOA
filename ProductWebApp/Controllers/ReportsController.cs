using Microsoft.AspNetCore.Mvc;
using ProductWebApp.Helpers;
using ProductWebApp.Models;
using System.Net.Http.Json;

namespace ProductWebApp.Controllers
{
    public class ReportsController : Controller
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;

        public ReportsController(IHttpClientFactory factory, IConfiguration configuration)
        {
            _client = factory.CreateClient();
            _configuration = configuration;
        }

        private string GetRegistryUrl()
        {
            return _configuration.GetSection("ServiceRegistry:Url").Value ?? "https://localhost:7032";
        }

        public async Task<IActionResult> Financial()
        {
            var registryUrl = GetRegistryUrl();
            var baseUrl = await RegistryHelper.FindUrl("ReportingService", registryUrl);
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            try
            {
                var summary = await _client.GetFromJsonAsync<FinancialSummary>($"{baseUrl}/api/reports/financials");
                return View(summary);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi lấy dữ liệu báo cáo: {ex.Message}";
                return View((FinancialSummary?)null);
            }
        }

        public async Task<IActionResult> Products()
        {
            var registryUrl = GetRegistryUrl();
            var baseUrl = await RegistryHelper.FindUrl("ReportingService", registryUrl);
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            var reports = await _client.GetFromJsonAsync<List<ProductReport>>($"{baseUrl}/api/reports/products");
            return View(reports ?? new List<ProductReport>());
        }

        public async Task<IActionResult> Orders()
        {
            var registryUrl = GetRegistryUrl();
            var baseUrl = await RegistryHelper.FindUrl("ReportingService", registryUrl);
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            var reports = await _client.GetFromJsonAsync<List<OrderReport>>($"{baseUrl}/api/reports/orders");
            return View(reports ?? new List<OrderReport>());
        }

        // 🔄 Đồng bộ dữ liệu từ OrderService và ProductService
        [HttpPost]
        public async Task<IActionResult> Sync()
        {
            var registryUrl = GetRegistryUrl();
            var baseUrl = await RegistryHelper.FindUrl("ReportingService", registryUrl);
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                TempData["ErrorMessage"] = "❌ Không tìm thấy ReportingService trong Service Registry!";
                return RedirectToAction("Financial");
            }

            try
            {
                var response = await _client.PostAsync($"{baseUrl}/api/reports/sync/all", null);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<dynamic>();
                    TempData["SuccessMessage"] = "✅ Đã đồng bộ dữ liệu thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Lỗi khi đồng bộ dữ liệu!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Lỗi: {ex.Message}";
            }

            return RedirectToAction("Financial");
        }
    }
}

