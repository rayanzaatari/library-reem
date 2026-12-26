using LibrarySystem.Infrastructure;
using System.ComponentModel.DataAnnotations;
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Pages.Loans;

public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;
    private readonly ILoanService _loanService;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IStringLocalizer<IndexModel> _localizer;

    public IndexModel(
        LibraryDbContext db,
        ILoanService loanService,
        UserManager<IdentityUser> userManager,
        IStringLocalizer<IndexModel> localizer)
    {
        _db = db;
        _loanService = loanService;
        _userManager = userManager;
        _localizer = localizer;
    }

    [BindProperty]
    [Required]
    public string BorrowerId { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    public int? BookId { get; set; }

    public List<SelectListItem> Borrowers { get; private set; } = [];
    public List<SelectListItem> Books { get; private set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        await LoadSelectListsAsync(ct);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        await LoadSelectListsAsync(ct);

        if (!ModelState.IsValid || BookId is null)
            return Page();

        var result = await _loanService.IssueAsync(
            new IssueLoanRequest(BookId.Value, BorrowerId),
            ct);

        if (!result.Succeeded)
        {
            var localizedError = !string.IsNullOrWhiteSpace(result.ErrorCode)
                ? _localizer[result.ErrorCode].Value
                : result.ErrorMessage ?? "Could not issue loan.";

            ModelState.AddModelError(string.Empty, localizedError);
            return Page();
        }

        StatusMessage = _localizer["Loan_IssuedSuccess"].Value;
        return RedirectToPage();
    }

    private async Task LoadSelectListsAsync(CancellationToken ct)
    {
        Books = await _db.Books
            .OrderBy(b => b.Title)
            .Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = $"{b.Title} ({b.AvailableCopies} available)"
            })
            .ToListAsync(ct);

        Borrowers = await _userManager.Users
            .OrderBy(u => u.Email)
            .Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = u.Email ?? u.UserName ?? u.Id
            })
            .ToListAsync(ct);
    }
}

