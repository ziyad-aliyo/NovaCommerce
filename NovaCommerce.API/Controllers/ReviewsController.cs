using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class ReviewsController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public ReviewsController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/reviews/product/{productId}
        [HttpGet]
        [Route("product/{productId:guid}")]
        public async Task<IActionResult> GetProductReviews([FromRoute] Guid productId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            var response = reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                UserId = r.UserId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            return Ok(response);
        }

        // POST: api/reviews
        [HttpPost]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
        {
            var productExists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
            if (!productExists)
            {
                return NotFound("Product not found.");
            }

            var reviewDomain = new Review
            {
                Id = Guid.NewGuid(),
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            await _context.Reviews.AddAsync(reviewDomain);
            await _context.SaveChangesAsync();

            var response = new ReviewResponseDto
            {
                Id = reviewDomain.Id,
                ProductId = reviewDomain.ProductId,
                UserId = reviewDomain.UserId,
                Rating = reviewDomain.Rating,
                Comment = reviewDomain.Comment,
                CreatedAt = DateTime.UtcNow
            };

            return Ok(response);
        }

        // DELETE: api/reviews/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteReview([FromRoute] Guid id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound("Review not found.");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
