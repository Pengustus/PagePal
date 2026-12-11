using Microsoft.AspNetCore.Mvc;
using PagePal.Services.Books;
using PagePal.Web.ViewModels.Catalog;

namespace PagePal.Web.Controllers;

/// <summary>
/// Public catalogue: browsing and searching the library collection.
/// </summary>
public class CatalogController : Controller
{
    private const int PageSize = 12;

    private readonly IBookService _bookService;

    public CatalogController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? genre,
        bool onlyAvailable = false,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _bookService.SearchAsync(
            new CatalogQuery
            {
                Search = search,
                Genre = genre,
                OnlyAvailable = onlyAvailable,
                Page = page,
                PageSize = PageSize
            },
            cancellationToken);

        var model = new CatalogIndexViewModel
        {
            Search = search,
            Genre = genre,
            OnlyAvailable = onlyAvailable,
            Genres = await _bookService.GetGenresAsync(cancellationToken),
            Result = result
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var title = await _bookService.GetTitleAsync(id, cancellationToken);

        if (title is null || title.IsArchived)
        {
            return NotFound();
        }

        return View(new BookDetailsViewModel { Title = title });
    }
}
