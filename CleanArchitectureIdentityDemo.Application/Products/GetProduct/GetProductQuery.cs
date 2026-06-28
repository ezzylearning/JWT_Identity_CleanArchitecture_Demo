using LiteBus.Queries.Abstractions;

namespace CleanArchitectureIdentityDemo.Application.Products.GetProduct
{
    public record GetProductQuery(int ProductId) : IQuery<GetProductQueryDto>;
}
