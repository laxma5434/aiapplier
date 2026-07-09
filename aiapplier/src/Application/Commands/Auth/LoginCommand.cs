using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to authenticate a user with email/password credentials.
/// </summary>
public sealed record LoginCommand : IRequest<AuthResponse>
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}
