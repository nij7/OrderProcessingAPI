using OrderProcessingAPI.Models;
using System.Collections.Concurrent;

namespace OrderProcessingAPI.Repositories
{
    public class OrderRepository
    {
        private readonly ConcurrentDictionary<Guid, Order> _orders = new();

        public void Add(Order order)
        {
            _orders[order.Id] = order;
        }

        public Order? Get(Guid id)
        {
            _orders.TryGetValue(id, out var order);
            return order;
        }

        public void Update(Order order)
        {
            _orders[order.Id] = order;
        }
        public IEnumerable<Order> GetAll()
        {
            return _orders.Values;
        }
        public Order? Delete(Guid id)
        {
            if (_orders.TryGetValue(id, out var order))
            {
                order.Status = OrderStatus.Cancelled;

                _orders[id] = order;

                return order;
            }

            return null;
        }
    }
}
