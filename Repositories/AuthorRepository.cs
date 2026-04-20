using Microsoft.EntityFrameworkCore;
using pruebatecnica.nubelity.Data;
using pruebatecnica.nubelity.Models;

namespace pruebatecnica.nubelity.Repositories;

public sealed class AuthorRepository : IAuthorRepository
{
    private readonly ApplicationDbContext _context;

    public AuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Authors.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<Author?> GetByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default) =>
        _context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Name == normalizedName, cancellationToken);

    public async Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Authors.AsNoTracking().OrderBy(a => a.Name).ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<Author> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Authors.AsNoTracking().OrderBy(a => a.Name);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task<IReadOnlyList<Author>> GetAllWithBooksAsync(CancellationToken cancellationToken = default) =>
        await _context.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);

    public void Add(Author author) => _context.Authors.Add(author);

    public void Update(Author author) => _context.Authors.Update(author);

    public void Remove(Author author) => _context.Authors.Remove(author);
}
