using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Localization;

public sealed class LocalizedRequiredAttribute : RequiredAttribute
{
    private readonly string _resourceKey;

    public LocalizedRequiredAttribute(string resourceKey)
    {
        _resourceKey = resourceKey;
    }

    public override string FormatErrorMessage(string name)
    {
        var label = string.IsNullOrWhiteSpace(name) ? "This field" : name;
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

        var localizer = validationContext.GetService<IStringLocalizer<SharedResource>>();
        var localized = localizer?[_resourceKey];

        var message = (localized is not null && !localized.ResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
            ? localized.Value.TrimEnd('.')
            : FormatErrorMessage(validationContext.DisplayName);

        var members = validationContext.MemberName is { } m ? new[] { m } : null;
        return new ValidationResult(message, members);
    }
}