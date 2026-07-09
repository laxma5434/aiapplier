namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Represents user information retrieved from an OAuth provider.
/// </summary>
public record OAuthUserInfo(string Email, string FullName, string? AvatarUrl, string ProviderId);

/// <summary>
/// Interface for validating OAuth tokens and exchanging authorization codes.
/// </summary>
public interface IOAuthService
{
    /// <summary>
    /// Validates a Google ID token and extracts user information.
    /// </summary>
    Task<OAuthUserInfo> ValidateGoogleTokenAsync(string idToken, CancellationToken ct);

    /// <summary>
    /// Exchanges a GitHub authorization code for an access token and retrieves user information.
    /// </summary>
    Task<OAuthUserInfo> ValidateGitHubCodeAsync(string code, CancellationToken ct);
}
