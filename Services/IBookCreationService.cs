using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;

namespace pruebatecnica.nubelity.Services;

public interface IBookCreationService
{
    Task<Book> CreateAsync(BookCreateDto dto, CancellationToken cancellationToken = default);

    Task<Book> CreateAsync(string isbn, string title, int publicationYear, Guid authorId, CancellationToken cancellationToken = default);
}
