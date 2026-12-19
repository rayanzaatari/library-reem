using LibrarySystem.Application.DTOs;
namespace LibrarySystem.Application.Interfaces;

public sealed record OperationResult(bool Succeeded, string? ErrorMessage = null, string? ErrorCode = null)
{
public static OperationResult Ok() => new(true);
public static OperationResult Conflict(string message) => new(false, message, "Conflict");
public static OperationResult NotFound(string message) => new(false, message, "NotFound");
}

public interface IAuthorService
{
Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default);
Task<AuthorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
Task<OperationResult> CreateAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default);
Task<OperationResult> UpdateAsync(int id, UpdateAuthorDto dto, CancellationToken cancellationToken = default);
Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ICategoryService
{
Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
Task<OperationResult> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
Task<OperationResult> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default);
Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

