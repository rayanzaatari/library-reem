using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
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

using LibrarySystem.Web;

namespace LibrarySystem.Web.Pages.Loans;


[Authorize]
public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;
    private readonly ILoanService _loanService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IndexModel(
        LibraryDbContext db,
        ILoanService loanService,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer)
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
    public List<ActiveLoanRow> ActiveLoans { get; private set; } = [];
    public IReadOnlyList<OverdueLoanDto> OverdueLoans { get; private set; } = [];
    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 10;

    public int OverdueTotalCount { get; private set; }
    public int OverdueTotalPages { get; private set; } = 1;
    public int ActiveTotalCount { get; private set; }
    public int ActiveTotalPages { get; private set; } = 1;
    public bool HasNextOverdue => PageNumber < OverdueTotalPages;
    public bool HasNextActive => PageNumber < ActiveTotalPages;

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        await LoadPageDataAsync(ct);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid || BookId is null)
        {
            await LoadPageDataAsync(ct);
            return Page();
        }

        var result = await _loanService.IssueAsync(
            new IssueLoanRequest(BookId.Value, BorrowerId),
            ct);

        if (!result.Succeeded)
        {
            AddLocalizedError(result);
            await LoadPageDataAsync(ct);
            return Page();
        }

        StatusMessage = _localizer["Loan_IssuedSuccess"].Value;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReturnAsync(int loanId, CancellationToken ct)
    {
        var result = await _loanService.ReturnAsync(new ReturnLoanRequest(loanId), ct);

        if (!result.Succeeded)
        {
            AddLocalizedError(result);
            await LoadPageDataAsync(ct);
            return Page();
        }

        StatusMessage = _localizer["Loan_ReturnedSuccess"].Value;
        return RedirectToPage();
    }

    private void AddLocalizedError(LoanOperationResult result)
    {
        var message = !string.IsNullOrWhiteSpace(result.ErrorCode)
            ? _localizer[result.ErrorCode].Value
            : result.ErrorMessage ?? "Operation failed.";

        ModelState.AddModelError(string.Empty, message);
    }

    private async Task LoadPageDataAsync(CancellationToken ct)
    {
        Books = await _db.Books
            .OrderBy(b => b.Title)
            .Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = LocalizeBookOptionText(b.Title, b.AvailableCopies)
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

        var borrowerLookup = Borrowers.ToDictionary(b => b.Value, b => b.Text);

        ActiveLoans = await _db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.ReturnedAtUtc == null)
            .OrderBy(l => l.DueAtUtc)
            .Select(l => new ActiveLoanRow(
                l.Id,
                l.Book != null ? l.Book.Title : string.Empty,
                borrowerLookup.ContainsKey(l.BorrowerId) ? borrowerLookup[l.BorrowerId] : l.BorrowerId,
                l.BorrowedAtUtc,
                l.DueAtUtc))
            .ToListAsync(ct);

        var overdue = await _loanService.GetOverdueAsync(ct);
        OverdueLoans = overdue
            .Select(o => o with
            {
                BorrowerId = borrowerLookup.ContainsKey(o.BorrowerId) ? borrowerLookup[o.BorrowerId] : o.BorrowerId
            })
            .ToList();
    }

    public record ActiveLoanRow(
        int LoanId,
        string BookTitle,
        string BorrowerLabel,
        DateTime BorrowedAtUtc,
        DateTime DueAtUtc);

    private static string LocalizeBookOptionText(string? title, int availableCopies)
    {
        var rawTitle = title ?? string.Empty;
        var isArabic = string.Equals(
            System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
            "ar",
            StringComparison.OrdinalIgnoreCase);

        if (!isArabic)
        {
            return $"{rawTitle} ({availableCopies} available)";
        }

        var localizedTitle = rawTitle.Trim().ToLowerInvariant() switch
        {
            "stars" => "\u0627\u0644\u0646\u062c\u0648\u0645",
            "reem-updated" => "\u0631\u064a\u0645 - \u0645\u062d\u062f\u062b",
            "reem" => "\u0631\u064a\u0645",
            "reem-stale" => "\u0631\u064a\u0645 - \u0642\u062f\u064a\u0645",
            "janea" => "\u062c\u0627\u0646\u064a\u0627",
            _ => rawTitle
        };

        var digits = availableCopies.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var chars = digits.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] is >= '0' and <= '9')
            {
                chars[i] = (char)('\u0660' + (chars[i] - '0'));
            }
        }
        var arabicDigits = new string(chars);

        return $"{localizedTitle} ({arabicDigits} \u0645\u062a\u0627\u062d)";
    }
}



