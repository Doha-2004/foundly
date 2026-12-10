using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> b)
    {
        b.ToTable("TeamMember", "dbo", t =>
        {
            t.HasCheckConstraint("CK_TeamMember_Source", "Source BETWEEN 1 AND 3");
        });
        b.HasKey(x => x.TeamMemberId).HasName("PK_TeamMember");
        b.Property(x => x.TeamMemberId).HasColumnName("TeamMemberId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.TeamId).HasColumnName("TeamId").HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.PositionId).HasColumnName("PositionId").HasColumnType("int");
        b.Property(x => x.Source).HasColumnName("Source").HasColumnType("tinyint");
        b.Property(x => x.JoinedAt).HasColumnName("JoinedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.LeftAt).HasColumnName("LeftAt").HasColumnType("datetime2");
        b.HasIndex(x => new { x.TeamId, x.UserId }).IsUnique().HasDatabaseName("UQ_TeamMember_Team_User");
        b.HasOne(x => x.Team)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.TeamId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_TeamMember_Team");
        b.HasOne(x => x.User)
            .WithMany(x => x.TeamMemberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_TeamMember_User");
        b.HasOne(x => x.Position)
            .WithMany(x => x.TeamMembers)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_TeamMember_Position");
    }
}
