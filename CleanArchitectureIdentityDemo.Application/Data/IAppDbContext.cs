using CleanArchitectureIdentityDemo.Domain.Products;

using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureIdentityDemo.Application.Data
{
    public interface IAppDbContext
    {
        DbSet<Product> Products { get;}

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
