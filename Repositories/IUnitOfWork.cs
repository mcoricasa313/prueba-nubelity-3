namespace pruebatecnica.nubelity.Repositories;

public interface IUnitOfWork
{
    IAuthorRepository Authors { get; }
    IBookRepository Books { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
