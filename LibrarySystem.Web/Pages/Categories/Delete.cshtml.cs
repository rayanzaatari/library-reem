using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Categories;


[Authorize]
public sealed class DeleteModel(ICategoryService categoryService) : PageModel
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
        var result = await categoryService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "NotFound")
                return NotFound();

            TempData["ErrorMessage"] = result.ErrorMessage ?? "Cannot delete category.";
            return RedirectToPage("Index");
        }

        TempData["StatusMessage"] = "Category deleted.";
        return RedirectToPage("Index");
    }
}
