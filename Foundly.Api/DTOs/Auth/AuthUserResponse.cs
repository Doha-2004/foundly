namespace Foundly.Api.DTOs.Auth;

public record AuthUserResponse(
    int UserId,
    string FullName,
    string Email,
    string Role,
    bool IsEmailVerified);
