# UserValidationApp.Web

An ASP.NET Core MVC application with MySQL-backed ASP.NET Core Identity, BCrypt password hashing, JWT bearer authentication, and role-based API access.

## Requirements

- .NET 11 SDK
- MySQL 8.0
- `dotnet-ef` 9.0.23 for applying EF Core migrations

The project targets `net11.0`. EF Core and the Pomelo MySQL provider are version 9 because Pomelo 9.0.0 is the provider version used by this project.

## Configuration

Set a MySQL connection string and a private JWT signing key before running the application. The signing key must contain at least 32 UTF-8 bytes. Do not commit real credentials or signing keys.

In PowerShell, configure the database connection for the current session:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=UserValidationDb;User=root;Password=REPLACE_WITH_YOUR_PASSWORD;'
```

Generate a random signing key for the current session:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$env:Jwt__SigningKey = [Convert]::ToBase64String($bytes)
$rng.Dispose()
```

The default issuer, audience, and token lifetime are in `appsettings.json`. Environment variables can override them using `Jwt__Issuer`, `Jwt__Audience`, and `Jwt__AccessTokenMinutes`. Token lifetime must be between 1 and 60 minutes.

## Database setup

Install the matching EF Core CLI tool if it is not already installed:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.23
```

From this directory, apply the Identity schema and seeded `admin`/`user` roles:

```powershell
dotnet ef database update --project .\UserValidationApp.Web.csproj
```

## Run the application

```powershell
dotnet restore .\UserValidationApp.Web.csproj
dotnet run --project .\UserValidationApp.Web.csproj
```

The signing key and database connection must be configured in the same shell used to run the application.

## Authentication and authorization API

| Method | Route | Access | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Creates an account, assigns the `user` role, and returns a JWT |
| `POST` | `/api/auth/login` | Public | Validates credentials and returns a JWT |
| `GET` | `/api/auth/me` | Authenticated | Returns the account identified by the bearer token |
| `GET` | `/api/admin` | `admin` role | Admin-only placeholder; writes `admin route` to the console |

Example registration request:

```json
{
  "email": "user@example.com",
  "password": "ChangeThis!Password123"
}
```

Passwords must be at least 12 characters and satisfy the configured Identity complexity requirements. Passwords are hashed with BCrypt.Net-Next using work factor 12 and enhanced hashing. Five failed login attempts trigger a 15-minute lockout.

Send the returned token to protected routes as:

```text
Authorization: Bearer <access-token>
```

New accounts receive the `user` role. The `admin` role is seeded by the migration, but no public role-promotion endpoint exists; grant admin access only through a trusted operator process. Authenticated users without the required role receive `403 Forbidden`; unauthenticated requests receive `401 Unauthorized`.

The development OpenAPI document is available at `/openapi/v1.json`. The [Auth.http](./Auth.http) file contains sample requests.

## Tests

From this directory, run:

```powershell
dotnet test ..\UserValidationApp.Web.Tests\UserValidationApp.Web.Tests.csproj
```

The NUnit integration tests cover invalid login responses, malformed login data, unauthenticated access, and authorization for `user` and `admin` role tokens. They use a test authentication service and do not require a MySQL instance.

## Continuous integration

The [GitHub Actions workflow](../.github/workflows/ci.yml) runs restore, a Release build, and the test suite on pushes and pull requests. It uses the .NET 11 SDK.
