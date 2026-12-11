using PagePal.Data.Entities.Enums;

namespace PagePal.Web.Helpers;

/// <summary>
/// Bulgarian labels for values that are stored as enums, so every view shows the same wording.
/// </summary>
public static class DisplayNames
{
    public static string CopyStatus(BookCopyStatus status) => status switch
    {
        BookCopyStatus.Available => "Наличен",
        BookCopyStatus.Borrowed => "Зает",
        BookCopyStatus.Reserved => "Резервиран",
        BookCopyStatus.Lost => "Изгубен",
        _ => status.ToString()
    };

    public static string CopyStatusBadge(BookCopyStatus status) => status switch
    {
        BookCopyStatus.Available => "bg-success",
        BookCopyStatus.Borrowed => "bg-warning text-dark",
        BookCopyStatus.Reserved => "bg-info text-dark",
        BookCopyStatus.Lost => "bg-secondary",
        _ => "bg-secondary"
    };
}
