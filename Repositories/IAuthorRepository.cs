using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public interface IAuthorRepository
{
    Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Author?> GetByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Author> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Author>> GetAllWithBooksAsync(CancellationToken cancellationToken = default);
    void Add(Author author);
    void Update(Author author);
    void Remove(Author author);
}
