using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pruebatecnica.nubelity.Models;
using pruebatecnica.nubelity.Models.Dtos;
using pruebatecnica.nubelity.Repositories;

namespace pruebatecnica.nubelity.Controllers;

[Authorize]
public class AuthorsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var authors = await _unitOfWork.Authors.GetAllWithBooksAsync(cancellationToken);
        return View(authors);
    }

    [HttpGet]
    public IActionResult Create() => View(new AuthorCreateDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuthorCreateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var author = new Author { Name = dto.Name.Trim() };
        _unitOfWork.Authors.Add(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);
        if (author is not null)
        {
            _unitOfWork.Authors.Remove(author);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return RedirectToAction(nameof(Index));
    }
}
