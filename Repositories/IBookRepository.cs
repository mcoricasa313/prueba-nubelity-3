using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Book> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? title,
        string? authorName,
        CancellationToken cancellationToken = default);
    void Add(Book book);
    void Update(Book book);
    void Remove(Book book);
}
