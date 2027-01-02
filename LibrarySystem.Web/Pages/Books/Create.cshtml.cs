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
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(SharedResource), ErrorMessageResourceName = "Book_Isbn_Required"), StringLength(32)]
        [Display(Name = "ISBN")]
        public string Isbn { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(SharedResource), ErrorMessageResourceName = "Book_Author_Required"), Display(Name = "Author")]
        public int AuthorId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedResource), ErrorMessageResourceName = "Book_Category_Required"), Display(Name = "Category")]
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
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var key = text.Trim().ToLowerInvariant();

        if (string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase))
        {
            if (isCategory)
            {
                return key switch
                {
                    "fiction" => "Roman",
                    "non-fiction" or "nonfiction" => "Documentaires",
                    "technology" => "Technologie",
                            _ => text
                };
            }

            return text;
        }

        if (!string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase))
            return text;

        if (isCategory)
        {
            return key switch
            {
                "fiction" => "\u062e\u064a\u0627\u0644",
                "non-fiction" or "nonfiction" => "\u063a\u064a\u0631 \u062e\u064a\u0627\u0644\u064a",
                "technology" => "\u062a\u0643\u0646\u0648\u0644\u0648\u062c\u064a\u0627",
                    _ => text
            };
        }
        return key switch
        {
            "george orwell" => "\u062c\u0648\u0631\u062c \u0623\u0648\u0631\u0648\u064a\u0644",
            "jane austen" => "\u062c\u064a\u0646 \u0623\u0648\u0633\u062a\u0646",
            "sarah maclean" => "\u0633\u0627\u0631\u0627 \u0645\u0627\u0643\u0644\u064a\u0646",
            _ => text
        };
    }


}
