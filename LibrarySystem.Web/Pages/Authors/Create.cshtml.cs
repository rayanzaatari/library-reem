using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Authors;


[Authorize]
public sealed class CreateModel(IAuthorService authorService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    
public sealed class InputModel
    {
        [Required]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await authorService.CreateAsync(new CreateAuthorDto(Input.Name), cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to create author.");
            return Page();
        }

        TempData["StatusMessage"] = "Author created.";
        return RedirectToPage("Index");
    }
}
