using _5To8Migration.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace _5To8Migration.Repositories
{
    public interface IProduct
    {
        Task<List<Product>> GetAllProducts();
        Task<Product> GetProductById(long id);
        Task AddProduct(Product product);
        Task UpdateProduct(Product product);
        Task DeleteProduct(long id);
    }
}
