using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to verify a user's email address using a verification token.
/// </summary>
public sealed record VerifyEmailCommand(string Token) : IRequest<VerifyEmailResult>;

/// <summary>
/// Result returned after email verification attempt.
/// </summary>
public sealed record VerifyEmailResult(bool Success, string Message);
