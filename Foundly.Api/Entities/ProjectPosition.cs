namespace Foundly.Api.Entities;

public class ProjectPosition
{
    public int PositionId { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = null!;
    public byte MinExperience { get; set; }
    public byte RequiredAvailability { get; set; } = 1;
    public int Openings { get; set; }
    public int FilledCount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Project Project { get; set; } = null!;
    public ICollection<PositionSkill> PositionSkills { get; set; } = [];
    public ICollection<TeamMember> TeamMembers { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
    public ICollection<Invitation> Invitations { get; set; } = [];
}
