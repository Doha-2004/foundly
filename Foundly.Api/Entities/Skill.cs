namespace Foundly.Api.Entities;

public class Skill
{
    public int SkillId { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<UserSkill> UserSkills { get; set; } = [];
    public ICollection<Assessment> Assessments { get; set; } = [];
    public ICollection<Question> Questions { get; set; } = [];
    public ICollection<PositionSkill> PositionSkills { get; set; } = [];
    public ICollection<SkillValidation> SkillValidations { get; set; } = [];
}
