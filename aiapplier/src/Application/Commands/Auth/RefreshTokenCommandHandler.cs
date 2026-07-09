using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Handles refresh token rotation: validates old token, revokes it, and issues new token pair.
/// </summary>
public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IAppDbContext _dbContext;
    private readonly IJwtTokenService _tokenService;

    public RefreshTokenCommandHandler(IAppDbContext dbContext, IJwtTokenService tokenService)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = HashToken(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

        // Validate: token must exist, not be revoked, and not be expired
        if (storedToken is null || storedToken.RevokedAt.HasValue || storedToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        // Revoke old refresh token
        storedToken.RevokedAt = DateTimeOffset.UtcNow;

        // Generate new access token and refresh token (rotation)
        var user = storedToken.User;
        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

        // Store new refresh token
        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = HashToken(newRefreshTokenValue),
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.RefreshTokens.Add(newRefreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(15)
        };
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
