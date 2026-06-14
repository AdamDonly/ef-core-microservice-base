using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain;
using Users.Domain.ValueObjects;

namespace Users.Infrastructure.Persistence.Configurations;

internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profiles");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasConversion(id => id.Value, value => UserId.From(value))
            .HasColumnName("id");

        builder.Property(u => u.Email)
            .HasConversion(e => e.Value, value => Email.From(value))
            .HasMaxLength(256)
            .IsRequired()
            .HasColumnName("email");

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.FullName)
            .HasMaxLength(200)
            .IsRequired()
            .HasColumnName("full_name");

        builder.OwnsOne(u => u.Address, addr =>
        {
            addr.Property(a => a.Street).HasMaxLength(300).HasColumnName("address_street");
            addr.Property(a => a.City).HasMaxLength(100).HasColumnName("address_city");
            addr.Property(a => a.PostCode).HasMaxLength(20).HasColumnName("address_post_code");
            addr.Property(a => a.Country).HasMaxLength(100).HasColumnName("address_country");
        });

        builder.HasMany(u => u.OwnedBooks)
            .WithOne()
            .HasForeignKey("user_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(u => u.DomainEvents);
    }
}
