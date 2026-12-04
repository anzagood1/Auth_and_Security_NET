using UserValidationApp.Web.Models;

namespace UserValidationApp.Web.Services;

public interface IAuthService
{
    Task<RegistrationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<TokenResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}

public sealed record RegistrationResult(
    TokenResponse? Token,
    bool EmailAlreadyExists,
    IReadOnlyList<string> Errors);
