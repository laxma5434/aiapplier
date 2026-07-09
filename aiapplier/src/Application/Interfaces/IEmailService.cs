namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Abstraction for sending emails (verification, password reset, notifications).
/// </summary>
public interface IEmailService
{
    Task SendVerificationEmailAsync(string toEmail, string userName, string verificationToken, CancellationToken ct = default);
    Task SendPasswordResetEmailAsync(string toEmail, string resetToken, CancellationToken ct = default);
    Task SendLockoutNotificationEmailAsync(string toEmail, string userName, CancellationToken ct = default);
}
