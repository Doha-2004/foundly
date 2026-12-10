using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AssessmentAttemptConfiguration : IEntityTypeConfiguration<AssessmentAttempt>
{
    public void Configure(EntityTypeBuilder<AssessmentAttempt> b)
    {
        b.ToTable("AssessmentAttempt", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Attempt_Status", "Status BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Attempt_Score", "Score IS NULL OR Score BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_Attempt_Violations", "ViolationCount>=0");
        });
        b.HasKey(x => x.AttemptId).HasName("PK_AssessmentAttempt");
        b.Property(x => x.AttemptId).HasColumnName("AttemptId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.AssessmentId).HasColumnName("AssessmentId").HasColumnType("int");
        b.Property(x => x.StartedAt).HasColumnName("StartedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.DeadlineAt).HasColumnName("DeadlineAt").HasColumnType("datetime2");
        b.Property(x => x.SubmittedAt).HasColumnName("SubmittedAt").HasColumnType("datetime2");
        b.Property(x => x.Status).HasColumnName("Status").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.Score).HasColumnName("Score").HasColumnType("int");
        b.Property(x => x.Passed).HasColumnName("Passed").HasColumnType("bit");
        b.Property(x => x.ViolationCount).HasColumnName("ViolationCount").HasColumnType("int").HasDefaultValue(0);
        b.Property(x => x.ReviewedBy).HasColumnName("ReviewedBy").HasColumnType("int");
        b.Property(x => x.ReviewedAt).HasColumnName("ReviewedAt").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.UserId, x.AssessmentId, x.StartedAt }).HasDatabaseName("IX_Attempt_User_Assessment_Started").IsDescending(false, false, true);
        b.HasOne(x => x.User)
            .WithMany(x => x.AssessmentAttempts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Attempt_User");
        b.HasOne(x => x.Assessment)
            .WithMany(x => x.Attempts)
            .HasForeignKey(x => x.AssessmentId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Attempt_Assessment");
        b.HasOne(x => x.Reviewer)
            .WithMany(x => x.ReviewedAttempts)
            .HasForeignKey(x => x.ReviewedBy)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Attempt_Reviewer");
    }
}
