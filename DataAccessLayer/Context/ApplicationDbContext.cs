using eCommerce.ProductService.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.ProductService.DataAccessLayer.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }   

        public DbSet<Product> Products { get; set; }   

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasKey(p => p.ProductID);
        }
    }
}
