using CleanArchitectureIdentityDemo.Application.Products.GetProduct;

using LiteBus.Queries.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureIdentityDemo.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/products")]
    public class ProductsController(
        IQueryMediator queryMediator) : ControllerBase
    {
        //---------------------------------------
        // Get Product by Id (Protected Endpoint)
        //---------------------------------------


        [HttpGet("{productId}")]
        public async Task<IActionResult> GetById([FromRoute] int productId)
        {
            var product = await queryMediator.QueryAsync(new GetProductQuery(productId));

            return Ok(product);
        }
    }
}
