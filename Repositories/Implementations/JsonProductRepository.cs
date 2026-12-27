using System.Text.Json;
using Amrutdhara.API.Models;
using Amrutdhara.API.Repositories.Interfaces;
namespace Amrutdhara.API.Repositories.Implementations;

// JSON-backed repository for the starter catalogue.
// Replace this implementation with EF Core + SQL Server without changing the service/controller.
public sealed class JsonProductRepository : IProductRepository
{
    private readonly IReadOnlyList<Product> _products;

    public JsonProductRepository(IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.ContentRootPath, "Data", "products.json");
        if (!File.Exists(path)) throw new FileNotFoundException("Product catalogue file was not found.", path);

        var json = File.ReadAllText(path);
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Product catalogue JSON must be an array.");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        _products = HasCategoryGroups(document.RootElement)
            ? ReadGroupedProducts(json, options)
            : JsonSerializer.Deserialize<List<Product>>(json, options)
                ?? throw new InvalidDataException("Product catalogue JSON must not be null.");
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_products);

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    private static bool HasCategoryGroups(JsonElement root)
    {
        if (root.GetArrayLength() == 0 || root[0].ValueKind != JsonValueKind.Object)
            return false;

        return root[0].EnumerateObject()
            .Any(property => property.Name.Equals("products", StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyList<Product> ReadGroupedProducts(string json, JsonSerializerOptions options)
    {
        var groups = JsonSerializer.Deserialize<List<CategoryProductGroup>>(json, options)
            ?? throw new InvalidDataException("Grouped product catalogue JSON must not be null.");
        var products = new List<Product>();

        foreach (var group in groups)
        {
            if (string.IsNullOrWhiteSpace(group.Category))
                throw new InvalidDataException("Each product group must have a category.");
            if (group.Products is null)
                throw new InvalidDataException($"The products list is missing for category '{group.Category}'.");

            foreach (var product in group.Products)
            {
                if (product is null)
                    throw new InvalidDataException($"Category '{group.Category}' contains a null product.");
                if (!string.IsNullOrWhiteSpace(product.Category)
                    && !product.Category.Equals(group.Category, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException(
                        $"Product '{product.Name}' has category '{product.Category}' but is grouped under '{group.Category}'.");
                }

                product.Category = group.Category;
                products.Add(product);
            }
        }

        return products;
    }

    private sealed class CategoryProductGroup
    {
        public string Category { get; set; } = "";
        public List<Product?>? Products { get; set; }
    }
}
