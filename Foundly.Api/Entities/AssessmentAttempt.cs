namespace Foundly.Api.Entities;

public class AssessmentAttempt
{
    public int AttemptId { get; set; }
    public int UserId { get; set; }
    public int AssessmentId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime DeadlineAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public byte Status { get; set; } = 1;
    public int? Score { get; set; }
    public bool? Passed { get; set; }
    public int ViolationCount { get; set; }
    public int? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Assessment Assessment { get; set; } = null!;
    public User? Reviewer { get; set; }
    public ICollection<AttemptViolation> Violations { get; set; } = [];
    public ICollection<AssessmentAnswer> Answers { get; set; } = [];
    public SkillValidation? SkillValidation { get; set; }
}
