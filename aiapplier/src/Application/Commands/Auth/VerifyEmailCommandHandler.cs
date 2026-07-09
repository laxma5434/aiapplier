using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Handles email verification by validating the token and activating the user account.
/// Validates: Requirements 1.3, 1.4
/// </summary>
public sealed class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, VerifyEmailResult>
{
    private readonly IAppDbContext _dbContext;

    public VerifyEmailCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<VerifyEmailResult> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(request.Token);

        var verificationToken = await _dbContext.EmailVerificationTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

        if (verificationToken is null)
        {
            throw new BusinessRuleException("Invalid verification token.");
        }

        if (verificationToken.UsedAt.HasValue)
        {
            throw new BusinessRuleException("This verification link has already been used.");
        }

        // Check 24-hour expiry (Requirement 1.4)
        if (verificationToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            throw new BusinessRuleException("This verification link has expired. Please request a new verification email.");
        }

        // Mark token as used and activate the account (Requirement 1.3)
        verificationToken.UsedAt = DateTimeOffset.UtcNow;
        verificationToken.User.EmailVerified = true;
        verificationToken.User.UpdatedAt = DateTimeOffset.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new VerifyEmailResult(true, "Email verified successfully. You can now log in.");
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
