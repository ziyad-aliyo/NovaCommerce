using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace NovaCommerce.API.Models.Domain
{
    public class Product
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        // Foreign Keys
        public Guid CategoryId { get; set; }
        public Guid BrandId { get; set; }

        // Navigation Properties
        public Category Category { get; set; } = null!;
        public Brand Brand { get; set; } = null!;
        public List<Review> Reviews { get; set; } = new();
        public List<OrderItem> OrderItems { get; set; } = new();
    }
    
}
