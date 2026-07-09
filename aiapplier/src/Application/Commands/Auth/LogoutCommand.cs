using MediatR;

namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Command to logout by revoking the user's refresh token.
/// </summary>
public sealed record LogoutCommand : IRequest<Unit>
{
    public required string RefreshToken { get; init; }
}
