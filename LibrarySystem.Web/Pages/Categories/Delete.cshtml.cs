using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Categories;


[Authorize]
public sealed class DeleteModel(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer) : PageModel
{
    public CategoryDto? Category { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        Category = await categoryService.GetByIdAsync(id, cancellationToken);
        if (Category is null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || id <= 0)
        {
            TempData["ErrorMessage"] = localizer["Category_DeleteFailed"].Value;
            return RedirectToPage("Index");
        }

        var result = await categoryService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            var errorMessage = result.ErrorMessage;
if (!string.IsNullOrWhiteSpace(errorMessage) &&
    errorMessage.Contains("category that has books", StringComparison.OrdinalIgnoreCase))
{
    errorMessage = localizer["Categories_Delete_HasBooks"].Value;
}
TempData["ErrorMessage"] = errorMessage ?? localizer["Category_DeleteFailed"].Value;
            return RedirectToPage("Index");
        }

        TempData["StatusMessage"] = localizer["Category_Deleted"].Value;
        return RedirectToPage("Index");
    }
}
