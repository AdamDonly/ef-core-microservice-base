
using Books.Domain;
using Books.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

internal sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");

        builder.Property(b => b.Id)
            .HasConversion(id => id.Value, value => BookId.From(value))
            .HasColumnName("id");

        builder.Property(b => b.Title)
            .HasMaxLength(300)
            .IsRequired()
            .HasColumnName("title");

        builder.Property(b => b.Author)
            .HasMaxLength(200)
            .IsRequired()
            .HasColumnName("author");

        builder.Property(b => b.Description)
            .HasMaxLength(2000)
            .HasColumnName("description");

        builder.Property(b => b.Genre)
            .HasConversion(g => g.Value, value => Genre.From(value))
            .HasMaxLength(50)
            .IsRequired()
            .HasColumnName("genre");

        builder.Property(b => b.IsAvailable)
            .IsRequired()
            .HasColumnName("is_available");
    }
}