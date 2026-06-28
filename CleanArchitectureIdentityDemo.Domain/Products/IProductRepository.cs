namespace CleanArchitectureIdentityDemo.Domain.Products
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);

        Task<Product> GetByIdAsync(int productId);
    }
}
