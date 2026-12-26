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

    public LoanService(LibraryDbContext db)
    {
        _db = db;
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

        var nowUtc = DateTime.UtcNow;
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
}
