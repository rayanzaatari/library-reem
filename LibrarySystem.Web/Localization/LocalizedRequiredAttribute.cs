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

    public override string FormatErrorMessage(string name) => name;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var result = base.IsValid(value, validationContext);
        if (result is null)
        {
            return ValidationResult.Success;
        }

        var localizer = validationContext.GetService<IStringLocalizer<SharedResource>>();
        var message = localizer is not null
            ? localizer[_resourceKey].Value
            : ErrorMessage ?? $"{validationContext.DisplayName} is required.";

        if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar")
        {
            message = message.TrimEnd('.');
        }

        return new ValidationResult(message, validationContext.MemberName is { } m ? new[] { m } : null);
    }
}