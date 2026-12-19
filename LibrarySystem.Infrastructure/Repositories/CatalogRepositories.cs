using LibrarySystem.Application.DTOs;
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class AuthorRepository(LibraryDbContext dbContext) : IAuthorRepository
{
    public async Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Authors
            .AsNoTracking()
            .OrderBy(a => a.FullName)
            .Select(a => new AuthorDto(a.Id, a.FullName))
            .ToListAsync(cancellationToken);

    public async Task<AuthorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await dbContext.Authors
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuthorDto(a.Id, a.FullName))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<int> AddAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Author(dto.Name);
        dbContext.Authors.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(int id, UpdateAuthorDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Authors.FindAsync([id], cancellationToken);
        if (entity is null) return;
        dbContext.Entry(entity).Property(nameof(Author.FullName)).CurrentValue = dto.Name.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Authors.FindAsync([id], cancellationToken);
        if (entity is null) return;
        dbContext.Authors.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> HasBooksAsync(int id, CancellationToken cancellationToken = default)
        => dbContext.Books.AnyAsync(b => b.AuthorId == id, cancellationToken);
}

public sealed class CategoryRepository(LibraryDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<int> AddAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Category(dto.Name);
        dbContext.Categories.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Categories.FindAsync([id], cancellationToken);
        if (entity is null) return;
        dbContext.Entry(entity).Property(nameof(Category.Name)).CurrentValue = dto.Name.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Categories.FindAsync([id], cancellationToken);
        if (entity is null) return;
        dbContext.Categories.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> HasBooksAsync(int id, CancellationToken cancellationToken = default)
        => dbContext.Books.AnyAsync(b => b.CategoryId == id, cancellationToken);
}
