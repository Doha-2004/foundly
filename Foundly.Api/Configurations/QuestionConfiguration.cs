using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> b)
    {
        b.ToTable("Question", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Question_Type", "Type BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Question_Difficulty", "Difficulty BETWEEN 1 AND 3");
        });
        b.HasKey(x => x.QuestionId).HasName("PK_Question");
        b.Property(x => x.QuestionId).HasColumnName("QuestionId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.SkillId).HasColumnName("SkillId").HasColumnType("int");
        b.Property(x => x.Text).HasColumnName("Text").HasMaxLength(1000).IsRequired();
        b.Property(x => x.Type).HasColumnName("Type").HasColumnType("tinyint");
        b.Property(x => x.Difficulty).HasColumnName("Difficulty").HasColumnType("tinyint");
        b.Property(x => x.IsActive).HasColumnName("IsActive").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Skill)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.SkillId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Question_Skill");
    }
}
