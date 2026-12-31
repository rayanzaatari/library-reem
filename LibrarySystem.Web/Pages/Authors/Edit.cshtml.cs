using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Authors;


[Authorize]
public sealed class EditModel(IAuthorService authorService) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    
public sealed class InputModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var author = await authorService.GetByIdAsync(id, cancellationToken);
        if (author is null)
            return NotFound();

        Input = new InputModel { Id = author.Id, Name = author.Name };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await authorService.UpdateAsync(Input.Id, new UpdateAuthorDto(Input.Name), cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "NotFound")
                return NotFound();

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update author.");
            return Page();
        }

        TempData["StatusMessage"] = "Author updated.";
        return RedirectToPage("Index");
    }
}
