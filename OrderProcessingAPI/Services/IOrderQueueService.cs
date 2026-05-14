using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Services
{
    public interface IOrderQueueService
    {
        Task AddOrder(Order order);

        Task<Order?> GetOrder(Guid id);

        Task<List<Order>> GetAllOrders();
        Task<Order?> DeleteOrder(Guid id);
    }
}
