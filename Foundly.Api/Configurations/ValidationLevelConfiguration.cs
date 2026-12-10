using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ValidationLevelConfiguration : IEntityTypeConfiguration<ValidationLevel>
{
    public void Configure(EntityTypeBuilder<ValidationLevel> b)
    {
        b.ToTable("ValidationLevel", "dbo", t =>
        {
            t.HasCheckConstraint("CK_ValidationLevel_Score", "MinScore BETWEEN 0 AND 100 AND MaxScore BETWEEN MinScore AND 100");
        });
        b.HasKey(x => x.ValidationLevelId).HasName("PK_ValidationLevel");
        b.Property(x => x.ValidationLevelId).HasColumnName("ValidationLevelId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.Name).HasColumnName("Name").HasMaxLength(30).IsRequired();
        b.Property(x => x.MinScore).HasColumnName("MinScore").HasColumnType("int");
        b.Property(x => x.MaxScore).HasColumnName("MaxScore").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UQ_ValidationLevel_Name");
    }
}
