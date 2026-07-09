using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Handles password reset: validates the token, updates the password hash,
/// and revokes all existing refresh tokens for the user.
/// Validates: Requirement 1.10
/// </summary>
public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ResetPasswordResult>
{
    private readonly IAppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public ResetPasswordCommandHandler(
        IAppDbContext dbContext,
        IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<ResetPasswordResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(request.Token);

        var resetToken = await _dbContext.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

        if (resetToken is null)
        {
            throw new BusinessRuleException("Invalid or expired password reset token.");
        }

        // Validate token is not already used
        if (resetToken.UsedAt is not null)
        {
            throw new BusinessRuleException("Invalid or expired password reset token.");
        }

        // Validate token is not expired (1-hour expiry)
        if (resetToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            throw new BusinessRuleException("Invalid or expired password reset token.");
        }

        // Mark token as used
        resetToken.UsedAt = DateTimeOffset.UtcNow;

        // Update user's password hash
        resetToken.User.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        resetToken.User.UpdatedAt = DateTimeOffset.UtcNow;

        // Revoke ALL user's refresh tokens (Requirement 1.10)
        var activeRefreshTokens = await _dbContext.RefreshTokens
            .Where(rt => rt.UserId == resetToken.UserId && rt.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var refreshToken in activeRefreshTokens)
        {
            refreshToken.RevokedAt = DateTimeOffset.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ResetPasswordResult(true, "Password has been reset successfully.");
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
