namespace Foundly.Api.Entities;

public class PositionSkill
{
    public int PositionId { get; set; }
    public int SkillId { get; set; }
    public int MinScore { get; set; }
    public DateTime CreatedAt { get; set; }

    public ProjectPosition Position { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
