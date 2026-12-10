namespace Foundly.Api.Entities;

public class User
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PasswordHash { get; set; }
    public string? GoogleId { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsActive { get; set; } = true;
    public int FailedLoginCount { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Role Role { get; set; } = null!;
    public Profile? Profile { get; set; }
    public Availability? Availability { get; set; }
    public ICollection<UserSkill> UserSkills { get; set; } = [];
    public ICollection<Project> OwnedProjects { get; set; } = [];
    public ICollection<Team> FormedTeams { get; set; } = [];
    public ICollection<TeamMember> TeamMemberships { get; set; } = [];
    public ICollection<Application> TalentApplications { get; set; } = [];
    public ICollection<Application> FounderApplications { get; set; } = [];
    public ICollection<Invitation> TalentInvitations { get; set; } = [];
    public ICollection<Invitation> FounderInvitations { get; set; } = [];
    public ICollection<AssessmentAttempt> AssessmentAttempts { get; set; } = [];
    public ICollection<AssessmentAttempt> ReviewedAttempts { get; set; } = [];
    public ICollection<SkillValidation> SkillValidations { get; set; } = [];
    public ICollection<ConversationMember> ConversationMemberships { get; set; } = [];
    public ICollection<Message> SentMessages { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<EmailVerificationToken> EmailVerificationTokens { get; set; } = [];
    public ICollection<SystemSetting> UpdatedSettings { get; set; } = [];
    public ICollection<AuditLog> AuditLogs { get; set; } = [];
}
