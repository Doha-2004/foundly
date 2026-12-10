namespace Foundly.Api.Entities;

public class AssessmentAnswer
{
    public int AnswerId { get; set; }
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public int DisplayOrder { get; set; }
    public bool? IsCorrect { get; set; }
    public DateTime? AnsweredAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public AssessmentAttempt Attempt { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public AssessmentAnswerOption? SelectedAnswerOption { get; set; }
    public ICollection<AssessmentAnswerOption> AnswerOptions { get; set; } = [];
}
