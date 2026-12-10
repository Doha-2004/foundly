using System.ComponentModel.DataAnnotations;

namespace Foundly.Api.DTOs.Auth;

public class RegisterRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = null!;

    [Required, StringLength(128, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*\p{Ll})(?=.*\p{Lu})(?=.*\d).+$",
        ErrorMessage = "Password must contain an uppercase letter, a lowercase letter and a digit.")]
    public string Password { get; set; } = null!;

    [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = null!;

    /// <summary>"Talent" or "Founder". Defaults to Talent. Admin cannot be chosen.</summary>
    [RegularExpression(@"^(?i:Talent|Founder)$", ErrorMessage = "Role must be 'Talent' or 'Founder'.")]
    public string? Role { get; set; }
}
