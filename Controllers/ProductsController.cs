using Amrutdhara.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace Amrutdhara.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? category,
        [FromQuery] string? subCategory,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
        => Ok(await productService.GetProductsAsync(category, subCategory, search, cancellationToken));

    [HttpGet("grouped")]
    public async Task<IActionResult> GetGrouped(CancellationToken cancellationToken)
        => Ok(await productService.GetGroupedProductsAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await productService.GetProductByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }
    [HttpGet("categories")]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
        => Ok(await productService.GetCategoriesAsync(cancellationToken));
}
