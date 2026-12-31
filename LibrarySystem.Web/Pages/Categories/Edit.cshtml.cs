using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Categories;


[Authorize]
public sealed class EditModel(ICategoryService categoryService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    
public sealed class InputModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var category = await categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
            return NotFound();

        Input = new InputModel { Id = category.Id, Name = category.Name };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await categoryService.UpdateAsync(Input.Id, new UpdateCategoryDto(Input.Name), cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "NotFound")
                return NotFound();

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update category.");
            return Page();
        }

        TempData["StatusMessage"] = "Category updated.";
        return RedirectToPage("Index");
    }
}
