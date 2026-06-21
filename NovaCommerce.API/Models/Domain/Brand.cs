namespace NovaCommerce.API.Models.Domain
{
    public class Brand
    {
        // Scalar Properties
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;

        // Navigation Properties
        public List<Product> Products { get; set; } = new();
    }
    
}
