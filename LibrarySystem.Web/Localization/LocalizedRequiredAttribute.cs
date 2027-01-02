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

    private static readonly Dictionary<string, string> ArabicMessagesByKey = new(System.StringComparer.OrdinalIgnoreCase)
    {
        ["Book_Title_Required"] = "حقل العنوان مطلوب",
        ["Book_Isbn_Required"] = "حقل الرقم الدولي المعياري مطلوب",
        ["Book_Author_Required"] = "حقل المؤلف مطلوب",
        ["Book_Category_Required"] = "حقل الفئة مطلوب"
    };

    public LocalizedRequiredAttribute(string resourceKey)
    {
        _resourceKey = resourceKey;
    }

    private static string LocalizeFieldName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "هذا الحقل" : "This field";
        }

        if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" &&
            ArabicFieldNames.TryGetValue(name.Trim(), out var arName))
        {
            return arName;
        }

        return name.Trim();
    }

    public override string FormatErrorMessage(string name)
    {
        var label = LocalizeFieldName(name);
        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar"
            ? $"حقل {label} مطلوب"
            : $"The {label} field is required.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var result = base.IsValid(value, validationContext);
        if (result is null)
        {
            return ValidationResult.Success;
        }

        var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        var localizer = validationContext.GetService<IStringLocalizer<SharedResource>>();
        var localized = localizer?[_resourceKey];

        string message;
        if (localized is not null && !localized.ResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
        {
            message = localized.Value.TrimEnd('.');
        }
        else if (isArabic && ArabicMessagesByKey.TryGetValue(_resourceKey, out var arMessage))
        {
            message = arMessage;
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