using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PagePal.Data.Constants;
using PagePal.Services.Books;
using PagePal.Web.ViewModels.BookCopies;

namespace PagePal.Web.Controllers;

/// <summary>
/// Management of physical copies (inventory numbers) for librarians and administrators.
/// </summary>
[Authorize(Roles = $"{AppRoles.Librarian},{AppRoles.Admin}")]
public class BookCopiesController : Controller
{
    private readonly IBookService _bookService;

    public BookCopiesController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int titleId, CancellationToken cancellationToken = default)
    {
        var title = await _bookService.GetTitleAsync(titleId, cancellationToken);

        if (title is null)
        {
            return NotFound();
        }

        return View(new BookCopyFormViewModel
        {
            BookTitleId = title.Id,
            BookTitleName = title.Title
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookCopyFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _bookService.AddCopyAsync(model.BookTitleId, model.ToInput(), cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["StatusMessage"] = $"Екземплярът с инвентарен номер {model.InventoryNumber.Trim()} е добавен.";

        return RedirectToAction("Details", "BookTitles", new { id = model.BookTitleId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var copy = await _bookService.GetCopyAsync(id, cancellationToken);

        if (copy is null)
        {
            return NotFound();
        }

        return View(BookCopyFormViewModel.FromDetails(copy));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookCopyFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id is null)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _bookService.UpdateCopyAsync(model.Id.Value, model.ToInput(), cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["StatusMessage"] = "Данните за екземпляра са запазени.";

        return RedirectToAction("Details", "BookTitles", new { id = model.BookTitleId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int titleId, CancellationToken cancellationToken = default)
    {
        var result = await _bookService.RemoveCopyAsync(id, cancellationToken);

        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "Екземплярът е изтрит." : result.Error;

        return RedirectToAction("Details", "BookTitles", new { id = titleId });
    }
}
