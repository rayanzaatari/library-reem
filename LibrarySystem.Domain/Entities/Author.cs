namespace LibrarySystem.Domain.Entities;

public class Author
{
    private Author() { }

    public Author(string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        FullName = fullName.Trim();
    }

    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
}
