using Foundly.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foundly.Api.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> b)
    {
        b.ToTable("Conversation", "dbo");
        b.HasKey(x => x.ConversationId).HasName("PK_Conversation");
        b.Property(x => x.ConversationId).HasColumnName("ConversationId").ValueGeneratedOnAdd().HasColumnType("int");
        b.Property(x => x.TeamId).HasColumnName("TeamId").HasColumnType("int");
        b.Property(x => x.CreatedAt).HasColumnName("CreatedAt").HasColumnType("datetime2").HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => x.TeamId).IsUnique().HasDatabaseName("UQ_Conversation_Team");
        b.HasOne(x => x.Team)
            .WithOne(x => x.Conversation)
            .HasForeignKey<Conversation>(x => x.TeamId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Conversation_Team");
    }
}
