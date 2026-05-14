using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Repositories;
using OrderProcessingAPI.Services;

namespace OrderProcessingAPI.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderQueueService _service;

        public OrdersController(IOrderQueueService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            CreateOrderRequest request)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                ProductName = request.ProductName,
                Quantity = request.Quantity,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _service.AddOrder(order);

            return Accepted(new
            {
                OrderId = order.Id,
                Status = order.Status
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var order = await _service.GetOrder(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            return Ok(await _service.GetAllOrders());
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var order = await _service.DeleteOrder(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                OrderId = order.Id,
                Status = order.Status,
                Message = "Order cancelled successfully."
            });

        }
    }
}
