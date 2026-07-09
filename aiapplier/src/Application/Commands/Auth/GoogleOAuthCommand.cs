using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to authenticate a user via Google OAuth.
/// Accepts a Google ID token and returns JWT access/refresh tokens.
/// </summary>
public sealed record GoogleOAuthCommand : IRequest<AuthResponse>
{
    public required string IdToken { get; init; }
}
