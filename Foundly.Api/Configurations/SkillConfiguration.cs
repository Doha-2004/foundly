using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> b)
    {
        b.ToTable("Skill", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Skill_Category", "Category IN (N'Technical',N'Non-technical')");
        });
        b.HasKey(x => x.SkillId).HasName("PK_Skill");
        b.Property(x => x.SkillId).HasColumnName("SkillId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100).IsRequired();
        b.Property(x => x.Category).HasColumnName("Category").HasMaxLength(50).IsRequired();
        b.Property(x => x.Description).HasColumnName("Description").HasMaxLength(500);
        b.Property(x => x.IsActive).HasColumnName("IsActive").HasColumnType("bit").HasDefaultValue(true);
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UQ_Skill_Name");
    }
}
