using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class UserSkillConfiguration : IEntityTypeConfiguration<UserSkill>
{
    public void Configure(EntityTypeBuilder<UserSkill> b)
    {
        b.ToTable("UserSkill", "dbo");
        b.HasKey(x => x.UserSkillId).HasName("PK_UserSkill");
        b.Property(x => x.UserSkillId).HasColumnName("UserSkillId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.SkillId).HasColumnName("SkillId").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.UserId, x.SkillId }).IsUnique().HasDatabaseName("UQ_UserSkill_User_Skill");
        b.HasOne(x => x.User)
            .WithMany(x => x.UserSkills)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_UserSkill_User");
        b.HasOne(x => x.Skill)
            .WithMany(x => x.UserSkills)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_UserSkill_Skill");
    }
}
