using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.ToTable("RefreshToken", "dbo");
        b.HasKey(x => x.RefreshTokenId).HasName("PK_RefreshToken");
        b.Property(x => x.RefreshTokenId).HasColumnName("RefreshTokenId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.TokenHash).HasColumnName("TokenHash").HasMaxLength(256).IsRequired();
        b.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").HasColumnType("datetime2");
        b.Property(x => x.RevokedAt).HasColumnName("RevokedAt").HasColumnType("datetime2");
        b.Property(x => x.ReplacedByTokenId).HasColumnName("ReplacedByTokenId").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.TokenHash).IsUnique().HasDatabaseName("UQ_RefreshToken_Hash");
        b.HasOne(x => x.User)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_RefreshToken_User");
        b.HasOne(x => x.ReplacedByToken)
            .WithMany(x => x.ReplacedTokens)
            .HasForeignKey(x => x.ReplacedByTokenId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_RefreshToken_ReplacedBy");
    }
}
