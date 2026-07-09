using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to authenticate a user via GitHub OAuth.
/// Accepts a GitHub authorization code and returns JWT access/refresh tokens.
/// </summary>
public sealed record GitHubOAuthCommand : IRequest<AuthResponse>
{
    public required string Code { get; init; }
}
