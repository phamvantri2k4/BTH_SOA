using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Models;
using ReportingService.Helpers;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace ReportingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportingContext _context;
    private readonly HttpClient _httpClient;

    public ReportsController(ReportingContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<ProductReport>>> GetProductReports()
    {
        // Lấy dữ liệu thực từ ProductService và OrderService
        var products = await GetProductsFromProductService();
        var orders = await GetOrdersFromOrderService();
        
        // Chỉ tính đơn hàng đã hoàn tất
        var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
        
        // Tạo báo cáo cho từng sản phẩm
        var reports = new List<ProductReport>();
        
        foreach (var product in products)
        {
            // Tính số lượng đã bán và doanh thu từ đơn hàng
            var sales = completedOrders
                .Where(o => o.OrderItems != null)
                .SelectMany(o => o.OrderItems!)
                .Where(item => item.ProductId == product.Id)
                .ToList();
            
            var unitsSold = sales.Sum(s => s.Quantity);
            var revenue = sales.Sum(s => s.TotalPrice);
            var cost = revenue * 0.7m; // Giả sử chi phí = 70% doanh thu
            
            reports.Add(new ProductReport
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CurrentStock = product.Quantity,
                UnitsSold = unitsSold,
                Revenue = revenue,
                Cost = cost,
                InventoryValue = product.Price * product.Quantity,
                LastUpdated = DateTime.Now
            });
        }
        
        return Ok(reports.OrderByDescending(r => r.Revenue));
    }

    [HttpGet("products/{productId}")]
    public async Task<ActionResult<ProductReport>> GetProductReport(int productId)
    {
        // Lấy dữ liệu thực từ ProductService và OrderService
        var products = await GetProductsFromProductService();
        var product = products.FirstOrDefault(p => p.Id == productId);
        
        if (product == null)
        {
            return NotFound(new { message = $"Không tìm thấy sản phẩm {productId} trong ProductService!" });
        }
        
        var orders = await GetOrdersFromOrderService();
        var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
        
        // Tính số lượng đã bán và doanh thu từ đơn hàng
        var sales = completedOrders
            .Where(o => o.OrderItems != null)
            .SelectMany(o => o.OrderItems!)
            .Where(item => item.ProductId == productId)
            .ToList();
        
        var unitsSold = sales.Sum(s => s.Quantity);
        var revenue = sales.Sum(s => s.TotalPrice);
        var cost = revenue * 0.7m;
        
        var report = new ProductReport
        {
            ProductId = product.Id,
            ProductName = product.Name,
            CurrentStock = product.Quantity,
            UnitsSold = unitsSold,
            Revenue = revenue,
            Cost = cost,
            InventoryValue = product.Price * product.Quantity,
            LastUpdated = DateTime.Now
        };

        return Ok(report);
    }

    [HttpGet("products/summary")]
    public async Task<IActionResult> GetProductSummary()
    {
        // Lấy dữ liệu thực từ ProductService và OrderService
        var products = await GetProductsFromProductService();
        var orders = await GetOrdersFromOrderService();
        var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
        
        // Tính tổng hợp từ tất cả sản phẩm
        var totalStock = products.Sum(p => p.Quantity);
        var totalInventoryValue = products.Sum(p => p.Price * p.Quantity);
        
        // Tính từ đơn hàng đã hoàn tất
        var allSales = completedOrders
            .Where(o => o.OrderItems != null)
            .SelectMany(o => o.OrderItems!)
            .ToList();
        
        var totalUnitsSold = allSales.Sum(s => s.Quantity);
        var totalRevenue = allSales.Sum(s => s.TotalPrice);
        var totalCost = totalRevenue * 0.7m;
        var totalProfit = totalRevenue - totalCost;
        
        // Top sản phẩm bán chạy
        var topProducts = allSales
            .GroupBy(s => new { s.ProductId, s.ProductName })
            .Select(g => new
            {
                productId = g.Key.ProductId,
                productName = g.Key.ProductName,
                unitsSold = g.Sum(x => x.Quantity),
                revenue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(p => p.unitsSold)
            .Take(10)
            .ToList();

        var summary = new
        {
            totalProducts = products.Count,
            totalStock = totalStock,
            totalUnitsSold = totalUnitsSold,
            totalRevenue = totalRevenue,
            totalCost = totalCost,
            totalInventoryValue = totalInventoryValue,
            totalProfit = totalProfit,
            topSellingProducts = topProducts
        };

        return Ok(summary);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<IEnumerable<OrderReport>>> GetOrderReports()
    {
        // Lấy dữ liệu thực từ OrderService
        var orders = await GetOrdersFromOrderService();
        
        // Tạo báo cáo từ dữ liệu thực
        var reports = orders.Select(order => new OrderReport
        {
            OrderId = order.Id,
            CustomerName = order.CustomerName,
            TotalAmount = order.Amount,
            TotalCost = CalculateOrderCost(order), // Tính chi phí dựa trên giá gốc sản phẩm
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            FulfilledAt = order.Status == "Completed" ? order.UpdatedAt : null
        }).OrderByDescending(r => r.CreatedAt).ToList();

        return Ok(reports);
    }

    private decimal CalculateOrderCost(OrderDto order)
    {
        // Giả sử chi phí = 70% của doanh thu (có thể điều chỉnh)
        // Hoặc có thể lấy từ ProductService nếu có thông tin giá gốc
        return order.Amount * 0.7m;
    }

    [HttpGet("orders/{orderId}")]
    public async Task<ActionResult<OrderReport>> GetOrderReport(int orderId)
    {
        var report = await _context.OrderReports
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (report == null)
        {
            return NotFound(new { message = $"Không tìm thấy báo cáo cho đơn hàng {orderId}" });
        }

        return Ok(report);
    }

    [HttpGet("orders/summary")]
    public async Task<IActionResult> GetOrderSummary()
    {
        // Lấy dữ liệu thực từ OrderService
        var orders = await GetOrdersFromOrderService();
        
        // Chỉ tính đơn hàng đã hoàn tất cho doanh thu
        var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
        
        var summary = new
        {
            totalOrders = orders.Count,
            completedOrders = completedOrders.Count,
            pendingOrders = orders.Count(o => o.Status == "Pending"),
            processingOrders = orders.Count(o => o.Status == "Processing"),
            cancelledOrders = orders.Count(o => o.Status == "Cancelled"),
            // Doanh thu chỉ tính từ đơn hàng đã hoàn tất
            totalRevenue = completedOrders.Sum(o => o.Amount),
            totalCost = completedOrders.Sum(o => CalculateOrderCost(o)),
            totalProfit = completedOrders.Sum(o => o.Amount - CalculateOrderCost(o)),
            averageOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.Amount) : 0
        };

        return Ok(summary);
    }

    [HttpGet("financials")]
    public async Task<IActionResult> GetFinancialOverview()
    {
        // Lấy dữ liệu thực từ các service
        var orders = await GetOrdersFromOrderService();
        var products = await GetProductsFromProductService();
        
        // Chỉ tính đơn hàng đã hoàn tất
        var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
        
        // Tính doanh thu từ đơn hàng
        var orderRevenue = completedOrders.Sum(o => o.Amount);
        var orderCost = completedOrders.Sum(o => CalculateOrderCost(o));
        var orderProfit = orderRevenue - orderCost;
        
        // Tính thống kê sản phẩm từ đơn hàng
        var productStats = CalculateProductStatsFromOrders(completedOrders, products);
        
        var overview = new
        {
            // Doanh thu từ đơn hàng
            orderRevenue = orderRevenue,
            orderCost = orderCost,
            orderProfit = orderProfit,
            
            // Thống kê đơn hàng
            totalOrders = orders.Count,
            completedOrders = completedOrders.Count,
            pendingOrders = orders.Count(o => o.Status == "Pending"),
            processingOrders = orders.Count(o => o.Status == "Processing"),
            cancelledOrders = orders.Count(o => o.Status == "Cancelled"),
            
            // Thống kê sản phẩm
            totalProducts = products.Count,
            totalStock = products.Sum(p => p.Quantity),
            totalUnitsSold = productStats.totalUnitsSold,
            totalInventoryValue = products.Sum(p => p.Price * p.Quantity),
            
            // Tổng lợi nhuận
            totalProfit = orderProfit,
            
            // Thống kê bổ sung
            averageOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.Amount) : 0,
            topSellingProducts = productStats.topSellingProducts
        };
        
        return Ok(overview);
    }

    private (int totalUnitsSold, List<object> topSellingProducts) CalculateProductStatsFromOrders(
        List<OrderDto> completedOrders, List<ProductDto> products)
    {
        var productSales = new Dictionary<int, (string name, int quantity, decimal revenue)>();
        
        foreach (var order in completedOrders)
        {
            if (order.OrderItems != null)
            {
                foreach (var item in order.OrderItems)
                {
                    if (!productSales.ContainsKey(item.ProductId))
                    {
                        var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                        productSales[item.ProductId] = (
                            product?.Name ?? item.ProductName,
                            0,
                            0
                        );
                    }
                    
                    var current = productSales[item.ProductId];
                    productSales[item.ProductId] = (
                        current.name,
                        current.quantity + item.Quantity,
                        current.revenue + item.TotalPrice
                    );
                }
            }
        }
        
        var totalUnitsSold = productSales.Values.Sum(p => p.quantity);
        var topSelling = productSales
            .OrderByDescending(p => p.Value.quantity)
            .Take(10)
            .Select(p => new
            {
                productId = p.Key,
                productName = p.Value.name,
                unitsSold = p.Value.quantity,
                revenue = p.Value.revenue
            })
            .ToList();
        
        return (totalUnitsSold, topSelling.Cast<object>().ToList());
    }

    // 🔗 Đồng bộ dữ liệu từ OrderService
    [HttpPost("sync/orders")]
    public async Task<IActionResult> SyncOrdersFromOrderService()
    {
        try
        {
            var orderServiceUrl = await ServiceRegistryHelper.FindServiceUrl("OrderService");
            if (string.IsNullOrEmpty(orderServiceUrl))
            {
                return NotFound(new { message = "❌ Không tìm thấy OrderService trong Service Registry!" });
            }

            var response = await _httpClient.GetAsync($"{orderServiceUrl}/api/orders");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new { message = "Không thể lấy dữ liệu từ OrderService" });
            }

            var ordersJson = await response.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<object>>(ordersJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Console.WriteLine($"✅ Đã đồng bộ {orders?.Count ?? 0} đơn hàng từ OrderService");
            return Ok(new { message = $"Đã đồng bộ {orders?.Count ?? 0} đơn hàng từ OrderService", orders });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi đồng bộ dữ liệu từ OrderService: {ex.Message}" });
        }
    }

    // 🔗 Đồng bộ dữ liệu từ ProductService
    [HttpPost("sync/products")]
    public async Task<IActionResult> SyncProductsFromProductService()
    {
        try
        {
            var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
            if (string.IsNullOrEmpty(productServiceUrl))
            {
                return NotFound(new { message = "❌ Không tìm thấy ProductService trong Service Registry!" });
            }

            var response = await _httpClient.GetAsync($"{productServiceUrl}/products");
            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new { message = "Không thể lấy dữ liệu từ ProductService" });
            }

            var productsJson = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<object>>(productsJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Console.WriteLine($"✅ Đã đồng bộ {products?.Count ?? 0} sản phẩm từ ProductService");
            return Ok(new { message = $"Đã đồng bộ {products?.Count ?? 0} sản phẩm từ ProductService", products });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi đồng bộ dữ liệu từ ProductService: {ex.Message}" });
        }
    }

    // 🔗 Lấy dữ liệu trực tiếp từ OrderService (không lưu vào DB)
    [HttpGet("orders/live")]
    public async Task<IActionResult> GetLiveOrders()
    {
        try
        {
            var orders = await GetOrdersFromOrderService();
            return Ok(orders);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi gọi OrderService: {ex.Message}" });
        }
    }

    // Helper method để lấy đơn hàng từ OrderService
    private async Task<List<OrderDto>> GetOrdersFromOrderService()
    {
        var orderServiceUrl = await ServiceRegistryHelper.FindServiceUrl("OrderService");
        if (string.IsNullOrEmpty(orderServiceUrl))
        {
            throw new Exception("Không tìm thấy OrderService trong Service Registry!");
        }

        var response = await _httpClient.GetAsync($"{orderServiceUrl}/api/orders");
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Không thể lấy dữ liệu từ OrderService: {response.StatusCode}");
        }

        var ordersJson = await response.Content.ReadAsStringAsync();
        var orders = JsonSerializer.Deserialize<List<OrderDto>>(ordersJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return orders ?? new List<OrderDto>();
    }

    // 🔗 Lấy dữ liệu trực tiếp từ ProductService (không lưu vào DB)
    [HttpGet("products/live")]
    public async Task<IActionResult> GetLiveProducts()
    {
        try
        {
            var products = await GetProductsFromProductService();
            return Ok(products);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi gọi ProductService: {ex.Message}" });
        }
    }

    // Helper method để lấy sản phẩm từ ProductService
    private async Task<List<ProductDto>> GetProductsFromProductService()
    {
        var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
        if (string.IsNullOrEmpty(productServiceUrl))
        {
            throw new Exception("Không tìm thấy ProductService trong Service Registry!");
        }

        var response = await _httpClient.GetAsync($"{productServiceUrl}/products");
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Không thể lấy dữ liệu từ ProductService: {response.StatusCode}");
        }

        var productsJson = await response.Content.ReadAsStringAsync();
        var products = JsonSerializer.Deserialize<List<ProductDto>>(productsJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return products ?? new List<ProductDto>();
    }

    // 🔄 Đồng bộ và tính toán báo cáo từ dữ liệu thực
    [HttpPost("sync/all")]
    public async Task<IActionResult> SyncAllData()
    {
        try
        {
            var orders = await GetOrdersFromOrderService();
            var products = await GetProductsFromProductService();
            
            // Đồng bộ OrderReports
            var completedOrders = orders.Where(o => o.Status == "Completed").ToList();
            foreach (var order in completedOrders)
            {
                var existingReport = await _context.OrderReports
                    .FirstOrDefaultAsync(r => r.OrderId == order.Id);
                
                if (existingReport == null)
                {
                    existingReport = new OrderReport
                    {
                        OrderId = order.Id,
                        CustomerName = order.CustomerName,
                        TotalAmount = order.Amount,
                        TotalCost = CalculateOrderCost(order),
                        Status = order.Status,
                        CreatedAt = order.CreatedAt,
                        FulfilledAt = order.UpdatedAt
                    };
                    _context.OrderReports.Add(existingReport);
                }
                else
                {
                    existingReport.TotalAmount = order.Amount;
                    existingReport.TotalCost = CalculateOrderCost(order);
                    existingReport.Status = order.Status;
                    existingReport.FulfilledAt = order.Status == "Completed" ? order.UpdatedAt : null;
                }
            }
            
            // Đồng bộ ProductReports từ đơn hàng
            var productStats = CalculateProductStatsFromOrders(completedOrders, products);
            
            foreach (var product in products)
            {
                var existingReport = await _context.ProductReports
                    .FirstOrDefaultAsync(r => r.ProductId == product.Id);
                
                var sales = completedOrders
                    .Where(o => o.OrderItems != null)
                    .SelectMany(o => o.OrderItems!)
                    .Where(item => item.ProductId == product.Id)
                    .ToList();
                
                var unitsSold = sales.Sum(s => s.Quantity);
                var revenue = sales.Sum(s => s.TotalPrice);
                
                if (existingReport == null)
                {
                    existingReport = new ProductReport
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        CurrentStock = product.Quantity,
                        UnitsSold = unitsSold,
                        Revenue = revenue,
                        Cost = revenue * 0.7m, // Giả sử chi phí = 70% doanh thu
                        InventoryValue = product.Price * product.Quantity,
                        LastUpdated = DateTime.Now
                    };
                    _context.ProductReports.Add(existingReport);
                }
                else
                {
                    existingReport.CurrentStock = product.Quantity;
                    existingReport.UnitsSold = unitsSold;
                    existingReport.Revenue = revenue;
                    existingReport.Cost = revenue * 0.7m;
                    existingReport.InventoryValue = product.Price * product.Quantity;
                    existingReport.LastUpdated = DateTime.Now;
                }
            }
            
            await _context.SaveChangesAsync();
            
            return Ok(new { 
                message = "Đã đồng bộ và cập nhật báo cáo thành công!",
                ordersSynced = orders.Count,
                productsSynced = products.Count
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Lỗi khi đồng bộ dữ liệu: {ex.Message}" });
        }
    }
}

