using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovaCommerce.API.CustomActionFilters;
using NovaCommerce.API.Data;
using NovaCommerce.API.Models.Domain;
using NovaCommerce.API.Models.DTO;

namespace NovaCommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public CartController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/cart/{userId}
        [HttpGet]
        [Route("{userId:guid}")]
        public async Task<IActionResult> GetCart([FromRoute] Guid userId)
        {
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            var response = cartItems.Select(c => new CartItemResponseDto
            {
                Id = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                ProductPrice = c.Product.Price,
                ProductImageUrl = c.Product.ImageUrl,
                Quantity = c.Quantity,
                TotalPrice = c.Quantity * c.Product.Price
            }).ToList();

            return Ok(response);
        }

        // POST: api/cart
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            // Check if product exists
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.ProductId == dto.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += dto.Quantity;
            }
            else
            {
                // Create new cart item
                var newCartItem = new CartItem
                {
                    Id = Guid.NewGuid(),
                    UserId = dto.UserId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                await _context.CartItems.AddAsync(newCartItem);
            }

            await _context.SaveChangesAsync();
            return Ok("Product added/updated in cart successfully.");
        }

        // PUT: api/cart/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        public async Task<IActionResult> UpdateQuantity([FromRoute] Guid id, [FromBody] UpdateCartDto dto)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            if (dto.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = dto.Quantity;
            }

            await _context.SaveChangesAsync();
            return Ok("Cart updated successfully.");
        }

        // DELETE: api/cart/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> RemoveFromCart([FromRoute] Guid id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
