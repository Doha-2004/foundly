namespace Foundly.Api.Entities;

public class AttemptViolation
{
    public int ViolationId { get; set; }
    public int AttemptId { get; set; }
    public byte Type { get; set; }
    public DateTime OccurredAt { get; set; }

    public AssessmentAttempt Attempt { get; set; } = null!;
}
