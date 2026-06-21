namespace NovaCommerce.API.Models.Domain
{
    public class CartItem
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public int Quantity { get; set; }

        // Foreign Keys
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
    
}
