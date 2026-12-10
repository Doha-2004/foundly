namespace Foundly.Api.Entities;

public class Project
{
    public int ProjectId { get; set; }
    public int OwnerId { get; set; }
    public string Title { get; set; } = null!;
    public string PublicSummary { get; set; } = null!;
    public string? PrivateDetails { get; set; }
    public int TeamSize { get; set; }
    public byte Status { get; set; } = 1;
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<ProjectPosition> Positions { get; set; } = [];
    public Team? Team { get; set; }
}
