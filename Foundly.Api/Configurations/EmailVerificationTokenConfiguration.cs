using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class EmailVerificationTokenConfiguration : IEntityTypeConfiguration<EmailVerificationToken>
{
    public void Configure(EntityTypeBuilder<EmailVerificationToken> b)
    {
        b.ToTable("EmailVerificationToken", "dbo");
        b.HasKey(x => x.TokenId).HasName("PK_EmailVerificationToken");
        b.Property(x => x.TokenId).HasColumnName("TokenId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.TokenHash).HasColumnName("TokenHash").HasMaxLength(256).IsRequired();
        b.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").HasColumnType("datetime2");
        b.Property(x => x.UsedAt).HasColumnName("UsedAt").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.TokenHash).IsUnique().HasDatabaseName("UQ_EmailToken_Hash");
        b.HasOne(x => x.User)
            .WithMany(x => x.EmailVerificationTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_EmailToken_User");
    }
}
