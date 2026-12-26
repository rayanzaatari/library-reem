using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;
using Xunit;

namespace LibrarySystem.Tests;

public class StockMovementTests
{
    [Fact]
    public void Constructor_SetsPropertiesAndTrimsReason_WhenValid()
    {
        var createdAt = new DateTime(2026, 12, 26, 9, 0, 0, DateTimeKind.Utc);

        var movement = new StockMovement(
            bookId: 42,
            quantity: 5,
            reason: "  Initial stock  ",
            createdByUserId: "system",
            createdAtUtc: createdAt);

        Assert.Equal(42, movement.BookId);
        Assert.Equal(5, movement.Quantity);
        Assert.Equal("Initial stock", movement.Reason);
        Assert.Equal("system", movement.CreatedByUserId);
        Assert.Equal(createdAt, movement.CreatedAtUtc);
    }

    [Fact]
    public void Constructor_ThrowsDomainException_WhenQuantityIsZero()
    {
        Assert.Throws<DomainException>(() =>
            new StockMovement(1, 0, "Initial stock", "system", DateTime.UtcNow));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsArgumentException_WhenReasonIsMissing(string reason)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new StockMovement(1, 3, reason, "system", DateTime.UtcNow));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsArgumentException_WhenCreatedByUserIdIsMissing(string userId)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new StockMovement(1, 3, "Initial stock", userId, DateTime.UtcNow));
    }
}
