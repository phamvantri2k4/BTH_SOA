using Microsoft.AspNetCore.Mvc;
using ProductWebApp.Helpers;
using ProductWebApp.Models;
using System.Net.Http.Json;

namespace ProductWebApp.Controllers
{
    public class ReportsController : Controller
    {
        private readonly HttpClient _client;

        public ReportsController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient();
        }

        public async Task<IActionResult> Financial()
        {
            var baseUrl = await RegistryHelper.FindUrl("ReportingService");
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            var summary = await _client.GetFromJsonAsync<FinancialSummary>($"{baseUrl}/api/reports/financials");
            return View(summary);
        }

        public async Task<IActionResult> Products()
        {
            var baseUrl = await RegistryHelper.FindUrl("ReportingService");
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            var reports = await _client.GetFromJsonAsync<List<ProductReport>>($"{baseUrl}/api/reports/products");
            return View(reports ?? new List<ProductReport>());
        }

        public async Task<IActionResult> Orders()
        {
            var baseUrl = await RegistryHelper.FindUrl("ReportingService");
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Content("❌ Không tìm thấy ReportingService trong Service Registry!");

            var reports = await _client.GetFromJsonAsync<List<OrderReport>>($"{baseUrl}/api/reports/orders");
            return View(reports ?? new List<OrderReport>());
        }
    }
}

