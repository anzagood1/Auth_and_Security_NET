using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using UserValidationApp.Web.Models;

namespace UserValidationApp.Web.Tests;

[TestFixture]
public sealed class AuthAuthorizationTests
{
    private AuthApiFactory? _factory;
    private HttpClient? _client;

    [OneTimeSetUp]
    public void SetUp()
    {
        _factory = new AuthApiFactory();
        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
        _factory?.RestoreEnvironment();
    }

    [TestCase("known@example.com", "Wrong!Password123")]
    [TestCase("missing@example.com", "Correct!Password123")]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized(
        string email,
        string password)
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest { Email = email, Password = password });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Login_WithMalformedPayload_ReturnsBadRequest()
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "not-an-email", password = string.Empty });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Login_WithValidCredentials_ReturnsOk()
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest { Email = "known@example.com", Password = "Correct!Password123" });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task AdminRoute_WithoutBearerToken_ReturnsUnauthorized()
    {
        using var response = await Client.GetAsync("/api/admin");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task AdminRoute_WithUserRole_ReturnsForbidden()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin");
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            AuthApiFactory.CreateToken("user"));

        using var response = await Client.SendAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task AdminRoute_WithAdminRole_ReturnsOk()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin");
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            AuthApiFactory.CreateToken("admin"));

        using var response = await Client.SendAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    private HttpClient Client =>
        _client ?? throw new InvalidOperationException("The test client has not been initialized.");
}
