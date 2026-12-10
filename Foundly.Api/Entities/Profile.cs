namespace Foundly.Api.Entities;

public class Profile
{
    public int UserId { get; set; }
    public string? Bio { get; set; }
    public string? PictureUrl { get; set; }
    public string? MainRole { get; set; }
    public byte? ExperienceLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}
