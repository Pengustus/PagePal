using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PagePal.Data.Constants;
using PagePal.Services.Books;
using PagePal.Web.ViewModels.BookTitles;

namespace PagePal.Web.Controllers;

/// <summary>
/// Inventory management for librarians and administrators.
/// </summary>
[Authorize(Roles = $"{AppRoles.Librarian},{AppRoles.Admin}")]
public class BookTitlesController : Controller
{
    private const int PageSize = 20;

    private readonly IBookService _bookService;

    public BookTitlesController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        bool includeArchived = true,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _bookService.SearchAsync(
            new CatalogQuery
            {
                Search = search,
                IncludeArchived = includeArchived,
                Page = page,
                PageSize = PageSize
            },
            cancellationToken);

        return View(new BookTitleListViewModel
        {
            Search = search,
            IncludeArchived = includeArchived,
            Result = result
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var title = await _bookService.GetTitleAsync(id, cancellationToken);

        if (title is null)
        {
            return NotFound();
        }

        return View(new BookTitleDetailsViewModel { Title = title });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new BookTitleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookTitleFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _bookService.CreateTitleAsync(model.ToInput(), cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["StatusMessage"] = $"Заглавието „{model.Title.Trim()}“ е добавено.";

        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var title = await _bookService.GetTitleAsync(id, cancellationToken);

        if (title is null)
        {
            return NotFound();
        }

        return View(BookTitleFormViewModel.FromDetails(title));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookTitleFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (model.Id is null)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _bookService.UpdateTitleAsync(model.Id.Value, model.ToInput(), cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["StatusMessage"] = $"Промените по „{model.Title.Trim()}“ са запазени.";

        return RedirectToAction(nameof(Details), new { id = model.Id.Value });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Archive(int id, CancellationToken cancellationToken = default)
    {
        var result = await _bookService.SetArchivedAsync(id, true, cancellationToken);

        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "Заглавието е архивирано." : result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id, CancellationToken cancellationToken = default)
    {
        var result = await _bookService.SetArchivedAsync(id, false, cancellationToken);

        TempData[result.Succeeded ? "StatusMessage" : "ErrorMessage"] =
            result.Succeeded ? "Заглавието е върнато в каталога." : result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }
}
