using Foundly.Api.DTOs.Auth;

namespace Foundly.Api.Services;

public enum AuthStatus
{
    Success,
    EmailTaken,
    RoleUnavailable,
    InvalidCredentials,
    AccountDisabled,
    LockedOut
}

public record AuthResult(AuthStatus Status, AuthUserResponse? User = null);

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<AuthResult> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct);
}
