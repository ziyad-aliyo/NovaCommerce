using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace NovaCommerce.API.Models.Domain
{
    public class User
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public List<Order> Orders { get; set; } = new();
        public List<CartItem> CartItems { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
    
}
