namespace AIJobCopilot.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string? PasswordHash { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? OAuthProvider { get; set; }
    public string? OAuthProviderId { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTimeOffset? LastFailedLoginAt { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<EmailVerificationToken> EmailVerificationTokens { get; set; } = [];
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = [];
    public ICollection<Resume> Resumes { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
    public ICollection<CoverLetter> CoverLetters { get; set; } = [];
    public ICollection<InterviewSession> InterviewSessions { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<ActivityLog> ActivityLogs { get; set; } = [];
    public Settings? Settings { get; set; }
    public ICollection<UserSkill> UserSkills { get; set; } = [];
    public ICollection<BookmarkedJob> BookmarkedJobs { get; set; } = [];
}
