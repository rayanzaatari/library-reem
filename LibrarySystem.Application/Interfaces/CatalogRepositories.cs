using LibrarySystem.Application.DTOs;
namespace LibrarySystem.Application.Interfaces;

public interface IAuthorRepository
{
Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default);
Task<AuthorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
Task<int> AddAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default);
Task UpdateAsync(int id, UpdateAuthorDto dto, CancellationToken cancellationToken = default);
Task DeleteAsync(int id, CancellationToken cancellationToken = default);
Task<bool> HasBooksAsync(int id, CancellationToken cancellationToken = default);
}

public interface ICategoryRepository
{
Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
Task<int> AddAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
Task UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default);
Task DeleteAsync(int id, CancellationToken cancellationToken = default);
Task<bool> HasBooksAsync(int id, CancellationToken cancellationToken = default);
}

