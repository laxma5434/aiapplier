using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to reset a user's password using a reset token.
/// </summary>
public sealed record ResetPasswordCommand(
    string Token,
    string NewPassword
) : IRequest<ResetPasswordResult>;

/// <summary>
/// Result returned after password reset attempt.
/// </summary>
public sealed record ResetPasswordResult(
    bool Success,
    string Message
);
