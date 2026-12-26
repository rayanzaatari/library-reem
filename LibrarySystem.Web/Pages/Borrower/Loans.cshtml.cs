using LibrarySystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibrarySystem.Web.Pages.Borrower;

[Authorize]
public class LoansModel : PageModel
{
    private readonly IBorrowerLoanQueryService _borrowerLoans;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly TimeProvider _timeProvider;

    public LoansModel(
        IBorrowerLoanQueryService borrowerLoans,
        UserManager<IdentityUser> userManager,
        TimeProvider timeProvider)
    {
        _borrowerLoans = borrowerLoans;
        _userManager = userManager;
        _timeProvider = timeProvider;
    }

    public IReadOnlyList<BorrowerLoanItemDto> CurrentLoans { get; private set; } = [];
    public IReadOnlyList<BorrowerLoanItemDto> PastLoans { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrWhiteSpace(userId))
            return Challenge();

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var loans = await _borrowerLoans.GetLoansForBorrowerAsync(userId, nowUtc, ct);

        CurrentLoans = loans.Where(l => l.ReturnedAtUtc is null).ToList();
        PastLoans = loans.Where(l => l.ReturnedAtUtc is not null).ToList();

        return Page();
    }
}
