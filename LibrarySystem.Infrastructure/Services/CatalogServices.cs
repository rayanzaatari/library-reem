using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;

namespace LibrarySystem.Infrastructure.Services;

public sealed class AuthorService(IAuthorRepository repository) : IAuthorService
{
public Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    => repository.GetAllAsync(cancellationToken);

public Task<AuthorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    => repository.GetByIdAsync(id, cancellationToken);

public async Task<OperationResult> CreateAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default)
{
    await repository.AddAsync(dto, cancellationToken);
    return OperationResult.Ok();
}

public async Task<OperationResult> UpdateAsync(int id, UpdateAuthorDto dto, CancellationToken cancellationToken = default)
{
    var existing = await repository.GetByIdAsync(id, cancellationToken);
    if (existing is null)
        return OperationResult.NotFound("Author not found.");

    await repository.UpdateAsync(id, dto, cancellationToken);
    return OperationResult.Ok();
}

public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
{
    var existing = await repository.GetByIdAsync(id, cancellationToken);
    if (existing is null)
        return OperationResult.NotFound("Author not found.");

    if (await repository.HasBooksAsync(id, cancellationToken))
        return OperationResult.Conflict(Localizer["Authors_Delete_HasBooks"].Value);

    await repository.DeleteAsync(id, cancellationToken);
    return OperationResult.Ok();
}
}

public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
public Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    => repository.GetAllAsync(cancellationToken);

public Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    => repository.GetByIdAsync(id, cancellationToken);

public async Task<OperationResult> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
{
    await repository.AddAsync(dto, cancellationToken);
    return OperationResult.Ok();
}

public async Task<OperationResult> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
{
    var existing = await repository.GetByIdAsync(id, cancellationToken);
    if (existing is null)
        return OperationResult.NotFound("Category not found.");

    await repository.UpdateAsync(id, dto, cancellationToken);
    return OperationResult.Ok();
}

public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
{
    var existing = await repository.GetByIdAsync(id, cancellationToken);
    if (existing is null)
        return OperationResult.NotFound("Category not found.");

    if (await repository.HasBooksAsync(id, cancellationToken))
        return OperationResult.Conflict("Cannot delete a category that has books.");

    await repository.DeleteAsync(id, cancellationToken);
    return OperationResult.Ok();
}
}
