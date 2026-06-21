namespace NovaCommerce.API.Models.Domain
{
    public class Review
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
    
}
