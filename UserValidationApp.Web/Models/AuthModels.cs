using System.ComponentModel.DataAnnotations;

namespace UserValidationApp.Web.Models;

/// <summary>Credentials and account details for creating a user account.</summary>
public sealed record RegisterRequest
{
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(128, MinimumLength = 12)]
    public required string Password { get; init; }
}

/// <summary>Credentials used to obtain a bearer token.</summary>
public sealed record LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(128)]
    public required string Password { get; init; }
}

/// <summary>A JWT bearer token and its expiration time.</summary>
public sealed record TokenResponse(string AccessToken, DateTimeOffset ExpiresAt);

/// <summary>The authenticated account represented by the bearer token.</summary>
public sealed record CurrentUserResponse(string UserId, string Email);
