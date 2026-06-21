
using Microsoft.EntityFrameworkCore;
using NovaCommerce.API.Models.Domain;
using System.Collections.Generic;

namespace NovaCommerce.API.Data
{
    public class NovaCommerceDbContext : DbContext
    {
        public NovaCommerceDbContext(DbContextOptions<NovaCommerceDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
    }
}
