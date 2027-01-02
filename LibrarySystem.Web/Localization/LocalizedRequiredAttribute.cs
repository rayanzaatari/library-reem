using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Localization;

public sealed class LocalizedRequiredAttribute : RequiredAttribute
{
    private readonly string _resourceKey;

    private static readonly Dictionary<string, string> ArabicFieldNames = new(System.StringComparer.OrdinalIgnoreCase)
    {
        ["Title"] = "العنوان",
        ["ISBN"] = "الرقم الدولي المعياري",
        ["Isbn"] = "الرقم الدولي المعياري",
        ["Author"] = "المؤلف",
        ["AuthorId"] = "المؤلف",
        ["Category"] = "الفئة",
        ["CategoryId"] = "الفئة"
    };

    private static readonly Dictionary<string, string> FrenchFieldNames = new(System.StringComparer.OrdinalIgnoreCase)
    {
        ["Title"] = "Titre",
        ["ISBN"] = "ISBN",
        ["Isbn"] = "ISBN",
        ["Author"] = "Auteur",
        ["AuthorId"] = "Auteur",
        ["Category"] = "Catégorie",
        ["CategoryId"] = "Catégorie"
    };

    private static readonly Dictionary<string, string> ArabicMessagesByKey = new(System.StringComparer.OrdinalIgnoreCase)
    {
        ["Book_Title_Required"] = "حقل العنوان مطلوب",
        ["Book_Isbn_Required"] = "حقل الرقم الدولي المعياري مطلوب",
        ["Book_Author_Required"] = "حقل المؤلف مطلوب",
        ["Book_Category_Required"] = "حقل الفئة مطلوب"
    };

    private static readonly Dictionary<string, string> FrenchMessagesByKey = new(System.StringComparer.OrdinalIgnoreCase)
    {
        ["Book_Title_Required"] = "Le champ Titre est obligatoire.",
        ["Book_Isbn_Required"] = "Le champ ISBN est obligatoire.",
        ["Book_Author_Required"] = "Le champ Auteur est obligatoire.",
        ["Book_Category_Required"] = "Le champ Catégorie est obligatoire."
    };

    public LocalizedRequiredAttribute(string resourceKey)
    {
        _resourceKey = resourceKey;
    }

    private static string LocalizeFieldName(string? name, string lang)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return lang switch
            {
                "ar" => "هذا الحقل",
                "fr" => "ce champ",
                _ => "This field"
            };
        }

        var trimmed = name.Trim();
        if (lang == "ar" && ArabicFieldNames.TryGetValue(trimmed, out var arName))
        {
            return arName;
        }

        if (lang == "fr" && FrenchFieldNames.TryGetValue(trimmed, out var frName))
        {
            return frName;
        }

        return trimmed;
    }

    public override string FormatErrorMessage(string name)
    {
        var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var label = LocalizeFieldName(name, lang);

        return lang switch
        {
            "ar" => $"حقل {label} مطلوب",
            "fr" => $"Le champ {label} est obligatoire.",
            _ => $"The {label} field is required."
        };
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var result = base.IsValid(value, validationContext);
        if (result is null)
        {
            return ValidationResult.Success;
        }

        var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var localizer = validationContext.GetService<IStringLocalizer<SharedResource>>();
        var localized = localizer?[_resourceKey];

        string message;
        if (localized is not null && !localized.ResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
        {
            message = lang == "ar" ? localized.Value.TrimEnd('.') : localized.Value;
        }
        else if (lang == "ar" && ArabicMessagesByKey.TryGetValue(_resourceKey, out var arMessage))
        {
            message = arMessage;
        }
        else if (lang == "fr" && FrenchMessagesByKey.TryGetValue(_resourceKey, out var frMessage))
        {
            message = frMessage;
        }
        else
        {
            var displayOrMember = !string.IsNullOrWhiteSpace(validationContext.DisplayName)
                ? validationContext.DisplayName
                : validationContext.MemberName;
            message = FormatErrorMessage(displayOrMember ?? string.Empty);
        }

        var members = validationContext.MemberName is { } m ? new[] { m } : null;
        return new ValidationResult(message, members);
    }
}