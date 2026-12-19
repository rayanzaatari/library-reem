namespace LibrarySystem.Application.DTOs;

public sealed record AuthorDto(int Id, string Name);
public sealed record CreateAuthorDto(string Name);
public sealed record UpdateAuthorDto(string Name);

public sealed record CategoryDto(int Id, string Name);
public sealed record CreateCategoryDto(string Name);
public sealed record UpdateCategoryDto(string Name);
