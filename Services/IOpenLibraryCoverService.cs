namespace pruebatecnica.nubelity.Services;

public interface IOpenLibraryCoverService
{
    /// <summary>Obtiene la URL de portada (REST Open Library) para el ISBN normalizado.</summary>
    Task<string> GetCoverUrlAsync(string normalizedIsbn, CancellationToken cancellationToken = default);
}
