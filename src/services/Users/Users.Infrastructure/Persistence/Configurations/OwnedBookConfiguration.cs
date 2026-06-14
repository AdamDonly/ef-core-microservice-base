using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain;
using Users.Domain.ValueObjects;

namespace Users.Infrastructure.Persistence.Configurations;

internal sealed class OwnedBookConfiguration : IEntityTypeConfiguration<OwnedBook>
{
    public void Configure(EntityTypeBuilder<OwnedBook> builder)
    {
        builder.ToTable("owned_books");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(id => id.Value, value => OwnedBookId.From(value))
            .HasColumnName("id");

        builder.Property(b => b.BookId)
            .IsRequired()
            .HasColumnName("book_id");

        builder.Property(b => b.BookTitle)
            .HasMaxLength(300)
            .IsRequired()
            .HasColumnName("book_title");

        builder.Property(b => b.Author)
            .HasMaxLength(300)
            .IsRequired()
            .HasColumnName("author");

        builder.Property(b => b.OwnedAt)
            .IsRequired()
            .HasColumnName("owned_at");

        builder.Property(b => b.ExpiresAt)
            .IsRequired()
            .HasColumnName("expires_at");
    }
}
