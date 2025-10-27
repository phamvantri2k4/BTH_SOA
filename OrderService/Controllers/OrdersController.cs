using Microsoft.AspNetCore.Mvc;
using OrderService.Models;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        static List<Order> orders = new()
        {
            new Order { Id = 1, CustomerName = "An", CustomerEmail = "an@gmail.com", Amount = 120000, Status = "Completed" },
            new Order { Id = 2, CustomerName = "Bình", CustomerEmail = "binh@gmail.com", Amount = 230000, Status = "Pending" }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(orders);

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var order = orders.FirstOrDefault(o => o.Id == id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            order.Id = orders.Count == 0 ? 1 : orders.Max(o => o.Id) + 1;
            order.CreatedAt = DateTime.Now;
            order.UpdatedAt = DateTime.Now;
            orders.Add(order);
            return Ok(order);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Order order)
        {
            var old = orders.FirstOrDefault(o => o.Id == id);
            if (old == null) return NotFound();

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
    }
}
