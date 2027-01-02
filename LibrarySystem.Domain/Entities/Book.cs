using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class Book
{
    private Book() { }

    public Book(string isbn, string title, int authorId, int categoryId, int initialCopies = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (initialCopies < 0)
            throw new DomainException("Stock_QuantityMustBePositive", "Initial copies cannot be negative.");

        Isbn = isbn.Trim();
        Title = title.Trim();
        AuthorId = authorId;
        CategoryId = categoryId;
        TotalCopies = initialCopies;
        AvailableCopies = initialCopies;
    }

    public int Id { get; private set; }
    public string Isbn { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public int AuthorId { get; private set; }
    public Author? Author { get; private set; }
    public int CategoryId { get; private set; }
    public Category? Category { get; private set; }
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public void AddCopies(int quantity)
    {
        EnsurePositive(quantity);
        TotalCopies += quantity;
        AvailableCopies += quantity;
    }

    public void RemoveCopies(int quantity)
    {
        EnsurePositive(quantity);
        if (quantity > AvailableCopies)
            throw new DomainException("Stock_NotEnoughAvailable", "Not enough available copies to remove.");

        TotalCopies -= quantity;
        AvailableCopies -= quantity;
    }

    public void Checkout()
    {
        if (AvailableCopies <= 0)
            throw new DomainException("Loan_NoCopies", "No copies are available.");

        AvailableCopies--;
    }

    public void CheckIn()
    {
        if (AvailableCopies >= TotalCopies)
            throw new DomainException("Loan_NothingToReturn", "All copies are already in stock.");

        AvailableCopies++;
    }

    private static void EnsurePositive(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Stock_QuantityMustBePositive", "Quantity must be positive.");
    }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public void MarkDeleted(DateTime? deletedAtUtc = null)
    {
        IsDeleted = true;
        DeletedAtUtc = deletedAtUtc ?? DateTime.UtcNow;
    }
}