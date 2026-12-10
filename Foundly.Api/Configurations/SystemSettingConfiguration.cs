using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> b)
    {
        b.ToTable("SystemSetting", "dbo");
        b.HasKey(x => x.SettingKey).HasName("PK_SystemSetting");
        b.Property(x => x.SettingKey).HasColumnName("SettingKey").ValueGeneratedNever().HasMaxLength(100).IsRequired();
        b.Property(x => x.Value).HasColumnName("Value").HasMaxLength(500).IsRequired();
        b.Property(x => x.UpdatedBy).HasColumnName("UpdatedBy").HasColumnType("int");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.UpdatedByUser)
            .WithMany(x => x.UpdatedSettings)
            .HasForeignKey(x => x.UpdatedBy)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_SystemSetting_UpdatedBy");
    }
}
