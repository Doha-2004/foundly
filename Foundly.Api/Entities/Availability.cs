namespace Foundly.Api.Entities;

public class Availability
{
    public int AvailabilityId { get; set; }
    public int UserId { get; set; }
    public byte Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}
