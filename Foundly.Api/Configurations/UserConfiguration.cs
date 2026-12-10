using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("User", "dbo", t =>
        {
            t.HasCheckConstraint("CK_User_LoginProvider", "PasswordHash IS NOT NULL OR GoogleId IS NOT NULL");
            t.HasCheckConstraint("CK_User_FailedLogin", "FailedLoginCount >= 0");
        });
        b.HasKey(x => x.UserId).HasName("PK_User");
        b.Property(x => x.UserId).HasColumnName("UserId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.RoleId).HasColumnName("RoleId").HasColumnType("int");
        b.Property(x => x.FullName).HasColumnName("FullName").HasMaxLength(100).IsRequired();
        b.Property(x => x.Email).HasColumnName("Email").HasMaxLength(256).IsRequired();
        b.Property(x => x.PasswordHash).HasColumnName("PasswordHash").HasMaxLength(256);
        b.Property(x => x.GoogleId).HasColumnName("GoogleId").HasMaxLength(100);
        b.Property(x => x.IsEmailVerified).HasColumnName("IsEmailVerified").HasColumnType("bit").HasDefaultValue(false);
        b.Property(x => x.IsActive).HasColumnName("IsActive").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.FailedLoginCount).HasColumnName("FailedLoginCount").HasColumnType("int").HasDefaultValue(0);
        b.Property(x => x.LockoutEnd).HasColumnName("LockoutEnd").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UQ_User_Email");
        b.HasIndex(x => x.GoogleId).HasDatabaseName("UX_User_GoogleId_NotNull").IsUnique().HasFilter("[GoogleId] IS NOT NULL");
        b.HasOne(x => x.Role)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_User_Role");
    }
}
