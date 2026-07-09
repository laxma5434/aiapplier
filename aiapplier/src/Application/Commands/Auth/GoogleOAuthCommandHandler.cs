using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Handles Google OAuth login by validating the ID token, creating or linking
/// the user account, and issuing JWT + refresh tokens.
/// </summary>
public sealed class GoogleOAuthCommandHandler : IRequestHandler<GoogleOAuthCommand, AuthResponse>
{
    private const string ProviderName = "google";

    private readonly IAppDbContext _dbContext;
    private readonly IOAuthService _oAuthService;
    private readonly IJwtTokenService _tokenService;

    public GoogleOAuthCommandHandler(
        IAppDbContext dbContext,
        IOAuthService oAuthService,
        IJwtTokenService tokenService)
    {
        _dbContext = dbContext;
        _oAuthService = oAuthService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(GoogleOAuthCommand request, CancellationToken cancellationToken)
    {
        var oAuthUser = await _oAuthService.ValidateGoogleTokenAsync(request.IdToken, cancellationToken);

        var user = await FindOrCreateUserAsync(oAuthUser, cancellationToken);

        // Update last login
        user.LastLoginAt = DateTimeOffset.UtcNow;

        // Generate tokens (identical to email-based login)
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenValue = _tokenService.GenerateRefreshToken();

        // Hash refresh token and store in database
        var refreshTokenHash = HashToken(refreshTokenValue);
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(15)
        };
    }

    private async Task<User> FindOrCreateUserAsync(OAuthUserInfo oAuthUser, CancellationToken ct)
    {
        // First, try to find by OAuth provider + provider ID
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.OAuthProvider == ProviderName && u.OAuthProviderId == oAuthUser.ProviderId, ct);

        if (user is not null)
        {
            return user;
        }

        // Try to find by email (existing user linking their Google account)
        user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == oAuthUser.Email, ct);

        if (user is not null)
        {
            // Link Google OAuth to existing account
            user.OAuthProvider = ProviderName;
            user.OAuthProviderId = oAuthUser.ProviderId;
            user.AvatarUrl ??= oAuthUser.AvatarUrl;
            user.UpdatedAt = DateTimeOffset.UtcNow;
            return user;
        }

        // Create new user with OAuth details, email auto-verified, no password
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Email = oAuthUser.Email,
            FullName = oAuthUser.FullName,
            AvatarUrl = oAuthUser.AvatarUrl,
            EmailVerified = true,
            PasswordHash = null,
            OAuthProvider = ProviderName,
            OAuthProviderId = oAuthUser.ProviderId,
            FailedLoginAttempts = 0,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Users.Add(newUser);
        return newUser;
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
