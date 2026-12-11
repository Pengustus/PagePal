using PagePal.Services.Books;
using PagePal.Services.Common;

namespace PagePal.Web.ViewModels.Catalog;

public class CatalogIndexViewModel
{
    public string? Search { get; set; }

    public string? Genre { get; set; }

    public bool OnlyAvailable { get; set; }

    public IReadOnlyList<string> Genres { get; set; } = Array.Empty<string>();

    public PagedResult<BookTitleSummary> Result { get; set; } =
        new(Array.Empty<BookTitleSummary>(), 1, 12, 0);
}
