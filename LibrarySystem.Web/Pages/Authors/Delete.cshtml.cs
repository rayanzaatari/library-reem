using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Authors;


[Authorize]
public sealed class DeleteModel(IAuthorService authorService) : PageModel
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
        var result = await authorService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "NotFound")
                return NotFound();

            TempData["ErrorMessage"] = result.ErrorMessage ?? "Cannot delete author.";
            return RedirectToPage("Index");
        }

        TempData["StatusMessage"] = "Author deleted.";
        return RedirectToPage("Index");
    }
}
