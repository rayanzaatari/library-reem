using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Books;

[Authorize]
public sealed class DeleteModel(
    IBookService bookService,
    IStringLocalizer<SharedResource> localizer) : PageModel
{
    public BookDto? Book { get; private set; }

    [BindProperty]
    public int Id { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        Book = await bookService.GetByIdAsync(id, cancellationToken);
        if (Book is null)
        {
            return NotFound();
        }

        Id = Book.Id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || Id <= 0)
        {
            StatusMessage = localizer["Book_DeleteFailed"].Value;
            return RedirectToPage("Index");
        }

        var result = await bookService.DeleteAsync(Id, cancellationToken);
        if (!result.Succeeded)
        {
            Book = await bookService.GetByIdAsync(Id, cancellationToken);
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? localizer["Book_DeleteFailed"].Value);
            return Page();
        }

        StatusMessage = localizer["Book_Deleted"].Value;
        return RedirectToPage("Index");
    }
}