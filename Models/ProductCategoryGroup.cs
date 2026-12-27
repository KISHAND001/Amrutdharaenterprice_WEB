namespace Amrutdhara.API.Models;

public sealed record ProductCategoryGroup(
    string Category,
    IReadOnlyList<ProductSubCategoryGroup> SubCategories);

public sealed record ProductSubCategoryGroup(
    string SubCategory,
    IReadOnlyList<Product> Products);
