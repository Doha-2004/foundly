namespace Foundly.Api.Entities;

public class Conversation
{
    public int ConversationId { get; set; }
    public int TeamId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Team Team { get; set; } = null!;
    public ICollection<ConversationMember> Members { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
