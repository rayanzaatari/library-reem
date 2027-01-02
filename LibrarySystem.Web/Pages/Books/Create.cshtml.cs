using LibrarySystem.Web.Localization;
using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Pages.Books;


[Authorize]
public sealed class CreateModel(
    IBookService bookService,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository, IStringLocalizer<SharedResource> localizer) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public SelectList AuthorOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");
    public SelectList CategoryOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");

    [TempData]
    public string? StatusMessage { get; set; }

    
public sealed class InputModel
    {
        [LocalizedRequired("Book_Title_Required"), StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [LocalizedRequired("Book_Isbn_Required"), StringLength(32)]
        [Display(Name = "ISBN")]
        public string Isbn { get; set; } = string.Empty;

        [LocalizedRequired("Book_Author_Required"), Display(Name = "Author")]
        public int AuthorId { get; set; }

        [LocalizedRequired("Book_Category_Required"), Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(0, 100000), Display(Name = "Total Copies")]
        public int TotalCopies { get; set; } = 1;
    }

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadDropdownsAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(cancellationToken);
            return Page();
        }

        var dto = new CreateBookDto(
            Input.Title,
            Input.Isbn,
            Input.AuthorId,
            Input.CategoryId,
            Input.TotalCopies);

        var result = await bookService.CreateAsync(dto, cancellationToken);
        if (!result.Succeeded)
        {
            var errorMessage = result.ErrorMessage;
if (!string.IsNullOrWhiteSpace(errorMessage) &&
    errorMessage.Contains("ISBN", StringComparison.OrdinalIgnoreCase) &&
    errorMessage.Contains("exists", StringComparison.OrdinalIgnoreCase))
{
    errorMessage = localizer["Book_DuplicateIsbn"].Value;
}
ModelState.AddModelError(string.Empty, errorMessage ?? localizer["Book_CreateFailed"].Value);
            await LoadDropdownsAsync(cancellationToken);
            return Page();
        }

        StatusMessage = localizer["Book_AddedToCatalog"].Value;
        return RedirectToPage("Index");
    }

    private async Task LoadDropdownsAsync(CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetAllAsync(cancellationToken);
        var categories = await categoryRepository.GetAllAsync(cancellationToken);

        AuthorOptions = new SelectList(authors.OrderBy(a => a.Name).Select(a => new { a.Id, Name = LocalizeBookFilterLabel(a.Name, false) }), "Id", "Name", Input.AuthorId);
        CategoryOptions = new SelectList(categories.OrderBy(c => c.Name).Select(c => new { c.Id, Name = LocalizeBookFilterLabel(c.Name, true) }), "Id", "Name", Input.CategoryId);
    }

    private static string LocalizeBookFilterLabel(string? text, bool isCategory)
    {
        return CatalogLocalization.Localize(text, isCategory);
    }
}