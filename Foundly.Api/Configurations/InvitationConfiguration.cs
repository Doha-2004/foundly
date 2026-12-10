using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> b)
    {
        b.ToTable("Invitation", "dbo", t =>
        {
            t.HasCheckConstraint("CK_Invitation_Status", "Status BETWEEN 1 AND 5");
        });
        b.HasKey(x => x.InvitationId).HasName("PK_Invitation");
        b.Property(x => x.InvitationId).HasColumnName("InvitationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.PositionId).HasColumnName("PositionId").HasColumnType("int");
        b.Property(x => x.TalentId).HasColumnName("TalentId").HasColumnType("int");
        b.Property(x => x.FounderId).HasColumnName("FounderId").HasColumnType("int");
        b.Property(x => x.Message).HasColumnName("Message").HasMaxLength(500);
        b.Property(x => x.Status).HasColumnName("Status").HasColumnType("tinyint").HasDefaultValue((byte)1);
        b.Property(x => x.ExpiresAt).HasColumnName("ExpiresAt").HasColumnType("datetime2");
        b.Property(x => x.RespondedAt).HasColumnName("RespondedAt").HasColumnType("datetime2");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.TalentId, x.Status, x.ExpiresAt }).HasDatabaseName("IX_Invitation_Talent_Status_Expiry");
        b.HasOne(x => x.Position)
            .WithMany(x => x.Invitations)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Invitation_Position");
        b.HasOne(x => x.Talent)
            .WithMany(x => x.TalentInvitations)
            .HasForeignKey(x => x.TalentId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Invitation_Talent");
        b.HasOne(x => x.Founder)
            .WithMany(x => x.FounderInvitations)
            .HasForeignKey(x => x.FounderId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Invitation_Founder");
    }
}
