using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> b)
    {
        b.ToTable("Message", "dbo");
        b.HasKey(x => x.MessageId).HasName("PK_Message");
        b.Property(x => x.MessageId).HasColumnName("MessageId").ValueGeneratedOnAdd().HasColumnType("bigint");
        b.Property(x => x.ConversationId).HasColumnName("ConversationId").HasColumnType("int");
        b.Property(x => x.SenderId).HasColumnName("SenderId").HasColumnType("int");
        b.Property(x => x.Text).HasColumnName("Text").HasMaxLength(1000).IsRequired();
        b.Property(x => x.SentAt).HasColumnName("SentAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.ConversationId, x.SentAt }).HasDatabaseName("IX_Message_Conversation_Sent");
        b.HasOne(x => x.Conversation)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Message_Conversation");
        b.HasOne(x => x.Sender)
            .WithMany(x => x.SentMessages)
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Message_Sender");
    }
}
