using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Handles forgot-password: generates a reset token (1-hour expiry) and sends an email.
/// Always returns a generic success message regardless of whether the email exists.
/// Validates: Requirements 1.8, 1.9
/// </summary>
public sealed class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ForgotPasswordResult>
{
    private const string GenericMessage = "If an account with that email exists, we have sent a password reset link.";

    private readonly IAppDbContext _dbContext;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IEmailService _emailService;

    public ForgotPasswordCommandHandler(
        IAppDbContext dbContext,
        ITokenGenerator tokenGenerator,
        IEmailService emailService)
    {
        _dbContext = dbContext;
        _tokenGenerator = tokenGenerator;
        _emailService = emailService;
    }

    public async Task<ForgotPasswordResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            // Requirement 1.9: Don't reveal whether the email exists
            return new ForgotPasswordResult(GenericMessage);
        }

        // Generate reset token, hash it, and store with 1-hour expiry (Requirement 1.8)
        var rawToken = _tokenGenerator.GeneratePasswordResetToken();
        var tokenHash = HashToken(rawToken);

        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.PasswordResetTokens.Add(resetToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Send password reset email
        await _emailService.SendPasswordResetEmailAsync(user.Email, rawToken, cancellationToken);

        return new ForgotPasswordResult(GenericMessage);
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
