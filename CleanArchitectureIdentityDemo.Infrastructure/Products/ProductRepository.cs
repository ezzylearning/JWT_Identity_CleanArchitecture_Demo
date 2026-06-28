using CleanArchitectureIdentityDemo.Domain.Products;
using CleanArchitectureIdentityDemo.Infrastructure.Data;

namespace CleanArchitectureIdentityDemo.Infrastructure.Products
{
    public class ProductRepository(
        AppDbContext dbContext) : IProductRepository
    {
        public async Task AddAsync(Product product)
        {
            await dbContext.AddAsync(product);
        }

        public async Task<Product> GetByIdAsync(int productId)
        {
            return await dbContext.Products.FindAsync(productId);
        }
    }
}
