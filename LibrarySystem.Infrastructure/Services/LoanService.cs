using Microsoft.Extensions.Logging;
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Services;

public class LoanService : ILoanService
{
    private const int MaxActiveLoansPerBorrower = 3;
    private readonly LibraryDbContext _db;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<LoanService> _logger;

    public LoanService(LibraryDbContext db, TimeProvider timeProvider, ILogger<LoanService> logger)
    {
        _db = db;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<LoanOperationResult> IssueAsync(IssueLoanRequest request, CancellationToken ct = default)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == request.BookId, ct);
        if (book is null)
            return new LoanOperationResult(false, "Book_NotFound", "Book was not found.");

        if (book.AvailableCopies <= 0)
            return new LoanOperationResult(false, "Loan_NoCopiesAvailable", "No copies are available for loan.");

        var activeLoans = await _db.Loans
            .Where(l => l.BorrowerId == request.BorrowerId && l.ReturnedAtUtc == null)
            .ToListAsync(ct);

        if (activeLoans.Count >= MaxActiveLoansPerBorrower)
            return new LoanOperationResult(false, "Loan_MaxActiveReached", "Borrower already has 3 active loans.");

        if (activeLoans.Any(l => l.BookId == request.BookId))
            return new LoanOperationResult(false, "Loan_DuplicateBook", "Borrower already has an active loan for this book.");

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var loan = new Loan(book.Id, request.BorrowerId, nowUtc, request.LoanDays);

        try
        {
            book.RemoveCopies(1);
        }
        catch (DomainException ex)
        {
            return new LoanOperationResult(false, ex.Code, ex.Message);
        }

        _db.Loans.Add(loan);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new LoanOperationResult(false, "Concurrency_Conflict", "Stock changed while issuing the loan. Please retry.");
        }

        return new LoanOperationResult(true, LoanId: loan.Id);
    }

    public async Task<LoanOperationResult> ReturnAsync(ReturnLoanRequest request, CancellationToken ct = default)
    {
        var loan = await _db.Loans
            .Include(l => l.Book)
            .FirstOrDefaultAsync(l => l.Id == request.LoanId, ct);

        if (loan is null)
            return new LoanOperationResult(false, "Loan_NotFound", "Loan was not found.");

        if (loan.ReturnedAtUtc is not null)
            return new LoanOperationResult(false, "Loan_AlreadyReturned", "This loan has already been returned.");

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
        loan.Return(nowUtc);

        if (loan.Book is not null)
            loan.Book.AddCopies(1);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while returning loan {LoanId} for book {BookId}.", loan.Id, loan.BookId);
            return new LoanOperationResult(false, "Concurrency_Conflict", "Stock changed while returning the loan. Please retry.");
        }

        return new LoanOperationResult(true, LoanId: loan.Id);
    }

    public async Task<IReadOnlyList<OverdueLoanDto>> GetOverdueAsync(CancellationToken ct = default)
    {
        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        return await _db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.ReturnedAtUtc == null && l.DueAtUtc < nowUtc)
            .OrderBy(l => l.DueAtUtc)
            .Select(l => new OverdueLoanDto(
                l.Id,
                l.BookId,
                l.Book != null ? l.Book.Title : string.Empty,
                l.BorrowerId,
                l.BorrowedAtUtc,
                l.DueAtUtc,
                EF.Functions.DateDiffDay(l.DueAtUtc, nowUtc)))
            .ToListAsync(ct);
    }
}

