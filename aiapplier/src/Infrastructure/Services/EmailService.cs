using AIJobCopilot.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIJobCopilot.Infrastructure.Services;

/// <summary>
/// Placeholder email service that logs email sends.
/// A real implementation would use an SMTP provider (SendGrid, SES, etc.).
/// </summary>
public sealed class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendVerificationEmailAsync(string toEmail, string userName, string verificationToken, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Sending verification email to {Email} for user {UserName}. Token: {Token}",
            toEmail, userName, verificationToken);

        return Task.CompletedTask;
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string resetToken, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Sending password reset email to {Email}. Token: {Token}",
            toEmail, resetToken);

        return Task.CompletedTask;
    }

    public Task SendLockoutNotificationEmailAsync(string toEmail, string userName, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Sending lockout notification email to {Email} for user {UserName}.",
            toEmail, userName);

        return Task.CompletedTask;
    }
}
