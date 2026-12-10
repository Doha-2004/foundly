using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> b)
    {
        b.ToTable("Assessment", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Assessment_Rules", "QuestionCount>0 AND TimeLimitMinutes>0 AND PassScore BETWEEN 0 AND 100 AND MaxAttempts>0 AND RetakeWaitHours>=0 AND ValidityMonths>0 AND MaxViolations>0");
        });
        b.HasKey(x => x.AssessmentId).HasName("PK_Assessment");
        b.Property(x => x.AssessmentId).HasColumnName("AssessmentId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.SkillId).HasColumnName("SkillId").HasColumnType("int");
        b.Property(x => x.Version).HasColumnName("Version").HasColumnType("int");
        b.Property(x => x.Title).HasColumnName("Title").HasMaxLength(150).IsRequired();
        b.Property(x => x.QuestionCount).HasColumnName("QuestionCount").HasColumnType("int");
        b.Property(x => x.TimeLimitMinutes).HasColumnName("TimeLimitMinutes").HasColumnType("int");
        b.Property(x => x.PassScore).HasColumnName("PassScore").HasColumnType("int");
        b.Property(x => x.MaxAttempts).HasColumnName("MaxAttempts").HasColumnType("int");
        b.Property(x => x.RetakeWaitHours).HasColumnName("RetakeWaitHours").HasColumnType("int");
        b.Property(x => x.ValidityMonths).HasColumnName("ValidityMonths").HasColumnType("int");
        b.Property(x => x.RequireFullscreen).HasColumnName("RequireFullscreen").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.RequireCamera).HasColumnName("RequireCamera").HasColumnType("bit").HasDefaultValue(false);
        b.Property(x => x.DetectTabSwitch).HasColumnName("DetectTabSwitch").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.MaxViolations).HasColumnName("MaxViolations").HasColumnType("int").HasDefaultValue(3);
        b.Property(x => x.IsActive).HasColumnName("IsActive").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.SkillId, x.Version }).IsUnique().HasDatabaseName("UQ_Assessment_Skill_Version");
        b.HasIndex(x => x.SkillId).HasDatabaseName("UX_Assessment_OneActivePerSkill").IsUnique().HasFilter("[IsActive] = 1");
        b.HasOne(x => x.Skill)
            .WithMany(x => x.Assessments)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Assessment_Skill");
    }
}
