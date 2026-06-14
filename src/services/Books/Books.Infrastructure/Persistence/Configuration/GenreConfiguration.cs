
using Books.Domain;
using Books.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

// come back to this if I have time. In Microservice we don't really need to use Normalized tables for these type of things
// might keep one to show I understand how to do it
internal sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("genres");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();   // ← important!

        builder.Property(g => g.Value)
            .HasMaxLength(50)
            .IsRequired()
            .HasColumnName("name");

        builder.HasData(
            new { Id = 1,  Value = "Fiction" },
            new { Id = 2,  Value = "Non-Fiction" },
            new { Id = 3,  Value = "Mystery" },
            new { Id = 4,  Value = "Sci-Fi" },
            new { Id = 5,  Value = "Fantasy" },
            new { Id = 6,  Value = "Biography" },
            new { Id = 7,  Value = "History" },
            new { Id = 8,  Value = "Self-Help" },
            new { Id = 9,  Value = "Children" },
            new { Id = 10, Value = "Other" }
        );

    }
}