namespace Foundly.Api.Entities;

public class AssessmentAnswerOption
{
    public int AnswerId { get; set; }
    public int OptionId { get; set; }

    public AssessmentAnswer Answer { get; set; } = null!;
    public QuestionOption Option { get; set; } = null!;
    public AssessmentAnswer? SelectedByAnswer { get; set; }
}
