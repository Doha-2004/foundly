using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
{
    public void Configure(EntityTypeBuilder<Application> b)
    {
        b.ToTable("Application", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Application_Status", "Status BETWEEN 1 AND 5");
        });
        b.HasKey(x => x.ApplicationId).HasName("PK_Application");
        b.Property(x => x.ApplicationId).HasColumnName("ApplicationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.PositionId).HasColumnName("PositionId").HasColumnType("int");
        b.Property(x => x.TalentId).HasColumnName("TalentId").HasColumnType("int");
        b.Property(x => x.FounderId).HasColumnName("FounderId").HasColumnType("int");
        b.Property(x => x.Message).HasColumnName("Message").HasMaxLength(500);
        b.Property(x => x.Status).HasColumnName("Status").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.DecidedAt).HasColumnName("DecidedAt").HasColumnType("datetime2");
        b.Property(x => x.DecisionReason).HasColumnName("DecisionReason").HasMaxLength(300);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.PositionId, x.TalentId }).IsUnique().HasDatabaseName("UQ_Application_Position_Talent");
        b.HasIndex(x => new { x.TalentId, x.Status }).HasDatabaseName("IX_Application_Talent_Status");
        b.HasIndex(x => new { x.PositionId, x.Status }).HasDatabaseName("IX_Application_Position_Status");
        b.HasOne(x => x.Position)
            .WithMany(x => x.Applications)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Application_Position");
        b.HasOne(x => x.Talent)
            .WithMany(x => x.TalentApplications)
            .HasForeignKey(x => x.TalentId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Application_Talent");
        b.HasOne(x => x.Founder)
            .WithMany(x => x.FounderApplications)
            .HasForeignKey(x => x.FounderId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Application_Founder");
    }
}
