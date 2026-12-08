using _5To8Migration.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace _5To8Migration.Repositories
{
    public class ProductRepo : IProduct
    {
        CompanyContext cntx;
        public ProductRepo(CompanyContext _cntx)
        {
            this.cntx = _cntx;
        }
        public async Task AddProduct(Product product)
        {
            await this.cntx.AddAsync(product);
            await this.cntx.SaveChangesAsync();
        }

        public async Task DeleteProduct(long id)
        {
            var rec = await this.cntx.Products.FindAsync(id);
            this.cntx.Products.Remove(rec);
            await this.cntx.SaveChangesAsync();
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await this.cntx.Products.ToListAsync();
        }

        public async Task<Product> GetProductById(long id)
        {
           return await this.cntx.Products.FindAsync(id);
        }

        public async Task UpdateProduct(Product product)
        {
            this.cntx.Products.Update(product);
            await this.cntx.SaveChangesAsync();
        }
    }
}
