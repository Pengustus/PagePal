using System.ComponentModel.DataAnnotations;
using PagePal.Data.Entities.Enums;
using PagePal.Services.Books;

namespace PagePal.Web.ViewModels.BookCopies;

public class BookCopyFormViewModel
{
    private static readonly BookCopyStatus[] EditableStatuses =
        [BookCopyStatus.Available, BookCopyStatus.Lost];

    public int? Id { get; set; }

    public int BookTitleId { get; set; }

    public string BookTitleName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете инвентарен номер.")]
    [StringLength(50, ErrorMessage = "Инвентарният номер не може да е по-дълъг от {1} символа.")]
    [Display(Name = "Инвентарен номер")]
    public string InventoryNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете състояние.")]
    [StringLength(50, ErrorMessage = "Състоянието не може да е по-дълго от {1} символа.")]
    [Display(Name = "Състояние")]
    public string Condition { get; set; } = "Добро";

    [Display(Name = "Статус")]
    public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;

    /// <summary>
    /// Statuses the librarian is allowed to pick. Copies that are borrowed or reserved are locked
    /// to their current status until the loan workflow releases them.
    /// </summary>
    public IReadOnlyList<BookCopyStatus> AllowedStatuses { get; set; } = EditableStatuses;

    public BookCopyInput ToInput() => new(InventoryNumber, Condition, Status);

    public static BookCopyFormViewModel FromDetails(BookCopyDetails copy) => new()
    {
        Id = copy.Id,
        BookTitleId = copy.BookTitleId,
        BookTitleName = copy.BookTitleName,
        InventoryNumber = copy.InventoryNumber,
        Condition = copy.Condition,
        Status = copy.Status,
        AllowedStatuses = copy.Status is BookCopyStatus.Available or BookCopyStatus.Lost
            ? EditableStatuses
            : [copy.Status]
    };
}
