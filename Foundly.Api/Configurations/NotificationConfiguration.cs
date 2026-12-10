using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.ToTable("Notification", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Notification_Type", "Type BETWEEN 1 AND 5");
        });
        b.HasKey(x => x.NotificationId).HasName("PK_Notification");
        b.Property(x => x.NotificationId).HasColumnName("NotificationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.Type).HasColumnName("Type").HasColumnType("tinyint");
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100).IsRequired();
        b.Property(x => x.Body).HasColumnName("Body").HasMaxLength(500).IsRequired();
        b.Property(x => x.RelatedEntityType).HasColumnName("RelatedEntityType").HasMaxLength(50);
        b.Property(x => x.RelatedEntityId).HasColumnName("RelatedEntityId").HasColumnType("int");
        b.Property(x => x.IsRead).HasColumnName("IsRead").HasColumnType("bit").HasDefaultValue(false);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt }).HasDatabaseName("IX_Notification_User_Read_Created").IsDescending(false, false, true);
        b.HasOne(x => x.User)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Notification_User");
    }
}
