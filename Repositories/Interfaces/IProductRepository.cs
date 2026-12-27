using Amrutdhara.API.Models;
namespace Amrutdhara.API.Repositories.Interfaces;
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
