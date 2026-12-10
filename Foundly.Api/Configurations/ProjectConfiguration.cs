using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> b)
    {
        b.ToTable("Project", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Project_TeamSize", "TeamSize BETWEEN 2 AND 20");
            t.HasCheckConstraint("CK_Project_Status", "Status BETWEEN 1 AND 4");
        });
        b.HasKey(x => x.ProjectId).HasName("PK_Project");
        b.Property(x => x.ProjectId).HasColumnName("ProjectId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.OwnerId).HasColumnName("OwnerId").HasColumnType("int");
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(100).IsRequired();
        b.Property(x => x.PublicSummary).HasColumnName("PublicSummary").HasMaxLength(500).IsRequired();
        b.Property(x => x.PrivateDetails).HasColumnName("PrivateDetails").HasMaxLength(4000);
        b.Property(x => x.TeamSize).HasColumnName("TeamSize").HasColumnType("int");
        b.Property(x => x.Status).HasColumnName("Status").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.PublishedAt).HasColumnName("PublishedAt").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.OwnerId, x.Status }).HasDatabaseName("IX_Project_Owner_Status");
        b.HasOne(x => x.Owner)
            .WithMany(x => x.OwnedProjects)
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Project_Owner");
    }
}
