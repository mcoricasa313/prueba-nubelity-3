using Microsoft.EntityFrameworkCore;
using pruebatecnica.nubelity.Data;
using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public sealed class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Books.AsNoTracking().OrderBy(b => b.Title).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<Book> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? title,
        string? authorName,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Books.AsNoTracking().Include(b => b.Author).AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            var t = title.Trim();
            query = query.Where(b => b.Title.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(authorName))
        {
            var a = authorName.Trim();
            query = query.Where(b => b.Author.Name.Contains(a));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public void Add(Book book) => _context.Books.Add(book);

    public void Update(Book book) => _context.Books.Update(book);

    public void Remove(Book book) => _context.Books.Remove(book);
}
