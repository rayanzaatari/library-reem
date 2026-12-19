using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

public class LocalizationController : Controller
{
    private static readonly HashSet<string> SupportedCultures = ["en", "ar", "fr"];

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetLanguage(string culture, string? returnUrl = null)
    {
        var normalized = SupportedCultures.Contains(culture) ? culture : "en";

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(normalized)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
