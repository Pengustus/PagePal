using PagePal.Data.Entities.Enums;

namespace PagePal.Services.Books;

/// <summary>
/// Catalogue row: a title with the aggregate availability of its physical copies.
/// </summary>
public sealed record BookTitleSummary(
    int Id,
    string Isbn,
    string Title,
    string Author,
    string Genre,
    int PublishedYear,
    string? CoverImageUrl,
    bool IsArchived,
    int TotalCopies,
    int AvailableCopies)
{
    public bool IsAvailable => AvailableCopies > 0;
}

/// <summary>
/// A single physical copy as shown to a librarian.
/// </summary>
public sealed record BookCopySummary(
    int Id,
    string InventoryNumber,
    string Condition,
    BookCopyStatus Status);

/// <summary>
/// A physical copy together with the title it belongs to, used by the edit form.
/// </summary>
public sealed record BookCopyDetails(
    int Id,
    string InventoryNumber,
    string Condition,
    BookCopyStatus Status,
    int BookTitleId,
    string BookTitleName);

/// <summary>
/// Full title information including every physical copy.
/// </summary>
public sealed record BookTitleDetails(
    int Id,
    string Isbn,
    string Title,
    string Author,
    string Genre,
    int PublishedYear,
    string? Description,
    string? CoverImageUrl,
    bool IsArchived,
    IReadOnlyList<BookCopySummary> Copies)
{
    public int AvailableCopies => Copies.Count(c => c.Status == BookCopyStatus.Available);
}

/// <summary>
/// Filters and paging for the catalogue search.
/// </summary>
public sealed record CatalogQuery
{
    public string? Search { get; init; }

    public string? Genre { get; init; }

    public bool OnlyAvailable { get; init; }

    public bool IncludeArchived { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 12;
}

/// <summary>
/// Editable fields of a bibliographic title.
/// </summary>
public sealed record BookTitleInput(
    string Isbn,
    string Title,
    string Author,
    string Genre,
    int PublishedYear,
    string? Description,
    string? CoverImageUrl);

/// <summary>
/// Editable fields of a physical copy.
/// </summary>
public sealed record BookCopyInput(
    string InventoryNumber,
    string Condition,
    BookCopyStatus Status);
