using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to refresh an access token using a valid refresh token.
/// </summary>
public sealed record RefreshTokenCommand : IRequest<AuthResponse>
{
    public required string RefreshToken { get; init; }
}
