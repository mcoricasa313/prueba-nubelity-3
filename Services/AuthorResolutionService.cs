using pruebatecnica.nubelity.Exceptions;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Repositories;

namespace pruebatecnica.nubelity.Services;

public sealed class AuthorResolutionService : IAuthorResolutionService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorResolutionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Author> GetOrCreateByNameAsync(string authorName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(authorName))
            throw new BadRequestAppException("El nombre del autor es obligatorio.");

        var key = CatalogFieldNormalizer.Normalize(authorName);
        if (string.IsNullOrEmpty(key))
            throw new BadRequestAppException("El nombre del autor no es válido tras normalizar.");

        var existing = await _unitOfWork.Authors.GetByNormalizedNameAsync(key, cancellationToken);
        if (existing is not null)
            return existing;

        var author = new Author { Name = authorName.Trim() };
        _unitOfWork.Authors.Add(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Authors.GetByIdAsync(author.Id, cancellationToken)
            ?? throw new InvalidOperationException("No se pudo recargar el autor creado.");
        return created;
    }
}
