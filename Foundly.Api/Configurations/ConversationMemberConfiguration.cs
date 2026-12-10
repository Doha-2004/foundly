using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ConversationMemberConfiguration : IEntityTypeConfiguration<ConversationMember>
{
    public void Configure(EntityTypeBuilder<ConversationMember> b)
    {
        b.ToTable("ConversationMember", "dbo");
        b.HasKey(x => new { x.ConversationId, x.UserId }).HasName("PK_ConversationMember");
        b.Property(x => x.ConversationId).HasColumnName("ConversationId").HasColumnType("int");
        b.Property(x => x.UserId).HasColumnName("UserId").HasColumnType("int");
        b.Property(x => x.JoinedAt).HasColumnName("JoinedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Conversation)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_ConversationMember_Conversation");
        b.HasOne(x => x.User)
            .WithMany(x => x.ConversationMemberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_ConversationMember_User");
    }
}
