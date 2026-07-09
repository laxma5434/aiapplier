using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to initiate a password reset flow.
/// </summary>
public sealed record ForgotPasswordCommand(
    string Email
) : IRequest<ForgotPasswordResult>;

/// <summary>
/// Result returned after forgot-password request (always generic).
/// </summary>
public sealed record ForgotPasswordResult(
    string Message
);
