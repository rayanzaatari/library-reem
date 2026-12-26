using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;
using Xunit;

namespace LibrarySystem.Tests;

public class BookStockTests
{
    [Fact]
    public void Constructor_SetsTrimmedFieldsAndInitialStock()
    {
        var book = new Book(" 9780132350884 ", " Clean Code ", authorId: 1, categoryId: 2, initialCopies: 3);

        Assert.Equal("9780132350884", book.Isbn);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void Constructor_NegativeInitialCopies_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() =>
            new Book("9780132350884", "Clean Code", authorId: 1, categoryId: 2, initialCopies: -1));

        Assert.Equal("Stock_QuantityMustBePositive", ex.Code);
    }

    [Fact]
    public void AddCopies_IncreasesTotalCopies_AndNonPositiveThrows()
    {
        var book = new Book("9780132350884", "Clean Code", authorId: 1, categoryId: 2, initialCopies: 2);

        book.AddCopies(3);
        Assert.Equal(5, book.TotalCopies);

        var ex = Assert.Throws<DomainException>(() => { book.AddCopies(0); });
        Assert.Equal("Stock_QuantityMustBePositive", ex.Code);
    }

    [Fact]
    public void RemoveCopies_MoreThanAvailable_ThrowsDomainException()
    {
        var book = new Book("9780321125217", "DDD", authorId: 1, categoryId: 2, initialCopies: 1);

        var ex = Assert.Throws<DomainException>(() => { book.RemoveCopies(2); });
        Assert.Equal("Stock_NotEnoughAvailable", ex.Code);
    }
}
