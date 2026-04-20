using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pruebatecnica.nubelity.Exceptions;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;
using pruebatecnica.nubelity.Repositories;
using pruebatecnica.nubelity.Services;

namespace pruebatecnica.nubelity.Controllers;

[Authorize]
[ApiController]
[Route("books")]
public sealed class BooksApiController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookCreationService _bookCreation;
    private readonly IBookBulkImportService _bulkImport;
    private readonly IIsbnValidationService _isbnValidation;

    public BooksApiController(
        IUnitOfWork unitOfWork,
        IBookCreationService bookCreation,
        IBookBulkImportService bulkImport,
        IIsbnValidationService isbnValidation)
    {
        _unitOfWork = unitOfWork;
        _bookCreation = bookCreation;
        _bulkImport = bulkImport;
        _isbnValidation = isbnValidation;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Book>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? title = null,
        [FromQuery] string? authorName = null,
        CancellationToken cancellationToken = default)
    {
        if (!TryValidatePaging(page, pageSize, out var error))
            throw new BadRequestAppException(error!);

        var (items, total) = await _unitOfWork.Books.GetPagedAsync(page, pageSize, title, authorName, cancellationToken);
        return Ok(new PagedResult<Book>(items, total, page, pageSize));
    }

    [HttpGet("validation/{isbn}")]
    [ProducesResponseType(typeof(IsbnValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IsbnValidationResponse>> ValidateIsbn(string isbn, CancellationToken cancellationToken)
    {
        if (!IsbnNormalizer.TryNormalize(isbn, out var normalized, out var error))
            throw new BadRequestAppException(error!);

        var valid = await _isbnValidation.IsValidAsync(normalized, cancellationToken);
        return Ok(new IsbnValidationResponse(normalized, valid));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Book>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Book), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<Book>> Create([FromBody] BookCreateDto dto, CancellationToken cancellationToken)
    {
        var book = await _bookCreation.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPost("masive")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(BulkBookImportResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BulkBookImportResult>> MasiveImport(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            throw new BadRequestAppException("Debe adjuntar un archivo CSV.");

        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            throw new BadRequestAppException("El archivo debe tener extensión .csv.");

        await using var stream = file.OpenReadStream();
        var result = await _bulkImport.ImportFromCsvAsync(stream, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Patch(Guid id, [FromBody] BookPatchDto dto, CancellationToken cancellationToken)
    {
        if (dto is null
            || (dto.Isbn is null && dto.Title is null && dto.CoverUrl is null && !dto.PublicationYear.HasValue && !dto.AuthorId.HasValue))
            throw new BadRequestAppException("Debe enviar al menos un campo a actualizar.");

        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return NotFound();

        if (dto.AuthorId.HasValue)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(dto.AuthorId.Value, cancellationToken);
            if (author is null)
                throw new BadRequestAppException("El autor indicado no existe.");
            book.AuthorId = dto.AuthorId.Value;
        }

        if (dto.Isbn is not null)
            book.Isbn = dto.Isbn.Trim();
        if (dto.Title is not null)
            book.Title = dto.Title.Trim();
        if (dto.CoverUrl is not null)
            book.CoverUrl = string.IsNullOrWhiteSpace(dto.CoverUrl) ? string.Empty : dto.CoverUrl.Trim();
        if (dto.PublicationYear.HasValue)
            book.PublicationYear = dto.PublicationYear.Value;

        _unitOfWork.Books.Update(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return NotFound();

        _unitOfWork.Books.Remove(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static bool TryValidatePaging(int page, int pageSize, out string? error)
    {
        error = null;
        if (page < 1)
        {
            error = "page debe ser mayor o igual a 1.";
            return false;
        }

        if (pageSize is < 1 or > 100)
        {
            error = "pageSize debe estar entre 1 y 100.";
            return false;
        }

        return true;
    }
}
