using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class SkillValidationConfiguration : IEntityTypeConfiguration<SkillValidation>
{
    public void Configure(EntityTypeBuilder<SkillValidation> b)
    {
        b.ToTable("SkillValidation", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Validation_Score", "Score BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Validation_Status", "Status BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_Validation_Dates", "ExpiresAt>ValidatedAt");
        });
        b.HasKey(x => x.ValidationId).HasName("PK_SkillValidation");
        b.Property(x => x.ValidationId).HasColumnName("ValidationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.SkillId).HasColumnName("SkillId").HasColumnType("int");
        b.Property(x => x.AttemptId).HasColumnName("AttemptId").HasColumnType("int");
        b.Property(x => x.Score).HasColumnName("Score").HasColumnType("int");
        b.Property(x => x.ValidationLevelId).HasColumnName("ValidationLevelId").HasColumnType("int");
        b.Property(x => x.ValidatedAt).HasColumnName("ValidatedAt").HasColumnType("datetime2");
        b.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").HasColumnType("datetime2");
        b.Property(x => x.Status).HasColumnName("Status").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.AttemptId).IsUnique().HasDatabaseName("UQ_Validation_Attempt");
        b.HasIndex(x => new { x.UserId, x.SkillId, x.Status, x.ExpiresAt }).HasDatabaseName("IX_Validation_User_Skill_Status_Expiry");
        b.HasOne(x => x.User)
            .WithMany(x => x.SkillValidations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Validation_User");
        b.HasOne(x => x.Skill)
            .WithMany(x => x.SkillValidations)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Validation_Skill");
        b.HasOne(x => x.Attempt)
            .WithOne(x => x.SkillValidation)
            .HasForeignKey<SkillValidation>(x => x.AttemptId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Validation_Attempt");
        b.HasOne(x => x.ValidationLevel)
            .WithMany(x => x.SkillValidations)
            .HasForeignKey(x => x.ValidationLevelId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Validation_Level");
    }
}
