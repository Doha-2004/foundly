namespace Foundly.Api.Entities;

public class Role
{
    public int RoleId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public ICollection<User> Users { get; set; } = [];
}
