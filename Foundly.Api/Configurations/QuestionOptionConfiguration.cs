using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> b)
    {
        b.ToTable("QuestionOption", "dbo");
        b.HasKey(x => x.OptionId).HasName("PK_QuestionOption");
        b.Property(x => x.OptionId).HasColumnName("OptionId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.QuestionId).HasColumnName("QuestionId").HasColumnType("int");
        b.Property(x => x.Text).HasColumnName("Text").HasMaxLength(500).IsRequired();
        b.Property(x => x.IsCorrect).HasColumnName("IsCorrect").HasColumnType("bit").HasDefaultValue(false);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.QuestionId).HasDatabaseName("UX_QuestionOption_OneCorrect").IsUnique().HasFilter("[IsCorrect] = 1");
        b.HasOne(x => x.Question)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_QuestionOption_Question");
    }
}
