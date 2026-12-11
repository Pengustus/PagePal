using Microsoft.EntityFrameworkCore;
using PagePal.Data.Entities;
using PagePal.Data.Entities.Enums;
using PagePal.Data.Repositories;
using PagePal.Services.Common;

namespace PagePal.Services.Books;

/// <summary>
/// Catalogue and inventory operations. Contains no HTTP or MVC types so it can be unit tested directly.
/// </summary>
public class BookService : IBookService
{
    private const int DefaultPageSize = 12;
    private const int MaxPageSize = 48;

    // Statuses a librarian may set by hand. Borrowed and Reserved are driven by the loan workflow.
    private static readonly BookCopyStatus[] LibrarianSettableStatuses =
        [BookCopyStatus.Available, BookCopyStatus.Lost];

    private readonly IUnitOfWork _unitOfWork;

    public BookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<BookTitleSummary>> SearchAsync(
        CatalogQuery query,
        CancellationToken cancellationToken = default)
    {
        query ??= new CatalogQuery();

        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize <= 0 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);

        var titles = _unitOfWork.BookTitles.Query();

        if (!query.IncludeArchived)
        {
            titles = titles.Where(t => !t.IsArchived);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            titles = titles.Where(t =>
                t.Title.Contains(term) ||
                t.Author.Contains(term) ||
                t.ISBN.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Genre))
        {
            var genre = query.Genre.Trim();
            titles = titles.Where(t => t.Genre == genre);
        }

        if (query.OnlyAvailable)
        {
            titles = titles.Where(t => t.Copies.Any(c => c.Status == BookCopyStatus.Available));
        }

        var totalCount = await titles.CountAsync(cancellationToken);

