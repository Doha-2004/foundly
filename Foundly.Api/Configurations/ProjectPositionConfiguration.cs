using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ProjectPositionConfiguration : IEntityTypeConfiguration<ProjectPosition>
{
    public void Configure(EntityTypeBuilder<ProjectPosition> b)
    {
        b.ToTable("ProjectPosition", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Position_Experience", "MinExperience BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_Position_Availability", "RequiredAvailability BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_Position_Openings", "Openings>0 AND FilledCount BETWEEN 0 AND Openings");
        });
        b.HasKey(x => x.PositionId).HasName("PK_ProjectPosition");
        b.Property(x => x.PositionId).HasColumnName("PositionId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.ProjectId).HasColumnName("ProjectId").HasColumnType("int");
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100).IsRequired();
        b.Property(x => x.MinExperience).HasColumnName("MinExperience").HasColumnType("tinyint");
        b.Property(x => x.RequiredAvailability).HasColumnName("RequiredAvailability").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.Openings).HasColumnName("Openings").HasColumnType("int");
        b.Property(x => x.FilledCount).HasColumnName("FilledCount").HasColumnType("int").HasDefaultValue(0);
        b.Property(x => x.IsActive).HasColumnName("IsActive").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.ProjectId, x.IsActive }).HasDatabaseName("IX_ProjectPosition_Project_Active");
        b.HasOne(x => x.Project)
            .WithMany(x => x.Positions)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Position_Project");
    }
}
