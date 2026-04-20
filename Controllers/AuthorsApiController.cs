using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pruebatecnica.nubelity.Exceptions;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;
using pruebatecnica.nubelity.Repositories;

namespace pruebatecnica.nubelity.Controllers;

[Authorize]
[ApiController]
[Route("authors")]
public sealed class AuthorsApiController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorsApiController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Author>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryValidatePaging(page, pageSize, out var error))
            throw new BadRequestAppException(error!);

        var (items, total) = await _unitOfWork.Authors.GetPagedAsync(page, pageSize, cancellationToken);
        return Ok(new PagedResult<Author>(items, total, page, pageSize));
    }

    //[HttpGet("{id:guid}")]
    private async Task<ActionResult<Author>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);
        return author is null ? NotFound() : Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<Author>> Create([FromBody] AuthorCreateDto dto, CancellationToken cancellationToken)
    {
        var author = new Author { Name = dto.Name.Trim() };
        _unitOfWork.Authors.Add(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] AuthorPatchDto dto, CancellationToken cancellationToken)
    {
        if (dto.Name is null)
            throw new BadRequestAppException("Debe enviar el campo name para actualizar.");
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BadRequestAppException("El nombre no puede estar vacío.");

        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);
        if (author is null)
            return NotFound();

        author.Name = dto.Name.Trim();
        _unitOfWork.Authors.Update(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);
        if (author is null)
            return NotFound();

        _unitOfWork.Authors.Remove(author);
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
