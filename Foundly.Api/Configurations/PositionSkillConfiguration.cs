using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class PositionSkillConfiguration : IEntityTypeConfiguration<PositionSkill>
{
    public void Configure(EntityTypeBuilder<PositionSkill> b)
    {
        b.ToTable("PositionSkill", "dbo", t =>
        {
            t.HasCheckConstraint("CK_PositionSkill_MinScore", "MinScore BETWEEN 0 AND 100");
        });
        b.HasKey(x => new { x.PositionId, x.SkillId }).HasName("PK_PositionSkill");
        b.Property(x => x.PositionId).HasColumnName("PositionId").HasColumnType("int");
        b.Property(x => x.SkillId).HasColumnName("SkillId").HasColumnType("int");
        b.Property(x => x.MinScore).HasColumnName("MinScore").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Position)
            .WithMany(x => x.PositionSkills)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_PositionSkill_Position");
        b.HasOne(x => x.Skill)
            .WithMany(x => x.PositionSkills)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_PositionSkill_Skill");
    }
}
