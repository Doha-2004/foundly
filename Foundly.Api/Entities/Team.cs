namespace Foundly.Api.Entities;

public class Team
{
    public int TeamId { get; set; }
    public int ProjectId { get; set; }
    public int FormedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Project Project { get; set; } = null!;
    public User FormedByUser { get; set; } = null!;
    public ICollection<TeamMember> Members { get; set; } = [];
    public Conversation? Conversation { get; set; }
}
