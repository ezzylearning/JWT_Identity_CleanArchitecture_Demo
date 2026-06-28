namespace CleanArchitectureIdentityDemo.Application.Products.GetProduct
{
    public record GetProductQueryDto(
        int ProductId,
        string ProductName,
        decimal UnitPrice,
        short UnitsInStock);
}
