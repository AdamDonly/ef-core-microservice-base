using Basket.Domain;
using Basket.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Basket.Infrastructure.Persistence.Configurations;

internal sealed class BasketConfiguration : IEntityTypeConfiguration<Basket.Domain.Aggregates.Basket>
{
    public void Configure(EntityTypeBuilder<Basket.Domain.Aggregates.Basket> builder)
    {
        builder.ToTable("baskets");

        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasConversion(id => id.Value, value => BasketId.From(value))
            .HasColumnName("id");

        builder.Property(b => b.UserId)
            .IsRequired()
            .HasColumnName("user_id");
        builder.HasIndex(b => b.UserId);

        builder.Property(b => b.IsCheckedOut)
            .IsRequired()
            .HasColumnName("is_checked_out");

        builder.OwnsMany(b => b.Items, item =>
        {
            item.ToTable("basket_items");

            item.WithOwner().HasForeignKey("basket_id");

            item.HasKey(i => i.Id);

            item.Property(i => i.Id)
                .HasConversion(id => id.Value, value => BasketItemId.From(value))
                .HasColumnName("id");

            item.Property(i => i.BookId)
                .IsRequired()
                .HasColumnName("book_id");

            item.Property(i => i.BookTitle)
                .HasMaxLength(300)
                .IsRequired()
                .HasColumnName("book_title");

            item.Property(i => i.Author)
                .HasMaxLength(300)
                .IsRequired()
                .HasColumnName("author");
        });

        builder.Ignore(b => b.DomainEvents);
    }
}
