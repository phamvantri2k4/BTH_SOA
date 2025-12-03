using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductContext _context;

        public ProductsController(ProductContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        // GET /products/{id} → Lấy thông tin chi tiết sản phẩm
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();
            return product;
        }

        // POST /products → Thêm sản phẩm mới
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT /products/{id} → Cập nhật sản phẩm
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.Id)
                return BadRequest();

            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Quantity = product.Quantity;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /products/{id} → Xóa sản phẩm
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH /products/{id}/reduce-quantity → Giảm số lượng sản phẩm (khi bán hàng)
        [HttpPatch("{id}/reduce-quantity")]
        public async Task<IActionResult> ReduceQuantity(int id, [FromBody] ReduceQuantityRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });

            if (request.Quantity <= 0)
                return BadRequest(new { message = "Số lượng phải lớn hơn 0" });

            if (product.Quantity < request.Quantity)
                return BadRequest(new { message = $"Số lượng tồn kho không đủ. Hiện có: {product.Quantity}, yêu cầu: {request.Quantity}" });

            product.Quantity -= request.Quantity;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { 
                message = $"Đã giảm {request.Quantity} sản phẩm. Tồn kho còn lại: {product.Quantity}",
                product 
            });
        }

        // PATCH /products/{id}/increase-quantity → Tăng số lượng sản phẩm (khi hủy đơn hàng)
        [HttpPatch("{id}/increase-quantity")]
        public async Task<IActionResult> IncreaseQuantity(int id, [FromBody] IncreaseQuantityRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });

            if (request.Quantity <= 0)
                return BadRequest(new { message = "Số lượng phải lớn hơn 0" });

            product.Quantity += request.Quantity;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { 
                message = $"Đã tăng {request.Quantity} sản phẩm. Tồn kho hiện tại: {product.Quantity}",
                product 
            });
        }
    }

    public class ReduceQuantityRequest
    {
        public int Quantity { get; set; }
    }

    public class IncreaseQuantityRequest
    {
        public int Quantity { get; set; }
    }
}
