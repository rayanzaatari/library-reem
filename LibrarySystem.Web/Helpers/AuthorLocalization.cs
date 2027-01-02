using System.Globalization;

namespace LibrarySystem.Web.Helpers;

public static class AuthorLocalization
{
    private static readonly Dictionary<string, string> ArabicNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Jane Austen"] = "جين أوستن",
        ["Sarah Maclean"] = "سارة ماكلين",
        ["George Orwell"] = "جورج أورويل",
        ["Agatha Christie"] = "أجاثا كريستي",
        ["William Shakespeare"] = "وليام شكسبير",
        ["Charles Dickens"] = "تشارلز ديكنز",
        ["Fyodor Dostoevsky"] = "فيودور دوستويفسكي",
        ["Ernest Hemingway"] = "إرنست همنغواي",
        ["Mark Twain"] = "مارك توين",
        ["J.K. Rowling"] = "ج. ك. رولينغ",
        ["Naguib Mahfouz"] = "نجيب محفوظ"
    };

    public static string Localize(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return string.Empty;

        var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            .Equals("ar", StringComparison.OrdinalIgnoreCase);

        if (!isArabic)
            return fullName;

        return ArabicNames.TryGetValue(fullName.Trim(), out var arabic)
            ? arabic
            : fullName;
    }
}