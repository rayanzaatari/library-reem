using LibrarySystem.Domain.Entities;
using LibrarySystem.Application.DTOs;

namespace LibrarySystem.Application.Interfaces;

public sealed record BookDto(
    int Id,
    string Title,
    string Isbn,
    int AuthorId,
    string AuthorName,
    int CategoryId,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies,
    byte[] RowVersion);

public sealed record CreateBookDto(
    string Title,
    string Isbn,
    int AuthorId,
    int CategoryId,
    int TotalCopies);

public sealed record UpdateBookDto(
    string Title,
    string Isbn,
    int AuthorId,
    int CategoryId,
    int TotalCopies,
    byte[] RowVersion);

public sealed record StockMovementDto(
    int Id,
    int BookId,
    int Quantity,
    string Reason,
    string CreatedByUserId,
    DateTime CreatedAtUtc);
public interface IBookService
{
    Task<IReadOnlyList<BookDto>> GetAllAsync(string? search = null, int? categoryId = null, int? authorId = null, CancellationToken cancellationToken = default);
    Task<BookDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OperationResult> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult> UpdateAsync(int id, UpdateBookDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<OperationResult> AdjustStockAsync(int bookId, int quantityDelta, string reason, string createdByUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockMovementDto>> GetStockMovementsAsync(int bookId, CancellationToken cancellationToken = default);
}

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(string? search = null, int? categoryId = null, int? authorId = null, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null, CancellationToken cancellationToken = default);
    Task<bool> AuthorExistsAsync(int authorId, CancellationToken cancellationToken = default);
    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveLoansAsync(int bookId, CancellationToken cancellationToken = default);
    Task<bool> HasAnyLoansAsync(int bookId, CancellationToken cancellationToken = default);
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task RemoveAsync(Book book, CancellationToken cancellationToken = default);
}

