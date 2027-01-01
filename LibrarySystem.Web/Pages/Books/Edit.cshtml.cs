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
public sealed class EditModel(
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
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(32)]
        [Display(Name = "ISBN", ResourceType = typeof(SharedResource))]
        public string Isbn { get; set; } = string.Empty;

        [Required, Display(Name = "Author")]
        public int AuthorId { get; set; }

        [Required, Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(0, 100000), Display(Name = "Total Copies")]
        public int TotalCopies { get; set; }

        public byte[] RowVersion { get; set; } = [];
    }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var book = await bookService.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return NotFound();

        Input = new InputModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            AuthorId = book.AuthorId,
            CategoryId = book.CategoryId,
            TotalCopies = book.TotalCopies,
            RowVersion = book.RowVersion
        };

        await LoadDropdownsAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(cancellationToken);
            return Page();
        }

        var dto = new UpdateBookDto(
            Input.Title,
            Input.Isbn,
            Input.AuthorId,
            Input.CategoryId,
            Input.TotalCopies,
            Input.RowVersion);

        var result = await bookService.UpdateAsync(Input.Id, dto, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? localizer["Book_UpdateFailed"].Value);
            await LoadDropdownsAsync(cancellationToken);
            return Page();
        }

        StatusMessage = "Book updated.";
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
        var isArabic = string.Equals(
            System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
            "ar",
            StringComparison.OrdinalIgnoreCase);
        if (!isArabic) return text;

        var key = text.Trim().ToLowerInvariant();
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

