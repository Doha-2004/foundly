using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AssessmentAnswerOptionConfiguration : IEntityTypeConfiguration<AssessmentAnswerOption>
{
    public void Configure(EntityTypeBuilder<AssessmentAnswerOption> b)
    {
        b.ToTable("AssessmentAnswerOption", "dbo");
        b.HasKey(x => new { x.AnswerId, x.OptionId }).HasName("PK_AssessmentAnswerOption");
        b.Property(x => x.AnswerId).HasColumnName("AnswerId").HasColumnType("int");
        b.Property(x => x.OptionId).HasColumnName("OptionId").HasColumnType("int");
        b.HasOne(x => x.Answer)
            .WithMany(x => x.AnswerOptions)
            .HasForeignKey(x => x.AnswerId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_AnswerOption_Answer");
        b.HasOne(x => x.Option)
            .WithMany(x => x.AnswerOptions)
            .HasForeignKey(x => x.OptionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_AnswerOption_Option");
    }
}
