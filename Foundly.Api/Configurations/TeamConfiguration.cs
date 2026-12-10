using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> b)
    {
        b.ToTable("Team", "dbo");
        b.HasKey(x => x.TeamId).HasName("PK_Team");
        b.Property(x => x.TeamId).HasColumnName("TeamId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.ProjectId).HasColumnName("ProjectId").HasColumnType("int");
        b.Property(x => x.FormedBy).HasColumnName("FormedBy").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.ProjectId).IsUnique().HasDatabaseName("UQ_Team_Project");
        b.HasOne(x => x.Project)
            .WithOne(x => x.Team)
            .HasForeignKey<Team>(x => x.ProjectId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Team_Project");
        b.HasOne(x => x.FormedByUser)
            .WithMany(x => x.FormedTeams)
            .HasForeignKey(x => x.FormedBy)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Team_FormedBy");
    }
}
