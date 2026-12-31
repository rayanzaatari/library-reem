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

        [Required, StringLength(32)]
        [Display(Name = "ISBN", ResourceType = typeof(SharedResource))]
        public string Isbn { get; set; } = string.Empty;

        [Required, Display(Name = "Author")]
        public int AuthorId { get; set; }

        [Required, Display(Name = "Category")]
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
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? localizer["Book_CreateFailed"].Value);
            await LoadDropdownsAsync(cancellationToken);
            return Page();
        }

        StatusMessage = "Book added to catalog.";
        return RedirectToPage("Index");
    }

    private async Task LoadDropdownsAsync(CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetAllAsync(cancellationToken);
        var categories = await categoryRepository.GetAllAsync(cancellationToken);

        AuthorOptions = new SelectList(authors.OrderBy(a => a.Name), "Id", "Name", Input.AuthorId);
        CategoryOptions = new SelectList(categories.OrderBy(c => c.Name), "Id", "Name", Input.CategoryId);
    }
}

