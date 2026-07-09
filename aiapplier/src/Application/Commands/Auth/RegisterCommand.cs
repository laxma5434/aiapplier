using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to register a new user account.
/// </summary>
public sealed record RegisterCommand(
    string Email,
    string Password,
    string FullName
) : IRequest<RegisterCommandResult>;

/// <summary>
/// Result returned after successful registration.
/// </summary>
public sealed record RegisterCommandResult(
    Guid UserId,
    string Message
);
