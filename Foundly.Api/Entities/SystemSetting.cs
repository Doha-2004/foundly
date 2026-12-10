namespace Foundly.Api.Entities;

public class SystemSetting
{
    public string SettingKey { get; set; } = null!;
    public string Value { get; set; } = null!;
    public int? UpdatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? UpdatedByUser { get; set; }
}
