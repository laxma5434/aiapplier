using System.Security.Cryptography;
using AIJobCopilot.Application.Interfaces;

namespace AIJobCopilot.Infrastructure.Services;

/// <summary>
/// Generates cryptographically random tokens encoded as Base64url.
/// </summary>
public sealed class TokenGenerator : ITokenGenerator
{
    private const int TokenSizeBytes = 32;

    public string GenerateEmailVerificationToken()
    {
        return GenerateSecureToken();
    }

    public string GeneratePasswordResetToken()
    {
        return GenerateSecureToken();
    }

    private static string GenerateSecureToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(TokenSizeBytes);
        return Base64UrlEncode(bytes);
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
