using System.Globalization;

namespace LibrarySystem.Web.Helpers;

public static class AuthorLocalization
{
    private static readonly Dictionary<string, string> ArabicNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Jane Austen"] = "\u062C\u064A\u0646 \u0623\u0648\u0633\u062A\u0646",
        ["Sarah Maclean"] = "\u0633\u0627\u0631\u0629 \u0645\u0627\u0643\u0644\u064A\u0646",
        ["George Orwell"] = "\u062C\u0648\u0631\u062C \u0623\u0648\u0631\u0648\u064A\u0644",
        ["Agatha Christie"] = "\u0623\u062C\u0627\u062B\u0627 \u0643\u0631\u064A\u0633\u062A\u064A",
        ["William Shakespeare"] = "\u0648\u0644\u064A\u0627\u0645 \u0634\u0643\u0633\u0628\u064A\u0631",
        ["Charles Dickens"] = "\u062A\u0634\u0627\u0631\u0644\u0632 \u062F\u064A\u0643\u0646\u0632",
        ["Fyodor Dostoevsky"] = "\u0641\u064A\u0648\u062F\u0648\u0631 \u062F\u0648\u0633\u062A\u0648\u064A\u064A\u0641\u0633\u0643\u064A",
        ["Ernest Hemingway"] = "\u0625\u0631\u0646\u0633\u062A \u0647\u0645\u0646\u063A\u0648\u0627\u064A",
        ["Mark Twain"] = "\u0645\u0627\u0631\u0643 \u062A\u0648\u064A\u0646",
        ["J.K. Rowling"] = "\u062C. \u0643. \u0631\u0648\u0644\u064A\u0646\u063A",
        ["Naguib Mahfouz"] = "\u0646\u062C\u064A\u0628 \u0645\u062D\u0641\u0648\u0638"
    };

    private static readonly Dictionary<string, string> FrenchNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Jane Austen"] = "Jane Austen",
        ["Sarah Maclean"] = "Sarah Maclean",
        ["George Orwell"] = "George Orwell",
        ["Agatha Christie"] = "Agatha Christie",
        ["William Shakespeare"] = "William Shakespeare",
        ["Charles Dickens"] = "Charles Dickens",
        ["Fyodor Dostoevsky"] = "Fiodor Dosto\u00EFevski",
        ["Ernest Hemingway"] = "Ernest Hemingway",
        ["Mark Twain"] = "Mark Twain",
        ["J.K. Rowling"] = "J. K. Rowling",
        ["Naguib Mahfouz"] = "Naguib Mahfouz"
    };

    public static string Localize(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return string.Empty;

        var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
        var trimmed = fullName.Trim();

        if (lang == "ar" && ArabicNames.TryGetValue(trimmed, out var ar))
            return ar;

        if (lang == "fr" && FrenchNames.TryGetValue(trimmed, out var fr))
            return fr;

        return fullName;
    }
}