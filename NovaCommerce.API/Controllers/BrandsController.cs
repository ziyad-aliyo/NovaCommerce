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
    public class BrandsController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public BrandsController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/brands
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _context.Brands.ToListAsync();

            var response = brands.Select(b => new BrandResponseDto
            {
                Id = b.Id,
                Name = b.Name,
                LogoUrl = b.LogoUrl
            }).ToList();

            return Ok(response);
        }

        // GET: api/brands/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var brand = await _context.Brands.FindAsync(id);

            if (brand == null)
            {
                return NotFound();
            }

            var response = new BrandResponseDto
            {
                Id = brand.Id,
                Name = brand.Name,
                LogoUrl = brand.LogoUrl
            };

            return Ok(response);
        }

        // POST: api/brands
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] CreateBrandDto dto)
        {
            var brandDomain = new Brand
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                LogoUrl = dto.LogoUrl
            };

            await _context.Brands.AddAsync(brandDomain);
            await _context.SaveChangesAsync();

            var response = new BrandResponseDto
            {
                Id = brandDomain.Id,
                Name = brandDomain.Name,
                LogoUrl = brandDomain.LogoUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        // PUT: api/brands/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] CreateBrandDto dto)
        {
            var brandDomain = await _context.Brands.FindAsync(id);

            if (brandDomain == null)
            {
                return NotFound();
            }

            brandDomain.Name = dto.Name;
            brandDomain.LogoUrl = dto.LogoUrl;

            await _context.SaveChangesAsync();

            var response = new BrandResponseDto
            {
                Id = brandDomain.Id,
                Name = brandDomain.Name,
                LogoUrl = brandDomain.LogoUrl
            };

            return Ok(response);
        }

        // DELETE: api/brands/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var brandDomain = await _context.Brands.FindAsync(id);

            if (brandDomain == null)
            {
                return NotFound();
            }

            _context.Brands.Remove(brandDomain);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
