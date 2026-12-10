namespace Foundly.Api.Entities;

public class ValidationLevel
{
    public int ValidationLevelId { get; set; }
    public string Name { get; set; } = null!;
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<SkillValidation> SkillValidations { get; set; } = [];
}
