using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using UserValidationApp.Web.Models;
using UserValidationApp.Web.Services;

namespace UserValidationApp.Web.Tests;

internal sealed class AuthApiFactory : WebApplicationFactory<Program>
{
    internal const string Issuer = "AuthApiTests";
    internal const string Audience = "AuthApiTests.Client";
    internal const string SigningKey = "auth-api-tests-signing-key-at-least-32-bytes";

    private readonly Dictionary<string, string?> _originalEnvironment = new()
    {
        ["ConnectionStrings__DefaultConnection"] = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
        ["Jwt__Issuer"] = Environment.GetEnvironmentVariable("Jwt__Issuer"),
        ["Jwt__Audience"] = Environment.GetEnvironmentVariable("Jwt__Audience"),
        ["Jwt__SigningKey"] = Environment.GetEnvironmentVariable("Jwt__SigningKey"),
        ["Jwt__AccessTokenMinutes"] = Environment.GetEnvironmentVariable("Jwt__AccessTokenMinutes")
    };

    public AuthApiFactory()
    {
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection",
            "Server=localhost;Database=AuthApiTests;User=root;Password=test");
        Environment.SetEnvironmentVariable("Jwt__Issuer", Issuer);
        Environment.SetEnvironmentVariable("Jwt__Audience", Audience);
        Environment.SetEnvironmentVariable("Jwt__SigningKey", SigningKey);
        Environment.SetEnvironmentVariable("Jwt__AccessTokenMinutes", "15");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton<IAuthService, TestAuthService>();
        });
    }

    internal void RestoreEnvironment()
    {
        foreach (var setting in _originalEnvironment)
        {
            Environment.SetEnvironmentVariable(setting.Key, setting.Value);
        }
    }

    internal static string CreateToken(string role)
    {
        var claims = new[]
        {
            new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, "test-user"),
            new System.Security.Claims.Claim(JwtRegisteredClaimNames.Email, "test@example.com"),
            new System.Security.Claims.Claim("role", role)
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private sealed class TestAuthService : IAuthService
    {
        public Task<RegistrationResult> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new RegistrationResult(null, false, ["Registration is not used in these tests."]));

        public Task<TokenResponse?> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken)
        {
            TokenResponse? result = request.Email == "known@example.com" &&
                                    request.Password == "Correct!Password123"
                ? new TokenResponse("test-token", DateTimeOffset.UtcNow.AddMinutes(15))
                : null;

            return Task.FromResult(result);
        }
    }
}
