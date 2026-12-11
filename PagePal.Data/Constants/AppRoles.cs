namespace PagePal.Data.Constants;

/// <summary>
/// Role names used across the application. Kept as constants so authorization attributes
/// and seeding cannot drift apart.
/// </summary>
public static class AppRoles
{
    public const string Reader = "Reader";
    public const string Librarian = "Librarian";
    public const string Admin = "Admin";
}
