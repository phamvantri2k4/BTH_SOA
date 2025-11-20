using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Models;

namespace ReportingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportingContext _context;

    public ReportsController(ReportingContext context)
    {
        _context = context;
    }

    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<ProductReport>>> GetProductReports()
    {
        var reports = await _context.ProductReports
            .AsNoTracking()
            .OrderByDescending(p => p.LastUpdated)
            .ToListAsync();

        return Ok(reports);
    }

    [HttpGet("products/{productId}")]
    public async Task<ActionResult<ProductReport>> GetProductReport(int productId)
    {
        var report = await _context.ProductReports
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (report == null)
        {
            return NotFound(new { message = $"Không tìm thấy báo cáo cho sản phẩm {productId}" });
        }

        return Ok(report);
    }

    [HttpGet("products/summary")]
    public async Task<IActionResult> GetProductSummary()
    {
        var reports = await _context.ProductReports.AsNoTracking().ToListAsync();

        var summary = new
        {
            totalStock = reports.Sum(r => r.CurrentStock),
            totalUnitsSold = reports.Sum(r => r.UnitsSold),
            totalRevenue = reports.Sum(r => r.Revenue),
            totalCost = reports.Sum(r => r.Cost),
            totalInventoryValue = reports.Sum(r => r.InventoryValue),
            totalProfit = reports.Sum(r => r.Revenue - r.Cost)
        };

        return Ok(summary);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<IEnumerable<OrderReport>>> GetOrderReports()
    {
        var reports = await _context.OrderReports
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(reports);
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
        var reports = await _context.OrderReports.AsNoTracking().ToListAsync();

        var summary = new
        {
            totalOrders = reports.Count,
            totalAmount = reports.Sum(r => r.TotalAmount),
            totalCost = reports.Sum(r => r.TotalCost),
            totalProfit = reports.Sum(r => r.TotalAmount - r.TotalCost),
            completedOrders = reports.Count(r => r.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)),
            pendingOrders = reports.Count(r => r.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        };

        return Ok(summary);
    }

    [HttpGet("financials")]
    public async Task<IActionResult> GetFinancialOverview()
    {
        var productReports = await _context.ProductReports.AsNoTracking().ToListAsync();
        var orderReports = await _context.OrderReports.AsNoTracking().ToListAsync();

        var totalProductProfit = productReports.Sum(r => r.Revenue - r.Cost);
        var totalOrderProfit = orderReports.Sum(r => r.TotalAmount - r.TotalCost);

        var overview = new
        {
            productRevenue = productReports.Sum(r => r.Revenue),
            productCost = productReports.Sum(r => r.Cost),
            productProfit = totalProductProfit,
            orderRevenue = orderReports.Sum(r => r.TotalAmount),
            orderCost = orderReports.Sum(r => r.TotalCost),
            orderProfit = totalOrderProfit,
            totalProfit = totalProductProfit + totalOrderProfit,
            totalStock = productReports.Sum(r => r.CurrentStock),
            totalUnitsSold = productReports.Sum(r => r.UnitsSold),
            totalInventoryValue = productReports.Sum(r => r.InventoryValue),
            totalOrders = orderReports.Count,
            completedOrders = orderReports.Count(r => r.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase)),
            pendingOrders = orderReports.Count(r => r.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        };
        return Ok(overview);
    }
}

