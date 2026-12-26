using LibrarySystem.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Tests;

internal sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public DateTimeOffset UtcNowValue { get; set; } = utcNow;
    public override DateTimeOffset GetUtcNow() => UtcNowValue;
}

internal static class DbContextFactory
{
    public static LibraryDbContext Create()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new LibraryDbContext(options);
    }
}
