namespace AIJobCopilot.Application.Commands.Auth;

/// <summary>
/// Response DTO for authentication operations (login, refresh).
/// </summary>
public sealed record AuthResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}
