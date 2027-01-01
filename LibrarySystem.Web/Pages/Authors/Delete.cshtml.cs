using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Authors;


[Authorize]
public sealed class DeleteModel(IAuthorService authorService, IStringLocalizer<SharedResource> localizer) : PageModel
{
    public AuthorDto? Author { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        Author = await authorService.GetByIdAsync(id, cancellationToken);
        if (Author is null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || id <= 0)
        {
            TempData["ErrorMessage"] = localizer["Author_DeleteFailed"].Value;
            return RedirectToPage("Index");
        }

        var result = await authorService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            var errorMessage = result.ErrorMessage;
if (!string.IsNullOrWhiteSpace(errorMessage) &&
    errorMessage.Contains("author that has books", StringComparison.OrdinalIgnoreCase))
{
    errorMessage = localizer["Authors_Delete_HasBooks"].Value;
}
TempData["ErrorMessage"] = errorMessage ?? localizer["Author_DeleteFailed"].Value;
            return RedirectToPage("Index");
        }

        TempData["StatusMessage"] = localizer["Author_Deleted"].Value;
        return RedirectToPage("Index");
    }
}
