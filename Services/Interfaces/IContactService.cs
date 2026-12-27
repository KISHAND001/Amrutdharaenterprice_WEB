using Amrutdhara.API.Models;
namespace Amrutdhara.API.Services.Interfaces;
public interface IContactService
{
    Task<bool> SubmitAsync(ContactRequest request, CancellationToken cancellationToken = default);
}
