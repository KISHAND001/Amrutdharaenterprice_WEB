using Amrutdhara.API.Models;
using Amrutdhara.API.Repositories.Interfaces;
using Amrutdhara.API.Services.Interfaces;
namespace Amrutdhara.API.Services.Implementations;
public sealed class ProductService(IProductRepository repository) : IProductService
{
    public async Task<IReadOnlyList<Product>> GetProductsAsync(string? category, string? subCategory, string? search, CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        IEnumerable<Product> query = products;
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(subCategory))
            query = query.Where(p => p.SubCategory.Equals(subCategory, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => (p.Name + " " + p.Description + " " + p.SubCategory + " " + p.Capacity)
                .Contains(search, StringComparison.OrdinalIgnoreCase));
        return query.OrderBy(p => p.Category).ThenBy(p => p.Name).ToList();
    }

    public async Task<IReadOnlyList<ProductCategoryGroup>> GetGroupedProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return products
                .GroupBy(product => product.Category, StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                .Select(categoryGroup => new ProductCategoryGroup(
                    categoryGroup.Key,
                    categoryGroup
                        .GroupBy(product => product.SubCategory, StringComparer.OrdinalIgnoreCase)
                        .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                        .Select(subCategoryGroup => new ProductSubCategoryGroup(
                            subCategoryGroup.Key,
                            subCategoryGroup.OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase).ToList()))
                        .ToList()))
                .ToList();
    }

    public Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(id, cancellationToken);
    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return products.Select(p => p.Category).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
    }
}
