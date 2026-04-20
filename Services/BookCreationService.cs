using System.ServiceModel;
using pruebatecnica.nubelity.Exceptions;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;
using pruebatecnica.nubelity.Repositories;

namespace pruebatecnica.nubelity.Services;

public sealed class BookCreationService : IBookCreationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIsbnValidationService _isbnValidation;
    private readonly IOpenLibraryCoverService _openLibraryCover;

    public BookCreationService(
        IUnitOfWork unitOfWork,
        IIsbnValidationService isbnValidation,
        IOpenLibraryCoverService openLibraryCover)
    {
        _unitOfWork = unitOfWork;
        _isbnValidation = isbnValidation;
        _openLibraryCover = openLibraryCover;
    }

    public Task<Book> CreateAsync(BookCreateDto dto, CancellationToken cancellationToken = default) =>
        CreateAsync(dto.Isbn, dto.Title, dto.PublicationYear, dto.AuthorId, cancellationToken);

    public async Task<Book> CreateAsync(
        string isbn,
        string title,
        int publicationYear,
        Guid authorId,
        CancellationToken cancellationToken = default)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(authorId, cancellationToken);
        if (author is null)
            throw new BadRequestAppException("El autor indicado no existe.");

        if (!IsbnNormalizer.TryNormalize(isbn, out var normalizedIsbn, out var isbnError))
            throw new BadRequestAppException(isbnError ?? "ISBN no válido.");

        bool isbnValid;
        try
        {
            isbnValid = await _isbnValidation.IsValidAsync(normalizedIsbn, cancellationToken);
        }
        catch (CommunicationException ex)
        {
            throw new ServiceUnavailableAppException("No se pudo contactar al servicio SOAP de validación de ISBN.", ex);
        }
        catch (TimeoutException ex)
        {
            throw new ServiceUnavailableAppException("Tiempo de espera al validar el ISBN por SOAP.", ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new ServiceUnavailableAppException("La respuesta del servicio SOAP de ISBN no es válida.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ServiceUnavailableAppException("Tiempo de espera agotado al validar el ISBN por SOAP.", ex);
        }

        if (!isbnValid)
            throw new BadRequestAppException("El ISBN no es válido según el servicio SOAP.");

        string coverUrl;
        try
        {
            coverUrl = await _openLibraryCover.GetCoverUrlAsync(normalizedIsbn, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new ServiceUnavailableAppException("No se pudo obtener la portada desde Open Library (REST).", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new ServiceUnavailableAppException("Tiempo de espera agotado al consultar Open Library.", ex);
        }

        var book = new Book
        {
            Isbn = normalizedIsbn,
            Title = title.Trim(),
            CoverUrl = coverUrl,
            PublicationYear = publicationYear,
            AuthorId = authorId
        };

        _unitOfWork.Books.Add(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return book;
    }
}
