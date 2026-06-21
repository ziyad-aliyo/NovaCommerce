namespace NovaCommerce.API.Models.Domain
{
    public class Order
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        // Foreign Keys
        public Guid UserId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public List<OrderItem> OrderItems { get; set; } = new();
    }
    
}