        var items = await titles
            .OrderBy(t => t.Title)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new BookTitleSummary(
                t.Id,
                t.ISBN,
                t.Title,
                t.Author,
                t.Genre,
                t.PublishedYear,
                t.CoverImageUrl,
                t.IsArchived,
                t.Copies.Count,
                t.Copies.Count(c => c.Status == BookCopyStatus.Available)))
            .ToListAsync(cancellationToken);

        return new PagedResult<BookTitleSummary>(items, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<string>> GetGenresAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.BookTitles.Query()
            .AsNoTracking()
            .Where(t => !t.IsArchived)
            .Select(t => t.Genre)
            .Distinct()
            .OrderBy(g => g)
            .ToListAsync(cancellationToken);
    }

    public async Task<BookTitleDetails?> GetTitleAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.BookTitles.Query()
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new BookTitleDetails(
                t.Id,
                t.ISBN,
                t.Title,
                t.Author,
                t.Genre,
                t.PublishedYear,
                t.Description,
                t.CoverImageUrl,
                t.IsArchived,
                t.Copies
                    .OrderBy(c => c.InventoryNumber)
                    .Select(c => new BookCopySummary(c.Id, c.InventoryNumber, c.Condition, c.Status))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<BookCopyDetails?> GetCopyAsync(int copyId, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.BookCopies.Query()
            .AsNoTracking()
            .Where(c => c.Id == copyId)
            .Select(c => new BookCopyDetails(
                c.Id,
                c.InventoryNumber,
                c.Condition,
                c.Status,
                c.BookTitleId,
                c.BookTitle.Title))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ServiceResult<int>> CreateTitleAsync(
        BookTitleInput input,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateTitle(input);
        if (validationError is not null)
        {
            return ServiceResult<int>.Fail(validationError);
        }

        var isbn = input.Isbn.Trim();

        if (await _unitOfWork.BookTitles.AnyAsync(t => t.ISBN == isbn))
        {
            return ServiceResult<int>.Fail($"A title with ISBN \"{isbn}\" already exists.");
        }

        var title = new BookTitle
        {
            ISBN = isbn,
            Title = input.Title.Trim(),
            Author = input.Author.Trim(),
            Genre = input.Genre.Trim(),
            PublishedYear = input.PublishedYear,
            Description = NormalizeOptional(input.Description),
            CoverImageUrl = NormalizeOptional(input.CoverImageUrl)
        };

        await _unitOfWork.BookTitles.AddAsync(title);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<int>.Ok(title.Id);
    }

    public async Task<ServiceResult> UpdateTitleAsync(
        int id,
        BookTitleInput input,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateTitle(input);
        if (validationError is not null)
        {
            return ServiceResult.Fail(validationError);
        }

        var title = await _unitOfWork.BookTitles.GetByIdAsync(id);
        if (title is null)
        {
            return ServiceResult.Fail("The title no longer exists.");
        }

        var isbn = input.Isbn.Trim();

        if (await _unitOfWork.BookTitles.AnyAsync(t => t.ISBN == isbn && t.Id != id))
        {
            return ServiceResult.Fail($"Another title already uses ISBN \"{isbn}\".");
        }

        title.ISBN = isbn;
        title.Title = input.Title.Trim();
        title.Author = input.Author.Trim();
        title.Genre = input.Genre.Trim();
        title.PublishedYear = input.PublishedYear;
        title.Description = NormalizeOptional(input.Description);
        title.CoverImageUrl = NormalizeOptional(input.CoverImageUrl);

        _unitOfWork.BookTitles.Update(title);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> SetArchivedAsync(
        int id,
        bool isArchived,
        CancellationToken cancellationToken = default)
    {
        var title = await _unitOfWork.BookTitles.GetByIdAsync(id);
        if (title is null)
        {
            return ServiceResult.Fail("The title no longer exists.");
        }

        title.IsArchived = isArchived;

        _unitOfWork.BookTitles.Update(title);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<int>> AddCopyAsync(
        int titleId,
        BookCopyInput input,
        CancellationToken cancellationToken = default)
    {
        var title = await _unitOfWork.BookTitles.GetByIdAsync(titleId);
        if (title is null)
        {
            return ServiceResult<int>.Fail("The title no longer exists.");
        }

        if (title.IsArchived)
        {
            return ServiceResult<int>.Fail("Copies cannot be added to an archived title. Restore it first.");
        }

        var validationError = ValidateCopy(input);
        if (validationError is not null)
        {
            return ServiceResult<int>.Fail(validationError);
        }

        if (!LibrarianSettableStatuses.Contains(input.Status))
        {
            return ServiceResult<int>.Fail(
                $"A new copy must be either {BookCopyStatus.Available} or {BookCopyStatus.Lost}.");
        }

        var inventoryNumber = input.InventoryNumber.Trim();

        if (await _unitOfWork.BookCopies.AnyAsync(c => c.InventoryNumber == inventoryNumber))
        {
            return ServiceResult<int>.Fail($"Inventory number \"{inventoryNumber}\" is already in use.");
        }

        var copy = new BookCopy
        {
            BookTitleId = titleId,
            InventoryNumber = inventoryNumber,
            Condition = input.Condition.Trim(),
            Status = input.Status
        };

        await _unitOfWork.BookCopies.AddAsync(copy);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Covers the race where two librarians save the same inventory number at once.
            return ServiceResult<int>.Fail($"Inventory number \"{inventoryNumber}\" is already in use.");
        }

        return ServiceResult<int>.Ok(copy.Id);
    }

    public async Task<ServiceResult> UpdateCopyAsync(
        int copyId,
        BookCopyInput input,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateCopy(input);
        if (validationError is not null)
        {
            return ServiceResult.Fail(validationError);
        }

        var copy = await _unitOfWork.BookCopies.GetByIdAsync(copyId);
        if (copy is null)
        {
            return ServiceResult.Fail("The copy no longer exists.");
        }

        if (copy.Status is BookCopyStatus.Borrowed or BookCopyStatus.Reserved && copy.Status != input.Status)
        {
            return ServiceResult.Fail(
                $"A copy that is currently {copy.Status} cannot change status. Process the loan or reservation first.");
        }

        if (!LibrarianSettableStatuses.Contains(input.Status) && input.Status != copy.Status)
        {
            return ServiceResult.Fail(
                $"The status can only be set to {BookCopyStatus.Available} or {BookCopyStatus.Lost} manually.");
        }

        var inventoryNumber = input.InventoryNumber.Trim();

        if (await _unitOfWork.BookCopies.AnyAsync(c => c.InventoryNumber == inventoryNumber && c.Id != copyId))
        {
            return ServiceResult.Fail($"Inventory number \"{inventoryNumber}\" is already in use.");
        }

        copy.InventoryNumber = inventoryNumber;
        copy.Condition = input.Condition.Trim();
        copy.Status = input.Status;

        _unitOfWork.BookCopies.Update(copy);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ServiceResult.Fail(
                "This copy was changed by someone else in the meantime. Reload the page and try again.");
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Fail($"Inventory number \"{inventoryNumber}\" is already in use.");
        }

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RemoveCopyAsync(int copyId, CancellationToken cancellationToken = default)
    {
        var copy = await _unitOfWork.BookCopies.GetByIdAsync(copyId);
        if (copy is null)
        {
            return ServiceResult.Fail("The copy no longer exists.");
        }

        if (copy.Status is BookCopyStatus.Borrowed or BookCopyStatus.Reserved)
        {
            return ServiceResult.Fail(
                $"A copy that is currently {copy.Status} cannot be removed. Process the loan or reservation first.");
        }

        if (await _unitOfWork.Loans.AnyAsync(l => l.BookCopyId == copyId))
        {
            return ServiceResult.Fail(
                "This copy has loan history and cannot be deleted. Mark it as Lost instead.");
        }

        _unitOfWork.BookCopies.Remove(copy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult.Ok();
    }

    private static string? ValidateTitle(BookTitleInput input)
    {
        if (input is null)
        {
            return "No title data was supplied.";
        }

        if (string.IsNullOrWhiteSpace(input.Isbn))
        {
            return "ISBN is required.";
        }

        if (input.Isbn.Trim().Length > 20)
        {
            return "ISBN cannot be longer than 20 characters.";
        }

        if (string.IsNullOrWhiteSpace(input.Title))
        {
            return "Title is required.";
        }

        if (input.Title.Trim().Length > 200)
        {
            return "Title cannot be longer than 200 characters.";
        }

        if (string.IsNullOrWhiteSpace(input.Author))
        {
            return "Author is required.";
        }

        if (string.IsNullOrWhiteSpace(input.Genre))
        {
            return "Genre is required.";
        }

        var latestYear = DateTime.UtcNow.Year + 1;
        if (input.PublishedYear < 1 || input.PublishedYear > latestYear)
        {
            return $"Published year must be between 1 and {latestYear}.";
        }

        return null;
    }

    private static string? ValidateCopy(BookCopyInput input)
    {
        if (input is null)
        {
            return "No copy data was supplied.";
        }

        if (string.IsNullOrWhiteSpace(input.InventoryNumber))
        {
            return "Inventory number is required.";
        }

        if (input.InventoryNumber.Trim().Length > 50)
        {
            return "Inventory number cannot be longer than 50 characters.";
        }

        if (string.IsNullOrWhiteSpace(input.Condition))
        {
            return "Condition is required.";
        }

        return null;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
