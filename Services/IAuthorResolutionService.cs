using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Services;

public interface IAuthorResolutionService
{
    /// <summary>Obtiene un autor por nombre ya normalizado en persistencia, o lo crea.</summary>
    Task<Author> GetOrCreateByNameAsync(string authorName, CancellationToken cancellationToken = default);
}
