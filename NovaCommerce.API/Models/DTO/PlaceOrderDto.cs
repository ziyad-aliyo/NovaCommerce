using System.ComponentModel.DataAnnotations;

namespace NovaCommerce.API.Models.DTO
{
    public class PlaceOrderDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Shipping address is required")]
        [MaxLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string ShippingAddress { get; set; } = string.Empty;
    }
}
