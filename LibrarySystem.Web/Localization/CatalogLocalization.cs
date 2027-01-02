using System;
using System.Collections.Generic;
using System.Globalization;

namespace LibrarySystem.Web.Localization;

public static class CatalogLocalization
{
    private static readonly Dictionary<string, (string Ar, string Fr, string En)> Categories =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["fiction"] = ("خيالي", "Roman", "Fiction"),
            ["roman"] = ("خيالي", "Roman", "Fiction"),
            ["خيالي"] = ("خيالي", "Roman", "Fiction"),

            ["non-fiction"] = ("غير خيالي", "Documentaires", "Non-fiction"),
            ["nonfiction"] = ("غير خيالي", "Documentaires", "Non-fiction"),
            ["documentaire"] = ("غير خيالي", "Documentaires", "Non-fiction"),
            ["documentaires"] = ("غير خيالي", "Documentaires", "Non-fiction"),
            ["غير خيالي"] = ("غير خيالي", "Documentaires", "Non-fiction"),

            ["technology"] = ("التقنية", "Technologie", "Technology"),
            ["technologie"] = ("التقنية", "Technologie", "Technology"),
            ["التقنية"] = ("التقنية", "Technologie", "Technology")
        };

    private static readonly Dictionary<string, (string Ar, string Fr, string En)> Authors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["jane austen"] = ("جين أوستن", "Jane Austen", "Jane Austen"),
            ["جين أوستن"] = ("جين أوستن", "Jane Austen", "Jane Austen"),

            ["sarah maclean"] = ("سارة ماكلين", "Sarah MacLean", "Sarah MacLean"),
            ["sarah macneil"] = ("سارة ماكلين", "Sarah MacLean", "Sarah MacLean"),
            ["سارة ماكلين"] = ("سارة ماكلين", "Sarah MacLean", "Sarah MacLean")
        };

    public static string Localize(string? value, bool isCategory, string? cultureCode = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var trimmed = value.Trim();
        var lang = (cultureCode ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName).ToLowerInvariant();
        var dict = isCategory ? Categories : Authors;

        if (!dict.TryGetValue(trimmed, out var entry))
            return trimmed;

        return lang switch
        {
            "ar" => entry.Ar,
            "fr" => entry.Fr,
            _ => entry.En
        };
    }
}