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
    public class CategoriesController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public CategoriesController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories.ToListAsync();

            var response = categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();

            return Ok(response);
        }

        // GET: api/categories/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var response = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return Ok(response);
        }

        // POST: api/categories
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            var categoryDomain = new Category
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description
            };

            await _context.Categories.AddAsync(categoryDomain);
            await _context.SaveChangesAsync();

            var response = new CategoryResponseDto
            {
                Id = categoryDomain.Id,
                Name = categoryDomain.Name,
                Description = categoryDomain.Description
            };

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        // PUT: api/categories/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] CreateCategoryDto dto)
        {
            var categoryDomain = await _context.Categories.FindAsync(id);

            if (categoryDomain == null)
            {
                return NotFound();
            }

            categoryDomain.Name = dto.Name;
            categoryDomain.Description = dto.Description;

            await _context.SaveChangesAsync();

            var response = new CategoryResponseDto
            {
                Id = categoryDomain.Id,
                Name = categoryDomain.Name,
                Description = categoryDomain.Description
            };

            return Ok(response);
        }

        // DELETE: api/categories/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var categoryDomain = await _context.Categories.FindAsync(id);

            if (categoryDomain == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(categoryDomain);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
