using LibrarySystem.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Web.Pages;

public class IndexModel : PageModel
{
    private readonly LibraryDbContext _db;

    public IndexModel(LibraryDbContext db)
    {
        _db = db;
    }

    public int BooksCount { get; private set; }
    public int AvailableCopiesCount { get; private set; }
    public int ActiveLoansCount { get; private set; }
    public int OverdueLoansCount { get; private set; }

    public async Task OnGetAsync(CancellationToken ct = default)
    {
        var nowUtc = DateTime.UtcNow;

        BooksCount = await _db.Books.CountAsync(ct);
        AvailableCopiesCount = await _db.Books.SumAsync(b => b.AvailableCopies, ct);

        var activeLoansQuery = _db.Loans.Where(l => l.ReturnedAtUtc == null);

        ActiveLoansCount = await activeLoansQuery.CountAsync(ct);
        OverdueLoansCount = await activeLoansQuery.CountAsync(l => l.DueAtUtc < nowUtc, ct);
    }
}
