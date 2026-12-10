namespace Foundly.Api.Entities;

public class Notification
{
    public int NotificationId { get; set; }
    public int UserId { get; set; }
    public byte Type { get; set; }
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public string? RelatedEntityType { get; set; }
    public int? RelatedEntityId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
