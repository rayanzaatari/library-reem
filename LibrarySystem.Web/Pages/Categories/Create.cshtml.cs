using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Categories;


[Authorize]
public sealed class CreateModel(ICategoryService categoryService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    
public sealed class InputModel
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await categoryService.CreateAsync(new CreateCategoryDto(Input.Name), cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create category.");
            return Page();
        }

        TempData["StatusMessage"] = "Category created.";
        return RedirectToPage("Index");
    }
}
