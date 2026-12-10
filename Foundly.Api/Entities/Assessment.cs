namespace Foundly.Api.Entities;

public class Assessment
{
    public int AssessmentId { get; set; }
    public int SkillId { get; set; }
    public int Version { get; set; }
    public string Title { get; set; } = null!;
    public int QuestionCount { get; set; }
    public int TimeLimitMinutes { get; set; }
    public int PassScore { get; set; }
    public int MaxAttempts { get; set; }
    public int RetakeWaitHours { get; set; }
    public int ValidityMonths { get; set; }
    public bool RequireFullscreen { get; set; } = true;
    public bool RequireCamera { get; set; }
    public bool DetectTabSwitch { get; set; } = true;
    public int MaxViolations { get; set; } = 3;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Skill Skill { get; set; } = null!;
    public ICollection<AssessmentQuestion> AssessmentQuestions { get; set; } = [];
    public ICollection<AssessmentAttempt> Attempts { get; set; } = [];
}
