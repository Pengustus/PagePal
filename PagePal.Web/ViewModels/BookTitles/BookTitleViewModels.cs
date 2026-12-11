using System.ComponentModel.DataAnnotations;
using PagePal.Services.Books;
using PagePal.Services.Common;

namespace PagePal.Web.ViewModels.BookTitles;

public class BookTitleListViewModel
{
    public string? Search { get; set; }

    public bool IncludeArchived { get; set; }

    public PagedResult<BookTitleSummary> Result { get; set; } =
        new(Array.Empty<BookTitleSummary>(), 1, 20, 0);
}

public class BookTitleDetailsViewModel
{
    public BookTitleDetails Title { get; set; } = null!;
}

public class BookTitleFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Въведете ISBN.")]
    [StringLength(20, ErrorMessage = "ISBN не може да е по-дълъг от {1} символа.")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(200, ErrorMessage = "Заглавието не може да е по-дълго от {1} символа.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете автор.")]
    [StringLength(150, ErrorMessage = "Името на автора не може да е по-дълго от {1} символа.")]
    [Display(Name = "Автор")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете жанр.")]
    [StringLength(100, ErrorMessage = "Жанрът не може да е по-дълъг от {1} символа.")]
    [Display(Name = "Жанр")]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 2100, ErrorMessage = "Въведете година между {1} и {2}.")]
    [Display(Name = "Година на издаване")]
    public int PublishedYear { get; set; } = DateTime.UtcNow.Year;

    [StringLength(2000, ErrorMessage = "Анотацията не може да е по-дълга от {1} символа.")]
    [Display(Name = "Анотация")]
    public string? Description { get; set; }

    [StringLength(500, ErrorMessage = "Адресът на корицата не може да е по-дълъг от {1} символа.")]
    [Display(Name = "Адрес на корица (по избор)")]
    public string? CoverImageUrl { get; set; }

    public BookTitleInput ToInput() =>
        new(Isbn, Title, Author, Genre, PublishedYear, Description, CoverImageUrl);

    public static BookTitleFormViewModel FromDetails(BookTitleDetails details) => new()
    {
        Id = details.Id,
        Isbn = details.Isbn,
        Title = details.Title,
        Author = details.Author,
        Genre = details.Genre,
        PublishedYear = details.PublishedYear,
        Description = details.Description,
        CoverImageUrl = details.CoverImageUrl
    };
}
