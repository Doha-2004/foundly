using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AvailabilityConfiguration : IEntityTypeConfiguration<Availability>
{
    public void Configure(EntityTypeBuilder<Availability> b)
    {
        b.ToTable("Availability", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Availability_Type", "Type BETWEEN 1 AND 3");
        });
        b.HasKey(x => x.AvailabilityId).HasName("PK_Availability");
        b.Property(x => x.AvailabilityId).HasColumnName("AvailabilityId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.Type).HasColumnName("Type").HasColumnType("tinyint");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("UQ_Availability_User");
        b.HasOne(x => x.User)
            .WithOne(x => x.Availability)
            .HasForeignKey<Availability>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Availability_User");
    }
}
