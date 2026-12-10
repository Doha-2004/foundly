namespace Foundly.Api.Entities;

public class UserSkill
{
    public int UserSkillId { get; set; }
    public int UserId { get; set; }
    public int SkillId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
