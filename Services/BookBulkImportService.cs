using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using pruebatecnica.nubelity.Exceptions;
using pruebatecnica.nubelity.Models.Dtos;

namespace pruebatecnica.nubelity.Services;

public sealed class BookBulkImportService : IBookBulkImportService
{
    private readonly IAuthorResolutionService _authorResolution;
    private readonly IBookCreationService _bookCreation;

    public BookBulkImportService(IAuthorResolutionService authorResolution, IBookCreationService bookCreation)
    {
        _authorResolution = authorResolution;
        _bookCreation = bookCreation;
    }

    public async Task<BulkBookImportResult> ImportFromCsvAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        var errors = new List<BulkBookImportRowError>();
        var created = 0;

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            PrepareHeaderForMatch = args => args.Header.Trim().ToLowerInvariant(),
            MissingFieldFound = null,
            HeaderValidated = null,
            BadDataFound = null
        };

        using var reader = new StreamReader(csvStream);
        using var csv = new CsvReader(reader, config);

        await csv.ReadAsync();
        csv.ReadHeader();
        if (csv.HeaderRecord is null)
            throw new BadRequestAppException("El CSV no contiene cabecera.");

        var rowNumber = 1;
        while (await csv.ReadAsync())
        {
            rowNumber++;
            cancellationToken.ThrowIfCancellationRequested();

            string? isbn = null;
            string? title = null;
            string? authorName = null;
            int publicationYear;

            try
            {
                isbn = csv.GetField<string>("isbn");
                title = csv.GetField<string>("title");
                authorName = csv.GetField<string>("authorname");
                var yearRaw = csv.GetField<string>("publicationyear");
                if (!int.TryParse(yearRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out publicationYear))
                {
                    errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = "publicationYear no es un entero válido." });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authorName))
                {
                    errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = "Campos isbn, title y authorName son obligatorios." });
                    continue;
                }

                if (isbn.Length is < 10 or > 32 || title.Length > 500 || authorName.Length > 200)
                {
                    errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = "Longitud de campo fuera del rango permitido." });
                    continue;
                }

                if (publicationYear is < 1000 or > 2100)
                {
                    errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = "publicationYear debe estar entre 1000 y 2100." });
                    continue;
                }

                var author = await _authorResolution.GetOrCreateByNameAsync(authorName, cancellationToken);
                await _bookCreation.CreateAsync(isbn, title, publicationYear, author.Id, cancellationToken);
                created++;
            }
            catch (BadRequestAppException ex)
            {
                errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = ex.Message });
            }
            catch (ServiceUnavailableAppException ex)
            {
                errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = ex.Message });
            }
            catch (CsvHelperException ex)
            {
                errors.Add(new BulkBookImportRowError { RowNumber = rowNumber, Message = $"Error CSV: {ex.Message}" });
            }
        }

        return new BulkBookImportResult
        {
            CreatedCount = created,
            ErrorCount = errors.Count,
            Errors = errors
        };
    }
}
