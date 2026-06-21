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
    public class ProductsController : ControllerBase
    {
        private readonly NovaCommerceDbContext _context;

        public ProductsController(NovaCommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetAll(
                [FromQuery] string? filterOn, [FromQuery] string? filterQuery,
                [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
                [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var productsQuery = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsQueryable();

            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    productsQuery = productsQuery.Where(p => p.Name.Contains(filterQuery));
                }
                else if (filterOn.Equals("Description", StringComparison.OrdinalIgnoreCase))
                {
                    productsQuery = productsQuery.Where(p => p.Description.Contains(filterQuery));
                }
            }

            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    productsQuery = (isAscending ?? true) ? productsQuery.OrderBy(p => p.Name) : productsQuery.OrderByDescending(p => p.Name);
                }
                else if (sortBy.Equals("Price", StringComparison.OrdinalIgnoreCase))
                {
                    productsQuery = (isAscending ?? true) ? productsQuery.OrderBy(p => p.Price) : productsQuery.OrderByDescending(p => p.Price);
                }
            }

            var skipResults = (pageNumber - 1) * pageSize;
            productsQuery = productsQuery.Skip(skipResults).Take(pageSize);

            var products = await productsQuery.ToListAsync();

            var response = products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                BrandId = p.BrandId,
                BrandName = p.Brand.Name
            }).ToList();

            return Ok(response);
        }

        // GET: api/products/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                BrandId = product.BrandId,
                BrandName = product.Brand.Name
            };

            return Ok(response);
        }

        // POST: api/products
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var productDomain = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId
            };

            await _context.Products.AddAsync(productDomain);
            await _context.SaveChangesAsync();

            var createdProduct = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstAsync(p => p.Id == productDomain.Id);

            var response = new ProductResponseDto
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name,
                Description = createdProduct.Description,
                Price = createdProduct.Price,
                StockQuantity = createdProduct.StockQuantity,
                ImageUrl = createdProduct.ImageUrl,
                CategoryId = createdProduct.CategoryId,
                CategoryName = createdProduct.Category.Name,
                BrandId = createdProduct.BrandId,
                BrandName = createdProduct.Brand.Name
            };

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        // PUT: api/products/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] CreateProductDto dto)
        {
            var productDomain = await _context.Products.FindAsync(id);

            if (productDomain == null)
            {
                return NotFound();
            }

            productDomain.Name = dto.Name;
            productDomain.Description = dto.Description;
            productDomain.Price = dto.Price;
            productDomain.StockQuantity = dto.StockQuantity;
            productDomain.ImageUrl = dto.ImageUrl;
            productDomain.CategoryId = dto.CategoryId;
            productDomain.BrandId = dto.BrandId;

            await _context.SaveChangesAsync();

            var updatedProduct = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstAsync(p => p.Id == productDomain.Id);

            var response = new ProductResponseDto
            {
                Id = updatedProduct.Id,
                Name = updatedProduct.Name,
                Description = updatedProduct.Description,
                Price = updatedProduct.Price,
                StockQuantity = updatedProduct.StockQuantity,
                ImageUrl = updatedProduct.ImageUrl,
                CategoryId = updatedProduct.CategoryId,
                CategoryName = updatedProduct.Category.Name,
                BrandId = updatedProduct.BrandId,
                BrandName = updatedProduct.Brand.Name
            };

            return Ok(response);
        }

        // DELETE: api/products/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var productDomain = await _context.Products.FindAsync(id);

            if (productDomain == null)
            {
                return NotFound();
            }

            _context.Products.Remove(productDomain);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
