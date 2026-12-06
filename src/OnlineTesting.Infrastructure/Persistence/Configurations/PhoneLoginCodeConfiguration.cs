using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineTesting.Domain.Users;

namespace OnlineTesting.Infrastructure.Persistence.Configurations;

public class PhoneLoginCodeConfiguration : IEntityTypeConfiguration<PhoneLoginCode>
{
    public void Configure(EntityTypeBuilder<PhoneLoginCode> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.UserId).IsRequired();
        builder.Property(c => c.CodeHash).IsRequired().HasMaxLength(256);
        builder.Property(c => c.ExpiresAt).IsRequired();
        builder.Property(c => c.Attempts).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        // ConsumedAt is nullable

        builder.HasIndex(c => new { c.UserId, c.ExpiresAt });

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
