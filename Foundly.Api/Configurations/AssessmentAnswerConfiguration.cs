using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AssessmentAnswerConfiguration : IEntityTypeConfiguration<AssessmentAnswer>
{
    public void Configure(EntityTypeBuilder<AssessmentAnswer> b)
    {
        b.ToTable("AssessmentAnswer", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Answer_DisplayOrder", "DisplayOrder>0");
        });
        b.HasKey(x => x.AnswerId).HasName("PK_AssessmentAnswer");
        b.Property(x => x.AnswerId).HasColumnName("AnswerId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.AttemptId).HasColumnName("AttemptId").HasColumnType("int");
        b.Property(x => x.QuestionId).HasColumnName("QuestionId").HasColumnType("int");
        b.Property(x => x.SelectedOptionId).HasColumnName("SelectedOptionId").HasColumnType("int");
        b.Property(x => x.DisplayOrder).HasColumnName("DisplayOrder").HasColumnType("int");
        b.Property(x => x.IsCorrect).HasColumnName("IsCorrect").HasColumnType("bit");
        b.Property(x => x.AnsweredAt).HasColumnName("AnsweredAt").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique().HasDatabaseName("UQ_Answer_Attempt_Question");
        b.HasIndex(x => new { x.AnswerId, x.SelectedOptionId }).IsUnique().HasDatabaseName("UQ_Answer_Id_Option").HasFilter(null);
        b.HasOne(x => x.Attempt)
            .WithMany(x => x.Answers)
            .HasForeignKey(x => x.AttemptId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Answer_Attempt");
        b.HasOne(x => x.Question)
            .WithMany(x => x.AssessmentAnswers)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Answer_Question");
        b.HasOne(x => x.SelectedAnswerOption)
            .WithOne(x => x.SelectedByAnswer)
            .HasForeignKey<AssessmentAnswer>(x => new { x.AnswerId, x.SelectedOptionId })
            .HasPrincipalKey<AssessmentAnswerOption>(x => new { x.AnswerId, x.OptionId })
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Answer_SelectedOption");
    }
}
