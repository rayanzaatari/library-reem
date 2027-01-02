using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class BookRepository(LibraryDbContext dbContext) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> GetAllAsync(
        string? search = null,
        int? categoryId = null,
        int? authorId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(b => b.Title.Contains(term) || b.Isbn.Contains(term));
        }

        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        if (authorId.HasValue)
            query = query.Where(b => b.AuthorId == authorId.Value);

        return await query
            .OrderBy(b => b.Title)
            .ToListAsync(cancellationToken);
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null, CancellationToken cancellationToken = default)
    {
        var normalized = isbn.Trim();
        return dbContext.Books.AnyAsync(
            b => b.Isbn == normalized && (!excludeBookId.HasValue || b.Id != excludeBookId.Value),
            cancellationToken);
    }

    public Task<bool> AuthorExistsAsync(int authorId, CancellationToken cancellationToken = default) =>
        dbContext.Authors.AnyAsync(a => a.Id == authorId, cancellationToken);

    public Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken);

    public Task<bool> HasActiveLoansAsync(int bookId, CancellationToken cancellationToken = default) =>
        dbContext.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnedAtUtc == null, cancellationToken);

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default) =>
        await dbContext.Books.AddAsync(book, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public Task<bool> HasAnyLoansAsync(int bookId, CancellationToken cancellationToken = default) =>
        dbContext.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnedAtUtc == null, cancellationToken);

    public Task<bool> AuthorHasBooksAsync(int authorId, CancellationToken cancellationToken = default) =>
        dbContext.Books.AnyAsync(b => b.AuthorId == authorId, cancellationToken);

    public Task RemoveAsync(Book book, CancellationToken cancellationToken = default)
    {
        dbContext.Books.Remove(book);
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}

