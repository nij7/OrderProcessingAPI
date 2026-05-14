using OrderProcessingAPI.Data;
using OrderProcessingAPI.Models;
using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;

namespace OrderProcessingAPI.Services
{
    public class OrderQueueService : IOrderQueueService
    {
        private readonly ApplicationDbContext _context;

        public OrderQueueService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddOrder(Order order)
        {
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
        }

        public async Task<Order?> GetOrder(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<Order?> DeleteOrder(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return null;
            }

            order.Status = OrderStatus.Cancelled;
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return order;
        }
    }
}
