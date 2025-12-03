using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Helpers;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        static List<Order> orders = new()
        {
            new Order 
            { 
                Id = 1, 
                CustomerName = "An", 
                CustomerEmail = "an@gmail.com", 
                Amount = 120000, 
                Status = "Completed",
                OrderItems = new List<OrderItem>()
            },
            new Order 
            { 
                Id = 2, 
                CustomerName = "Bình", 
                CustomerEmail = "binh@gmail.com", 
                Amount = 230000, 
                Status = "Pending",
                OrderItems = new List<OrderItem>()
            }
        };

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(orders);

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            // Validate và xử lý OrderItems
            if (order.OrderItems != null && order.OrderItems.Count > 0)
            {
                var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
                
                foreach (var item in order.OrderItems)
                {
                    // Validate sản phẩm từ ProductService
                    if (!string.IsNullOrEmpty(productServiceUrl))
                    {
                        try
                        {
                            var response = await _httpClient.GetAsync($"{productServiceUrl}/products/{item.ProductId}");
                            if (response.IsSuccessStatusCode)
                            {
                                var productJson = await response.Content.ReadAsStringAsync();
                                var product = JsonSerializer.Deserialize<JsonElement>(productJson);
                                
                                // Kiểm tra số lượng tồn kho
                                if (product.TryGetProperty("quantity", out var quantityProp))
                                {
                                    var availableQuantity = quantityProp.GetInt32();
                                    if (item.Quantity > availableQuantity)
                                    {
                                        return BadRequest(new { 
                                            message = $"Sản phẩm {item.ProductName} không đủ số lượng. Còn lại: {availableQuantity}" 
                                        });
                                    }
                                }
                                
                                // Lấy tên sản phẩm nếu chưa có
                                if (string.IsNullOrEmpty(item.ProductName) && product.TryGetProperty("name", out var nameProp))
                                {
                                    item.ProductName = nameProp.GetString() ?? "";
                                }
                                
                                // Lấy giá nếu chưa có
                                if (item.UnitPrice == 0 && product.TryGetProperty("price", out var priceProp))
                                {
                                    item.UnitPrice = priceProp.GetDecimal();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Lỗi khi validate sản phẩm {item.ProductId}: {ex.Message}");
                        }
                    }
                    
                    // Tính tổng tiền cho từng item
                    item.TotalPrice = item.Quantity * item.UnitPrice;
                    item.OrderId = 0; // Sẽ được set sau khi tạo order
                }
                
                // Tính tổng tiền đơn hàng từ OrderItems
                order.Amount = order.OrderItems.Sum(item => item.TotalPrice);
            }
            
            // Khởi tạo OrderItems nếu null
            if (order.OrderItems == null)
            {
                order.OrderItems = new List<OrderItem>();
            }

            order.Id = orders.Count == 0 ? 1 : orders.Max(o => o.Id) + 1;
            order.CreatedAt = DateTime.Now;
            order.UpdatedAt = DateTime.Now;
            
            // Set OrderId cho các OrderItems
            foreach (var item in order.OrderItems)
            {
                item.OrderId = order.Id;
            }
            
            orders.Add(order);
            return Ok(order);
        }

        // 🔗 Endpoint để lấy thông tin sản phẩm từ ProductService
        [HttpGet("products/{productId}")]
        public async Task<IActionResult> GetProductInfo(int productId)
        {
            var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
            if (string.IsNullOrEmpty(productServiceUrl))
            {
                return NotFound(new { message = "❌ Không tìm thấy ProductService trong Service Registry!" });
            }

            try
            {
                var response = await _httpClient.GetAsync($"{productServiceUrl}/products/{productId}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {productId}" });
                }

                var productJson = await response.Content.ReadAsStringAsync();
                var product = JsonSerializer.Deserialize<object>(productJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi khi gọi ProductService: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Order order)
        {
            var old = orders.FirstOrDefault(o => o.Id == id);
            if (old == null) return NotFound();

            // Validate và xử lý OrderItems nếu có
            if (order.OrderItems != null && order.OrderItems.Count > 0)
            {
                var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
                
                foreach (var item in order.OrderItems)
                {
                    // Validate sản phẩm từ ProductService
                    if (!string.IsNullOrEmpty(productServiceUrl))
                    {
                        try
                        {
                            var response = await _httpClient.GetAsync($"{productServiceUrl}/products/{item.ProductId}");
                            if (response.IsSuccessStatusCode)
                            {
                                var productJson = await response.Content.ReadAsStringAsync();
                                var product = JsonSerializer.Deserialize<JsonElement>(productJson);
                                
                                // Kiểm tra số lượng tồn kho
                                if (product.TryGetProperty("quantity", out var quantityProp))
                                {
                                    var availableQuantity = quantityProp.GetInt32();
                                    if (item.Quantity > availableQuantity)
                                    {
                                        return BadRequest(new { 
                                            message = $"Sản phẩm {item.ProductName} không đủ số lượng. Còn lại: {availableQuantity}" 
                                        });
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Lỗi khi validate sản phẩm {item.ProductId}: {ex.Message}");
                        }
                    }
                    
                    // Tính tổng tiền cho từng item
                    item.TotalPrice = item.Quantity * item.UnitPrice;
                    item.OrderId = id;
                }
                
                // Tính tổng tiền đơn hàng từ OrderItems
                order.Amount = order.OrderItems.Sum(item => item.TotalPrice);
                old.OrderItems = order.OrderItems;
            }

            old.CustomerName = order.CustomerName;
            old.CustomerEmail = order.CustomerEmail;
            old.Amount = order.Amount;
            old.Status = order.Status;
            old.UpdatedAt = DateTime.Now;

            return Ok(old);
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            return Ok(order);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var o = orders.FirstOrDefault(x => x.Id == id);
            if (o == null) return NotFound();
            orders.Remove(o);
            return Ok();
        }

        // ✅ Hoàn tất đơn hàng - chuyển trạng thái sang Completed và giảm số lượng sản phẩm
        [HttpPost("{id}/complete")]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            if (order.Status == "Completed")
                return BadRequest(new { message = "Đơn hàng đã được hoàn tất rồi!" });

            // Giảm số lượng sản phẩm trong ProductService khi hoàn tất đơn hàng
            if (order.OrderItems != null && order.OrderItems.Count > 0)
            {
                var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
                if (!string.IsNullOrEmpty(productServiceUrl))
                {
                    var errors = new List<string>();
                    
                    foreach (var item in order.OrderItems)
                    {
                        try
                        {
                            // Gọi ProductService để giảm số lượng
                            var reduceRequest = new { quantity = item.Quantity };
                            var response = await _httpClient.PatchAsJsonAsync(
                                $"{productServiceUrl}/products/{item.ProductId}/reduce-quantity", 
                                reduceRequest);
                            
                            if (!response.IsSuccessStatusCode)
                            {
                                var errorContent = await response.Content.ReadAsStringAsync();
                                errors.Add($"Lỗi khi giảm số lượng sản phẩm {item.ProductName}: {errorContent}");
                            }
                            else
                            {
                                Console.WriteLine($"✅ Đã giảm {item.Quantity} sản phẩm {item.ProductName} (ID: {item.ProductId})");
                            }
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Lỗi khi giảm số lượng sản phẩm {item.ProductName}: {ex.Message}");
                        }
                    }
                    
                    if (errors.Count > 0)
                    {
                        return BadRequest(new { 
                            message = "Có lỗi xảy ra khi cập nhật số lượng sản phẩm", 
                            errors 
                        });
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Không tìm thấy ProductService, không thể giảm số lượng sản phẩm");
                }
            }

            order.Status = "Completed";
            order.UpdatedAt = DateTime.Now;

            return Ok(new { 
                message = "Đơn hàng đã được hoàn tất thành công và số lượng sản phẩm đã được cập nhật!", 
                order 
            });
        }

        // ✅ Hủy đơn hàng - chuyển trạng thái sang Cancelled và hoàn trả số lượng sản phẩm (nếu đã Completed)
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            if (order.Status == "Completed")
            {
                // Nếu đơn hàng đã hoàn tất, cần hoàn trả số lượng sản phẩm
                if (order.OrderItems != null && order.OrderItems.Count > 0)
                {
                    var productServiceUrl = await ServiceRegistryHelper.FindServiceUrl("ProductService");
                    if (!string.IsNullOrEmpty(productServiceUrl))
                    {
                        foreach (var item in order.OrderItems)
                        {
                            try
                            {
                                // Gọi ProductService để tăng lại số lượng (hoàn trả)
                                var increaseRequest = new { quantity = item.Quantity };
                                var response = await _httpClient.PatchAsJsonAsync(
                                    $"{productServiceUrl}/products/{item.ProductId}/increase-quantity", 
                                    increaseRequest);
                                
                                if (response.IsSuccessStatusCode)
                                {
                                    Console.WriteLine($"✅ Đã hoàn trả {item.Quantity} sản phẩm {item.ProductName} (ID: {item.ProductId})");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"⚠️ Lỗi khi hoàn trả sản phẩm {item.ProductName}: {ex.Message}");
                            }
                        }
                    }
                }
            }

            if (order.Status == "Cancelled")
                return BadRequest(new { message = "Đơn hàng đã bị hủy rồi!" });

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.Now;

            return Ok(new { 
                message = "Đơn hàng đã được hủy thành công!", 
                order 
            });
        }
    }
}
