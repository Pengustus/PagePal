using PagePal.Services.Common;

namespace PagePal.Services.Books;

public interface IBookService
{
    /// <summary>
    /// Searches the catalogue by title, author or ISBN, optionally filtered by genre and availability.
    /// </summary>
    Task<PagedResult<BookTitleSummary>> SearchAsync(CatalogQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Distinct genres present in the catalogue, used to populate the filter.
    /// </summary>
    Task<IReadOnlyList<string>> GetGenresAsync(CancellationToken cancellationToken = default);

    Task<BookTitleDetails?> GetTitleAsync(int id, CancellationToken cancellationToken = default);

    Task<BookCopyDetails?> GetCopyAsync(int copyId, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> CreateTitleAsync(BookTitleInput input, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateTitleAsync(int id, BookTitleInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Archives or restores a title. Archived titles disappear from the public catalogue.
    /// </summary>
    Task<ServiceResult> SetArchivedAsync(int id, bool isArchived, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> AddCopyAsync(int titleId, BookCopyInput input, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateCopyAsync(int copyId, BookCopyInput input, CancellationToken cancellationToken = default);

    Task<ServiceResult> RemoveCopyAsync(int copyId, CancellationToken cancellationToken = default);
}
