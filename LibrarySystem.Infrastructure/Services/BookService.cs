using LibrarySystem.Domain.Common;
using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Services;

public sealed class BookService(IBookRepository repository, LibraryDbContext dbContext) : IBookService
{
    public async Task<IReadOnlyList<BookDto>> GetAllAsync(
        string? search = null,
        int? categoryId = null,
        int? authorId = null,
        CancellationToken cancellationToken = default)
    {
        var books = await repository.GetAllAsync(search, categoryId, authorId, cancellationToken);
        return books.Select(MapToDto).ToList();
    }

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        return book is null ? null : MapToDto(book);
    }

    public async Task<OperationResult> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.TotalCopies < 0)
            return OperationResult.Conflict("Total copies cannot be negative.");

        if (!await repository.AuthorExistsAsync(dto.AuthorId, cancellationToken))
            return OperationResult.NotFound("Author not found.");

        if (!await repository.CategoryExistsAsync(dto.CategoryId, cancellationToken))
            return OperationResult.NotFound("Category not found.");

        if (await repository.IsbnExistsAsync(dto.Isbn, cancellationToken: cancellationToken))
            return OperationResult.Conflict("A book with this ISBN already exists.");

        try
        {
            var book = new Book(dto.Isbn, dto.Title, dto.AuthorId, dto.CategoryId, dto.TotalCopies);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Set<Book>().Add(book);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (dto.TotalCopies > 0)
        {
            var movement = new StockMovement(
                book.Id,
                dto.TotalCopies,
                "Initial stock",
                "system",
                DateTime.UtcNow);
            dbContext.Set<StockMovement>().Add(movement);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return OperationResult.Ok();
        }
        catch (DomainException ex)
        {
            return OperationResult.Conflict(ex.Message);
        }
        catch (DbUpdateException)
        {
            return OperationResult.Conflict("Unable to save book due to a database constraint (possibly duplicate ISBN).");
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateBookDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.TotalCopies < 0)
            return OperationResult.Conflict("Total copies cannot be negative.");

        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return OperationResult.NotFound("Book not found.");

        if (!await repository.AuthorExistsAsync(dto.AuthorId, cancellationToken))
            return OperationResult.NotFound("Author not found.");

        if (!await repository.CategoryExistsAsync(dto.CategoryId, cancellationToken))
            return OperationResult.NotFound("Category not found.");

        if (await repository.IsbnExistsAsync(dto.Isbn, id, cancellationToken))
            return OperationResult.Conflict("A book with this ISBN already exists.");

        var checkedOutCopies = book.TotalCopies - book.AvailableCopies;
        if (dto.TotalCopies < checkedOutCopies)
            return OperationResult.Conflict("Total copies cannot be less than currently loaned copies.");

        var entry = dbContext.Entry(book);
        if (dto.RowVersion is null || dto.RowVersion.Length == 0)
            return OperationResult.Conflict("Missing concurrency token. Please reload and try again.");

        entry.Property(nameof(Book.RowVersion)).OriginalValue = dto.RowVersion;

        entry.Property(nameof(Book.Title)).CurrentValue = dto.Title.Trim();
        entry.Property(nameof(Book.Isbn)).CurrentValue = dto.Isbn.Trim();
        entry.Property(nameof(Book.AuthorId)).CurrentValue = dto.AuthorId;
        entry.Property(nameof(Book.CategoryId)).CurrentValue = dto.CategoryId;
        entry.Property(nameof(Book.TotalCopies)).CurrentValue = dto.TotalCopies;
        entry.Property(nameof(Book.AvailableCopies)).CurrentValue = dto.TotalCopies - checkedOutCopies;

        try
        {
            await repository.SaveChangesAsync(cancellationToken);
            return OperationResult.Ok();
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Conflict("This book was modified by another user. Please reload and try again.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Conflict("Unable to update book due to a database constraint (possibly duplicate ISBN).");
        }
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return OperationResult.NotFound("Book not found.");

        if (await repository.HasAnyLoansAsync(id, cancellationToken))
                return OperationResult.Conflict("Cannot delete a book because it has loan records.");

        try
        {
            await repository.RemoveAsync(book, cancellationToken);
            return OperationResult.Ok();
        }
        catch (DbUpdateException)
        {
            return OperationResult.Conflict("Cannot delete this book because it is referenced by existing records.");
        }
    }

    private static BookDto MapToDto(Book book) => new(
        book.Id,
        book.Title,
        book.Isbn,
        book.AuthorId,
        book.Author?.FullName ?? string.Empty,
        book.CategoryId,
        book.Category?.Name ?? string.Empty,
        book.TotalCopies,
        book.AvailableCopies,
        book.RowVersion);

    public async Task<OperationResult> AdjustStockAsync(
        int bookId,
        int quantityDelta,
        string reason,
        string createdByUserId,
        CancellationToken cancellationToken = default)
    {
        if (quantityDelta == 0)
            return OperationResult.Conflict("Quantity delta cannot be zero.");

        if (string.IsNullOrWhiteSpace(reason))
            return OperationResult.Conflict("Reason is required.");

        var book = await repository.GetByIdAsync(bookId, cancellationToken);
        if (book is null)
            return OperationResult.NotFound("Book not found.");

        try
        {
            if (quantityDelta > 0)
                book.AddCopies(quantityDelta);
            else
                book.RemoveCopies(Math.Abs(quantityDelta));

            var movement = new StockMovement(
                bookId,
                quantityDelta,
                reason.Trim(),
                string.IsNullOrWhiteSpace(createdByUserId) ? "system" : createdByUserId.Trim(),
                DateTime.UtcNow);

            dbContext.Set<StockMovement>().Add(movement);
            await repository.SaveChangesAsync(cancellationToken);

            return OperationResult.Ok();
        }
        catch (DomainException ex)
        {
            return OperationResult.Conflict(ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Conflict("Stock was modified by another operation. Please reload and try again.");
        }
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetStockMovementsAsync(
        int bookId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Set<StockMovement>()
            .AsNoTracking()
            .Where(m => m.BookId == bookId)
            .OrderByDescending(m => m.CreatedAtUtc)
            .Select(m => new StockMovementDto(
                m.Id,
                m.BookId,
                m.Quantity,
                m.Reason,
                m.CreatedByUserId,
                m.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}