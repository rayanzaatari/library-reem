namespace LibrarySystem.Infrastructure.Identity;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Librarian = "Librarian";
    public const string Borrower = "Borrower";

    public static readonly string[] All = [Admin, Librarian, Borrower];
}
