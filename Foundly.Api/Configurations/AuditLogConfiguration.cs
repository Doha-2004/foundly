using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLog", "dbo");
        b.HasKey(x => x.AuditLogId).HasName("PK_AuditLog");
        b.Property(x => x.AuditLogId).HasColumnName("AuditLogId").ValueGeneratedOnAdd().HasColumnType("bigint");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.Action).HasColumnName("Action").HasMaxLength(100).IsRequired();
        b.Property(x => x.EntityType).HasColumnName("EntityType").HasMaxLength(50);
        b.Property(x => x.EntityId).HasColumnName("EntityId").HasColumnType("int");
        b.Property(x => x.Details).HasColumnName("Details").HasMaxLength(2000);
        b.Property(x => x.IpAddress).HasColumnName("IpAddress").HasMaxLength(45);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.CreatedAt).HasDatabaseName("IX_AuditLog_CreatedAt").IsDescending();
        b.HasOne(x => x.User)
            .WithMany(x => x.AuditLogs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_AuditLog_User");
    }
}
