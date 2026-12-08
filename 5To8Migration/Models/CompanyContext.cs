using Microsoft.EntityFrameworkCore;

namespace _5To8Migration.Models
{
    public class CompanyContext:DbContext
    {

        public CompanyContext(DbContextOptions<CompanyContext> opt) : base(opt)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                 new Product() { ProductID = 1, ProductName = "Laptop", MfgName = "Dell", Price = "$1000" },
                    new Product() { ProductID = 2, ProductName = "Mobile", MfgName = "Samsung", Price = "$500" },
                    new Product() { ProductID = 3, ProductName = "Tablet", MfgName = "Apple", Price = "$800" },
                    new Product() { ProductID = 4, ProductName = "Monitor", MfgName = "LG", Price = "$300" }
                );
        }
        public DbSet<Product> Products { get; set; }
    }
}
