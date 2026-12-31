using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanReturnTests
{
    [Fact]
    public void Return_SetsReturnedAtUtc_AndSecondReturnThrowsDomainException()
    {
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var returnedAt = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(bookId: 1, borrowerId: "user-1", nowUtc: borrowedAt, loanDays: 14);

        loan.Return(returnedAt);
        Assert.Equal(returnedAt, loan.ReturnedAtUtc);

        var ex = Assert.Throws<DomainException>(() => loan.Return(returnedAt.AddHours(1)));
        Assert.Equal("Loan_AlreadyReturned", ex.Code);
    }
}
