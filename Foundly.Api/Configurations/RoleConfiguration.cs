using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Role", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Role_Name", "Name IN (N'Talent',N'Founder',N'Admin')");
        });
        b.HasKey(x => x.RoleId).HasName("PK_Role");
        b.Property(x => x.RoleId).HasColumnName("RoleId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.Name).HasColumnName("Name").HasMaxLength(20).IsRequired();
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UQ_Role_Name");
    }
}
