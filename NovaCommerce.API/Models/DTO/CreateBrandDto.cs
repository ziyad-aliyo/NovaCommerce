using System.ComponentModel.DataAnnotations;

namespace NovaCommerce.API.Models.DTO
{
    public class CreateBrandDto
    {
        [Required(ErrorMessage = "Brand name is required")]
        [MaxLength(100, ErrorMessage = "Brand name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Logo URL is required")]
        public string LogoUrl { get; set; } = string.Empty;
    }
}
