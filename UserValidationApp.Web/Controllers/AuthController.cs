using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using UserValidationApp.Web.Models;
using UserValidationApp.Web.Services;

namespace UserValidationApp.Web.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Creates an account and returns a bearer token.</summary>
    [HttpPost("register")]
    [EndpointSummary("Create an account and issue a bearer token.")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TokenResponse>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(request, cancellationToken);
        if (result.Token is not null)
        {
            return CreatedAtAction(nameof(Me), result.Token);
        }

        if (result.EmailAlreadyExists)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "An account with this email already exists."
            });
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(nameof(RegisterRequest.Password), error);
        }

        return ValidationProblem(ModelState);
    }

    /// <summary>Validates an account's credentials and returns a bearer token.</summary>
    [HttpPost("login")]
    [EndpointSummary("Validate credentials and issue a bearer token.")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var token = await authService.LoginAsync(request, cancellationToken);
        if (token is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid email or password."
            });
        }

        return Ok(token);
    }

    /// <summary>Returns the account identified by the bearer token.</summary>
    [HttpGet("me")]
    [EndpointSummary("Return the account identified by the bearer token.")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me()
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        if (userId is null || email is null)
        {
            return Unauthorized();
        }

        return Ok(new CurrentUserResponse(userId, email));
    }
}
