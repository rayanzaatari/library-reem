using LibrarySystem.Application.Interfaces;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Services;

public class BorrowerLoanQueryService : IBorrowerLoanQueryService
{
    private readonly LibraryDbContext _db;

    public BorrowerLoanQueryService(LibraryDbContext db) => _db = db;

    public async Task<IReadOnlyList<BorrowerLoanItemDto>> GetLoansForBorrowerAsync(
        string borrowerId,
        DateTime nowUtc,
        CancellationToken ct = default)
    {
        return await _db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.ReturnedAtUtc == null)
            .ThenBy(l => l.DueAtUtc)
            .Select(l => new BorrowerLoanItemDto(
                l.Id,
                l.BookId,
                l.Book != null ? l.Book.Title : string.Empty,
                l.BorrowedAtUtc,
                l.DueAtUtc,
                l.ReturnedAtUtc,
                l.ReturnedAtUtc == null && l.DueAtUtc < nowUtc))
            .ToListAsync(ct);
    }
}
