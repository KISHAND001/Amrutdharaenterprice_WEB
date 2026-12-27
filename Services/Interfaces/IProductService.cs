using Amrutdhara.API.Models;
namespace Amrutdhara.API.Services.Interfaces;
public interface IProductService
{
    Task<IReadOnlyList<Product>> GetProductsAsync(string? category, string? subCategory, string? search, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductCategoryGroup>> GetGroupedProductsAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}
