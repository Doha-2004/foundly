using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AssessmentQuestionConfiguration : IEntityTypeConfiguration<AssessmentQuestion>
{
    public void Configure(EntityTypeBuilder<AssessmentQuestion> b)
    {
        b.ToTable("AssessmentQuestion", "dbo", t =>
        {
            t.HasCheckConstraint("CK_AssessmentQuestion_Score", "MinScore>=0 AND MaxScore>=MinScore");
        });
        b.HasKey(x => new { x.AssessmentId, x.QuestionId }).HasName("PK_AssessmentQuestion");
        b.Property(x => x.AssessmentId).HasColumnName("AssessmentId").HasColumnType("int");
        b.Property(x => x.QuestionId).HasColumnName("QuestionId").HasColumnType("int");
        b.Property(x => x.MinScore).HasColumnName("MinScore").HasColumnType("int");
        b.Property(x => x.MaxScore).HasColumnName("MaxScore").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Assessment)
            .WithMany(x => x.AssessmentQuestions)
            .HasForeignKey(x => x.AssessmentId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_AssessmentQuestion_Assessment");
        b.HasOne(x => x.Question)
            .WithMany(x => x.AssessmentQuestions)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_AssessmentQuestion_Question");
    }
}
