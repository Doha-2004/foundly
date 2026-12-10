namespace Foundly.Api.Entities;

public class TeamMember
{
    public int TeamMemberId { get; set; }
    public int TeamId { get; set; }
    public int UserId { get; set; }
    public int? PositionId { get; set; }
    public byte Source { get; set; }
    public DateTime JoinedAt { get; set; }
    public DateTime? LeftAt { get; set; }

    public Team Team { get; set; } = null!;
    public User User { get; set; } = null!;
    public ProjectPosition? Position { get; set; }
}
