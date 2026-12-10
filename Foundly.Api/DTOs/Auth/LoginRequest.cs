using System.ComponentModel.DataAnnotations;

namespace Foundly.Api.DTOs.Auth;

public class LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = null!;

    [Required, StringLength(128)]
    public string Password { get; set; } = null!;
}
