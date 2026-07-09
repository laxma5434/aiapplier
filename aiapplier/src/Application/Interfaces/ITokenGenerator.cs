namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Abstraction for generating cryptographically secure tokens.
/// </summary>
public interface ITokenGenerator
{
    /// <summary>
    /// Generates a secure token for email verification.
    /// </summary>
    string GenerateEmailVerificationToken();

    /// <summary>
    /// Generates a secure token for password reset.
    /// </summary>
    string GeneratePasswordResetToken();
}
