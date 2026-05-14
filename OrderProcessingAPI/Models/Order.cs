namespace OrderProcessingAPI.Models
{
    public class Order
    {
        public Guid Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string? Result { get; set; }
    }
}
