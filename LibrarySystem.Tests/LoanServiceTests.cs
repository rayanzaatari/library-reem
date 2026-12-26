using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanServiceTests
{
    private static LoanService CreateService(
        LibrarySystem.Infrastructure.LibraryDbContext db,
        FixedTimeProvider clock) =>
        new(db, clock, NullLogger<LoanService>.Instance);

    [Fact]
    public async Task IssueAsync_BookNotFound_Fails()
    {
        await using var db = DbContextFactory.Create();
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 12, 26, 10, 0, 0, TimeSpan.Zero));
        var service = CreateService(db, clock);

        var result = await service.IssueAsync(new(BookId: 999, BorrowerId: "user-1", LoanDays: 14));

        Assert.False(result.Succeeded);
        Assert.Equal("Book_NotFound", result.ErrorCode);
    }

    [Fact]
    public async Task IssueAsync_NoAvailableCopies_Fails()
    {
        await using var db = DbContextFactory.Create();
        var book = new Book("9780132350884", "Clean Code", authorId: 1, categoryId: 1, initialCopies: 0);
        db.Books.Add(book);
        await db.SaveChangesAsync();

        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 12, 26, 10, 0, 0, TimeSpan.Zero));
        var service = CreateService(db, clock);

        var result = await service.IssueAsync(new(book.Id, "user-1", 14));

        Assert.False(result.Succeeded);
        Assert.Equal("Loan_NoCopiesAvailable", result.ErrorCode);
    }

    [Fact]
    public async Task IssueAsync_Success_DecrementsStockAndCreatesLoan()
    {
        await using var db = DbContextFactory.Create();
        var book = new Book("9780321125217", "DDD", authorId: 1, categoryId: 1, initialCopies: 2);
        db.Books.Add(book);
        await db.SaveChangesAsync();

        var now = new DateTimeOffset(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);
        var clock = new FixedTimeProvider(now);
        var service = CreateService(db, clock);

        var result = await service.IssueAsync(new(book.Id, "user-1", 14));

        Assert.True(result.Succeeded);
        var updatedBook = await db.Books.FindAsync(book.Id);
        Assert.Equal(1, updatedBook!.AvailableCopies);
    }

    [Fact]
    public async Task IssueAsync_ThreeActiveLoans_BlocksFourthLoan()
    {
        await using var db = DbContextFactory.Create();
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        for (var i = 1; i <= 3; i++)
        {
            var b = new Book($"978000000000{i}", $"Book {i}", authorId: 1, categoryId: 1, initialCopies: 1);
            db.Books.Add(b);
            await db.SaveChangesAsync();
            db.Loans.Add(new Loan(b.Id, "user-1", borrowedAt, 14));
        }

        var fourthBook = new Book("9780000000004", "Book 4", authorId: 1, categoryId: 1, initialCopies: 1);
        db.Books.Add(fourthBook);
        await db.SaveChangesAsync();

        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero));
        var service = CreateService(db, clock);

        var result = await service.IssueAsync(new(fourthBook.Id, "user-1", 14));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task ReturnAsync_ActiveLoan_SetsReturnedAtAndRestoresStock()
    {
        await using var db = DbContextFactory.Create();
        var book = new Book("9780134494166", "Clean Architecture", authorId: 1, categoryId: 1, initialCopies: 1);
        db.Books.Add(book);
        await db.SaveChangesAsync();

        var loan = new Loan(book.Id, "user-1", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), 14);
        db.Loans.Add(loan);
        await db.SaveChangesAsync();

        var returnTime = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero);
        var clock = new FixedTimeProvider(returnTime);
        var service = CreateService(db, clock);

        var result = await service.ReturnAsync(new(loan.Id));

        Assert.True(result.Succeeded);
        var updatedLoan = await db.Loans.FindAsync(loan.Id);
        Assert.Equal(returnTime.UtcDateTime, updatedLoan!.ReturnedAtUtc);
    }
}
