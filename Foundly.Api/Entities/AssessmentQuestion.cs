namespace Foundly.Api.Entities;

public class AssessmentQuestion
{
    public int AssessmentId { get; set; }
    public int QuestionId { get; set; }
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public DateTime CreatedAt { get; set; }

    public Assessment Assessment { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
