namespace LibrarySystem.Domain.Common;

public class DomainException(string code, string? message = null) : Exception(message ?? code)
{
    public string Code { get; } = code;
}
