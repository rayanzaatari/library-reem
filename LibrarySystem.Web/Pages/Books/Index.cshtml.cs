using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.Pages.Books;


[Authorize]
public sealed class IndexModel(
    IBookService bookService,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository, IStringLocalizer<SharedResource> localizer) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? AuthorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public IReadOnlyList<BookDto> Books { get; private set; } = [];
    public SelectList AuthorOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");
    public SelectList CategoryOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Books = await bookService.GetAllAsync(Search, CategoryId, AuthorId, cancellationToken);
        await LoadFiltersAsync(cancellationToken);
    }

    private async Task LoadFiltersAsync(CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetAllAsync(cancellationToken);
        var categories = await categoryRepository.GetAllAsync(cancellationToken);

        AuthorOptions = new SelectList(authors.OrderBy(a => a.Name).Select(a => new { a.Id, Name = LocalizeBookFilterLabel(a.Name, false) }), "Id", "Name", AuthorId);
        CategoryOptions = new SelectList(categories.OrderBy(c => c.Name).Select(c => new { c.Id, Name = LocalizeBookFilterLabel(c.Name, true) }), "Id", "Name", CategoryId);
    }

    [BindProperty]
    public int AdjustBookId { get; set; }

    [BindProperty]
    public int QuantityDelta { get; set; }

    [BindProperty]
    public string StockReason { get; set; } = string.Empty;

    [TempData]
    public string? ErrorMessage { get; set; }

    public int? SelectedBookId { get; private set; }
    public IReadOnlyList<StockMovementDto> StockMovements { get; private set; } = [];

    public async Task<IActionResult> OnPostAdjustStockAsync(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.Identity?.Name
            ?? "system";

        var result = await bookService.AdjustStockAsync(
            AdjustBookId,
            QuantityDelta,
            StockReason,
            userId,
            cancellationToken);

        if (!result.Succeeded)
            ErrorMessage = localizer["Books_StockAdjustFailed"].Value;
        else
            StatusMessage = "Stock updated.";

        return RedirectToPage(new { Search, AuthorId, CategoryId, bookId = AdjustBookId });
    }

    public async Task OnGetMovementsAsync(int bookId, CancellationToken cancellationToken)
    {
        SelectedBookId = bookId;
        StockMovements = await bookService.GetStockMovementsAsync(bookId, cancellationToken);
        await OnGetAsync(cancellationToken);
    }

    private static string LocalizeBookFilterLabel(string? text, bool isCategory)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
        var isFrench = string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase);

        if (!isArabic && !isFrench) return text;

        var key = text.Trim().ToLowerInvariant();
        if (isCategory)
        {
            if (isFrench)
            {
                return key switch
                {
                    "fiction" => "Roman",
                    "non-fiction" or "nonfiction" => "Documentaires",
                    "technology" => "Technologie",
                    _ => text
                };
            }

            return key switch
            {
                "fiction" => "\u062e\u064a\u0627\u0644",
                "non-fiction" or "nonfiction" => "\u063a\u064a\u0631 \u062e\u064a\u0627\u0644\u064a",
                "technology" => "\u062a\u0643\u0646\u0648\u0644\u0648\u062c\u064a\u0627",
                _ => text
            };
        }

        if (!isArabic) return text;

        return key switch
        {
            "george orwell" => "\u062c\u0648\u0631\u062c \u0623\u0648\u0631\u0648\u064a\u0644",
            "jane austen" => "\u062c\u064a\u0646 \u0623\u0648\u0633\u062a\u0646",
            "sarah maclean" => "\u0633\u0627\u0631\u0627 \u0645\u0627\u0643\u0644\u064a\u0646",
            _ => text
        };
    }sing LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.Pages.Books;


[Authorize]
public sealed class IndexModel(
    IBookService bookService,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository, IStringLocalizer<SharedResource> localizer) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? AuthorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public IReadOnlyList<BookDto> Books { get; private set; } = [];
    public SelectList AuthorOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");
    public SelectList CategoryOptions { get; private set; } = new(Array.Empty<object>(), "Id", "Name");

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Books = await bookService.GetAllAsync(Search, CategoryId, AuthorId, cancellationToken);
        await LoadFiltersAsync(cancellationToken);
    }

    private async Task LoadFiltersAsync(CancellationToken cancellationToken)
    {
        var authors = await authorRepository.GetAllAsync(cancellationToken);
        var categories = await categoryRepository.GetAllAsync(cancellationToken);

        AuthorOptions = new SelectList(authors.OrderBy(a => a.Name).Select(a => new { a.Id, Name = LocalizeBookFilterLabel(a.Name, false) }), "Id", "Name", AuthorId);
        CategoryOptions = new SelectList(categories.OrderBy(c => c.Name).Select(c => new { c.Id, Name = LocalizeBookFilterLabel(c.Name, true) }), "Id", "Name", CategoryId);
    }

    [BindProperty]
    public int AdjustBookId { get; set; }

    [BindProperty]
    public int QuantityDelta { get; set; }

    [BindProperty]
    public string StockReason { get; set; } = string.Empty;

    [TempData]
    public string? ErrorMessage { get; set; }

    public int? SelectedBookId { get; private set; }
    public IReadOnlyList<StockMovementDto> StockMovements { get; private set; } = [];

    public async Task<IActionResult> OnPostAdjustStockAsync(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.Identity?.Name
            ?? "system";

        var result = await bookService.AdjustStockAsync(
            AdjustBookId,
            QuantityDelta,
            StockReason,
            userId,
            cancellationToken);

        if (!result.Succeeded)
            ErrorMessage = localizer["Books_StockAdjustFailed"].Value;
        else
            StatusMessage = "Stock updated.";

        return RedirectToPage(new { Search, AuthorId, CategoryId, bookId = AdjustBookId });
    }

    public async Task OnGetMovementsAsync(int bookId, CancellationToken cancellationToken)
    {
        SelectedBookId = bookId;
        StockMovements = await bookService.GetStockMovementsAsync(bookId, cancellationToken);
        await OnGetAsync(cancellationToken);
    }

    private static string LocalizeBookFilterLabel(string? text, bool isCategory)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
        var isFrench = string.Equals(lang, "fr", StringComparison.OrdinalIgnoreCase);

        if (!isArabic && !isFrench) return text;

        var key = text.Trim().ToLowerInvariant();
        if (isCategory)
        {
            if (isFrench)
            {
                return key switch
                {
                    "fiction" => "Roman",
                    "non-fiction" or "nonfiction" => "Documentaires",
                    "technology" => "Technologie",
                    _ => text
                };
            }

            return key switch
            {
                "fiction" => "\u062e\u064a\u0627\u0644",
                "non-fiction" or "nonfiction" => "\u063a\u064a\u0631 \u062e\u064a\u0627\u0644\u064a",
                "technology" => "\u062a\u0643\u0646\u0648\u0644\u0648\u062c\u064a\u0627",
                _ => text
            };
        }

        if (!isArabic) return text;

        return key switch
        {
            "george orwell" => "\u062c\u0648\u0631\u062c \u0623\u0648\u0631\u0648\u064a\u0644",
            "jane austen" => "\u062c\u064a\u0646 \u0623\u0648\u0633\u062a\u0646",
            "sarah maclean" => "\u0633\u0627\u0631\u0627 \u0645\u0627\u0643\u0644\u064a\u0646",
            _ => text
        };
    }
