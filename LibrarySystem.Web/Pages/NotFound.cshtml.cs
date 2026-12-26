using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages;

public class NotFoundModel : PageModel
{
    private readonly ILogger<NotFoundModel> _logger;

    public NotFoundModel(ILogger<NotFoundModel> logger) => _logger = logger;

    public void OnGet()
    {
        Response.StatusCode = 404;
        _logger.LogWarning("404 Not Found for path {Path}", HttpContext.Request.Path);
    }
}
