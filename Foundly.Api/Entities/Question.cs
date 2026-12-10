namespace Foundly.Api.Entities;

public class Question
{
    public int QuestionId { get; set; }
    public int SkillId { get; set; }
    public string Text { get; set; } = null!;
    public byte Type { get; set; }
    public byte Difficulty { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Skill Skill { get; set; } = null!;
    public ICollection<QuestionOption> Options { get; set; } = [];
    public ICollection<AssessmentQuestion> AssessmentQuestions { get; set; } = [];
    public ICollection<AssessmentAnswer> AssessmentAnswers { get; set; } = [];
}
