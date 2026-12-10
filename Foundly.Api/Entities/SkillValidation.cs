namespace Foundly.Api.Entities;

public class SkillValidation
{
    public int ValidationId { get; set; }
    public int UserId { get; set; }
    public int SkillId { get; set; }
    public int AttemptId { get; set; }
    public int Score { get; set; }
    public int ValidationLevelId { get; set; }
    public DateTime ValidatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public byte Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
    public AssessmentAttempt Attempt { get; set; } = null!;
    public ValidationLevel ValidationLevel { get; set; } = null!;
}
