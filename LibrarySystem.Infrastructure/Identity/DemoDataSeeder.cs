using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Infrastructure.Identity;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var enabled = configuration.GetValue<bool?>("DemoData:Enabled") ?? true;
        if (!enabled)
        {
            return;
        }

        var dbContext = services.GetRequiredService<LibraryDbContext>();

        // Ensure baseline authors/categories exist (idempotent)
        var orwell = await dbContext.Authors.FirstOrDefaultAsync(a => a.FullName == "George Orwell", cancellationToken);
        var austen = await dbContext.Authors.FirstOrDefaultAsync(a => a.FullName == "Jane Austen", cancellationToken);
        var fiction = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Fiction", cancellationToken);
        var tech = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Technology", cancellationToken);

        if (orwell is null || austen is null || fiction is null || tech is null)
        {
            return;
        }

        // Only add demo books if none exist yet
        if (await dbContext.Books.AnyAsync(cancellationToken))
        {
            return;
        }

        // Check Book constructor in Domain if this line needs adjustment:
        // new Book(isbn, title, authorId, categoryId, totalCopies)
        var demoBooks = new[]
        {
            new Book("9780451524935", "1984", orwell.Id, fiction.Id, 3),
            new Book("9780141439518", "Pride and Prejudice", austen.Id, fiction.Id, 2),
            new Book("9780132350884", "Clean Code", orwell.Id, tech.Id, 4)
        };

        await dbContext.Books.AddRangeAsync(demoBooks, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
