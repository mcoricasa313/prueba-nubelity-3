using pruebatecnica.nubelity.Data;

namespace pruebatecnica.nubelity.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(
        ApplicationDbContext context,
        IAuthorRepository authors,
        IBookRepository books)
    {
        _context = context;
        Authors = authors;
        Books = books;
    }

    public IAuthorRepository Authors { get; }
    public IBookRepository Books { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
