namespace Foundly.Api.Entities;

public class QuestionOption
{
    public int OptionId { get; set; }
    public int QuestionId { get; set; }
    public string Text { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public DateTime CreatedAt { get; set; }

    public Question Question { get; set; } = null!;
    public ICollection<AssessmentAnswerOption> AnswerOptions { get; set; } = [];
}
