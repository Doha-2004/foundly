using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> b)
    {
        b.ToTable("Profile", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Profile_Experience", "ExperienceLevel IS NULL OR ExperienceLevel BETWEEN 1 AND 3");
        });
        b.HasKey(x => x.UserId).HasName("PK_Profile");
        b.Property(x => x.UserId).HasColumnName("UserId").ValueGeneratedNever().HasColumnType("int");
        b.Property(x => x.Bio).HasColumnName("Bio").HasMaxLength(300);
        b.Property(x => x.PictureUrl).HasColumnName("PictureUrl").HasMaxLength(500);
        b.Property(x => x.MainRole).HasColumnName("MainRole").HasMaxLength(100);
        b.Property(x => x.ExperienceLevel).HasColumnName("ExperienceLevel").HasColumnType("tinyint");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.User)
            .WithOne(x => x.Profile)
            .HasForeignKey<Profile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Profile_User");
    }
}
