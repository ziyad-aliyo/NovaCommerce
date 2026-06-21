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
    public class OrdersController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public OrdersController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // POST: api/orders/place
        [HttpPost]
        [Route("place")]
        [ValidateModel]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == dto.UserId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                return BadRequest("Cannot place order. Your cart is empty.");
            }

            decimal totalAmount = cartItems.Sum(item => item.Quantity * item.Product.Price);

            var orderId = Guid.NewGuid();
            var orderDomain = new Order
            {
                Id = orderId,
                UserId = dto.UserId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                ShippingAddress = dto.ShippingAddress,
                Status = "Pending" 
            };

            await _context.Orders.AddAsync(orderDomain);

            var orderItemsList = new List<OrderItem>();
            foreach (var cartItem in cartItems)
            {
                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                {
                    return BadRequest($"Not enough stock for product: {cartItem.Product.Name}");
                }

                // Deduct stock from warehouse
                cartItem.Product.StockQuantity -= cartItem.Quantity;

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    PriceAtPurchase = cartItem.Product.Price
                };
                orderItemsList.Add(orderItem);
            }

            await _context.OrderItems.AddRangeAsync(orderItemsList);

            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            var response = new OrderResponseDto
            {
                Id = orderDomain.Id,
                UserId = orderDomain.UserId,
                OrderDate = orderDomain.OrderDate,
                TotalAmount = orderDomain.TotalAmount,
                ShippingAddress = orderDomain.ShippingAddress,
                Status = orderDomain.Status,
                Items = orderItemsList.Select(oi => new OrderItemResponseDto
                {
                    ProductId = oi.ProductId,
                    ProductName = cartItems.First(c => c.ProductId == oi.ProductId).Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.PriceAtPurchase
                }).ToList()
            };

            return Ok(response);
        }

        // GET: api/orders/user/{userId}
        [HttpGet]
        [Route("user/{userId:guid}")]
        public async Task<IActionResult> GetUserOrders([FromRoute] Guid userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var response = orders.Select(o => new OrderResponseDto
            {
                Id = o.Id,
                UserId = o.UserId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                ShippingAddress = o.ShippingAddress,
                Status = o.Status,
                Items = o.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.PriceAtPurchase
                }).ToList()
            }).ToList();

            return Ok(response);
        }
    }
}
