using System.ComponentModel.DataAnnotations;

namespace NovaCommerce.API.Models.DTO
{
    public class UpdateCartDto
    {
        [Required]
        [Range(0, 100, ErrorMessage = "Quantity must be between 0 and 100")]
        public int Quantity { get; set; }
    }
}
