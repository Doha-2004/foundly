namespace Foundly.Api.Entities;

public class Application
{
    public int ApplicationId { get; set; }
    public int PositionId { get; set; }
    public int TalentId { get; set; }
    public int FounderId { get; set; }
    public string? Message { get; set; }
    public byte Status { get; set; } = 1;
    public DateTime? DecidedAt { get; set; }
    public string? DecisionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ProjectPosition Position { get; set; } = null!;
    public User Talent { get; set; } = null!;
    public User Founder { get; set; } = null!;
}
