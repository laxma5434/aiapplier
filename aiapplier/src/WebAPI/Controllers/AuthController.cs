using AIJobCopilot.Application.Commands.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AIJobCopilot.WebAPI.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registers a new user account and sends a verification email.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterCommandResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Verifies a user's email address using the token from the verification link.
    /// </summary>
    [HttpGet("verify-email/{token}")]
    [ProducesResponseType(typeof(VerifyEmailResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromRoute] string token, CancellationToken ct)
    {
        var result = await _mediator.Send(new VerifyEmailCommand(token), ct);
        return Ok(result);
    }

    /// <summary>
    /// Initiates a password reset flow by sending a reset link email.
    /// Returns a generic success message regardless of whether the email exists.
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ForgotPasswordResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Resets a user's password using a valid reset token.
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ResetPasswordResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Authenticates a user via Google OAuth. Creates or links the account and issues tokens.
    /// </summary>
    [HttpPost("oauth/google")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GoogleOAuth([FromBody] GoogleOAuthCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Authenticates a user via GitHub OAuth. Creates or links the account and issues tokens.
    /// </summary>
    [HttpPost("oauth/github")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GitHubOAuth([FromBody] GitHubOAuthCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }
}
