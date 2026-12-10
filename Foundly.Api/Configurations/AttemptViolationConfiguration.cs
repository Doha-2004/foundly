using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class AttemptViolationConfiguration : IEntityTypeConfiguration<AttemptViolation>
{
    public void Configure(EntityTypeBuilder<AttemptViolation> b)
    {
        b.ToTable("AttemptViolation", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Violation_Type", "Type BETWEEN 1 AND 4");
        });
        b.HasKey(x => x.ViolationId).HasName("PK_AttemptViolation");
        b.Property(x => x.ViolationId).HasColumnName("ViolationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.AttemptId).HasColumnName("AttemptId").HasColumnType("int");
        b.Property(x => x.Type).HasColumnName("Type").HasColumnType("tinyint");
        b.Property(x => x.OccurredAt).HasColumnName("OccurredAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Attempt)
            .WithMany(x => x.Violations)
            .HasForeignKey(x => x.AttemptId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Violation_Attempt");
    }
}
