using System.Security.Claims;
using AIJobCopilot.Domain.Entities;

namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Interface for JWT token generation and validation.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generates a JWT access token for the specified user.
    /// </summary>
    string GenerateAccessToken(User user);

    /// <summary>
    /// Generates a cryptographically secure refresh token.
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Extracts the ClaimsPrincipal from an expired access token (for refresh flow).
    /// Returns null if the token structure is invalid.
    /// </summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
