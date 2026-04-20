using pruebatecnica.nubelity.Models.Dtos;

namespace pruebatecnica.nubelity.Services;

public interface IBookBulkImportService
{
    Task<BulkBookImportResult> ImportFromCsvAsync(Stream csvStream, CancellationToken cancellationToken = default);
}
