using Foundly.Api.Data;
using Foundly.Api.DTOs.Auth;
using Foundly.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Foundly.Api.Services;

public class AuthService : IAuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly FoundlyDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(FoundlyDbContext db, IPasswordHasher<User> hasher, ILogger<AuthService> logger)
    {
        _db = db;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            return new AuthResult(AuthStatus.EmailTaken);

        var roleName = string.IsNullOrWhiteSpace(request.Role)
            ? "Talent"
            : char.ToUpperInvariant(request.Role[0]) + request.Role[1..].ToLowerInvariant();

        var role = await _db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Name == roleName, ct);
        if (role is null)
            return new AuthResult(AuthStatus.RoleUnavailable);

        var now = DateTime.UtcNow;
        var user = new User
        {
            RoleId = role.RoleId,
            FullName = request.FullName.Trim(),
            Email = email,
            IsEmailVerified = false,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            Profile = new Profile { CreatedAt = now, UpdatedAt = now } // empty profile (SRS FR-001)
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Concurrent registration with the same email.
            return new AuthResult(AuthStatus.EmailTaken);
        }

        return new AuthResult(AuthStatus.Success, ToResponse(user, role.Name));
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null || user.PasswordHash is null)
        {
            // Spend comparable time so response timing does not reveal whether the email exists.
            _hasher.VerifyHashedPassword(DummyUser, DummyHash, request.Password);
            return new AuthResult(AuthStatus.InvalidCredentials);
        }

        var now = DateTime.UtcNow;
        if (user.LockoutEnd is { } lockoutEnd && lockoutEnd > now)
            return new AuthResult(AuthStatus.LockedOut);

        var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            user.FailedLoginCount++;
            var locked = user.FailedLoginCount >= MaxFailedAttempts;
            if (locked)
            {
                user.LockoutEnd = now.Add(LockoutDuration);
                user.FailedLoginCount = 0;
            }
            user.UpdatedAt = now;
            await _db.SaveChangesAsync(ct);
            return new AuthResult(locked ? AuthStatus.LockedOut : AuthStatus.InvalidCredentials);
        }

        if (!user.IsActive)
            return new AuthResult(AuthStatus.AccountDisabled);

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = _hasher.HashPassword(user, request.Password);

        user.FailedLoginCount = 0;
        user.LockoutEnd = null;
        user.UpdatedAt = now;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.UserId,
            Action = "UserLogin",
            EntityType = "User",
            EntityId = user.UserId,
            IpAddress = ipAddress is { Length: <= 45 } ? ipAddress : null,
            CreatedAt = now
        });
        await _db.SaveChangesAsync(ct);

        return new AuthResult(AuthStatus.Success, ToResponse(user, user.Role.Name));
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static AuthUserResponse ToResponse(User u, string role) =>
        new(u.UserId, u.FullName, u.Email, role, u.IsEmailVerified);

    private static readonly User DummyUser = new();
    private static readonly string DummyHash =
        new PasswordHasher<User>().HashPassword(DummyUser, Guid.NewGuid().ToString("N"));
}
