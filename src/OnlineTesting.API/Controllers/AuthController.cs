using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OnlineTesting.Application.Auth.Commands.Login;
using OnlineTesting.Application.Auth.Commands.Logout;
using OnlineTesting.Application.Auth.Commands.Refresh;
using OnlineTesting.Application.Auth.Commands.Register;
using OnlineTesting.Application.Auth.Commands.GoogleLogin;
using OnlineTesting.Application.Auth.Commands.TelegramLogin;
using OnlineTesting.Application.Auth.Commands.RequestPhoneCode;
using OnlineTesting.Application.Auth.Commands.VerifyPhoneCode;

namespace OnlineTesting.API.Controllers;

[ApiController]
[Route("auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly ISender _mediator;

    public AuthController(ISender mediator)
    {
        _mediator = mediator;
    }

    public record RefreshRequest(string RefreshToken);
    public record LogoutRequest(string RefreshToken);
    public record TelegramRequest(string InitData);
    public record GoogleRequest(string IdToken);
    public record PhoneCodeRequest(string Phone);
    public record PhoneVerifyRequest(string Phone, string Code);

    [HttpPost("register")]
    [EnableRateLimiting("auth-strict")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth-strict")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("auth-normal")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(
        [FromBody] RefreshRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new RefreshCommand(body.RefreshToken), ct);
        return Ok(result);
    }

    [HttpPost("telegram")]
    [EnableRateLimiting("auth-normal")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Telegram(
        [FromBody] TelegramRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new TelegramLoginCommand(body.InitData), ct);
        return Ok(result);
    }

    [HttpPost("google")]
    [EnableRateLimiting("auth-normal")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Google(
        [FromBody] GoogleRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new GoogleLoginCommand(body.IdToken), ct);
        return Ok(result);
    }

    [HttpPost("phone/request-code")]
    [EnableRateLimiting("auth-strict")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestPhoneCode(
        [FromBody] PhoneCodeRequest body, CancellationToken ct)
    {
        // Always 200 — never reveal whether the phone maps to an account.
        await _mediator.Send(new RequestPhoneCodeCommand(body.Phone), ct);
        return Ok();
    }

    [HttpPost("phone/verify-code")]
    [EnableRateLimiting("auth-strict")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> VerifyPhoneCode(
        [FromBody] PhoneVerifyRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new VerifyPhoneCodeCommand(body.Phone, body.Code), ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest body, CancellationToken ct)
    {
        await _mediator.Send(new LogoutCommand(body.RefreshToken), ct);
        return NoContent();
    }
}