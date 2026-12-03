using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Reason)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(s => s.CreatedByUserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.HasOne(s => s.Book)
            .WithMany()
            .HasForeignKey(s => s.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
