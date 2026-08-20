using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using QuickChat.Tests.Integration.Fixtures;
using Xunit;

namespace QuickChat.Tests.Integration.Controllers;

public class AuthControllerTests : BaseIntegrationTest
{
    private HttpClient _client => Client;

    public AuthControllerTests(SqlServerFixture fixture) : base(fixture) { }

    [Fact]
    public async Task Register_Should_Return_Success()
    {
        var username = "test_" + Guid.NewGuid().ToString("N")[..8];
        var request = new
        {
            username,
            email = $"{username}@example.com",
            displayName = "Test User",
            password = "Password123!"
        };

        var response = await _client.PostAsJsonAsync("/api/Auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        result.Should().ContainKey("message");
        result?["message"].Should().Be("User registered successfully");
    }

    [Fact]
    public async Task Register_With_Existing_Username_Should_Fail()
    {
        var username = "duplicate_" + Guid.NewGuid().ToString().Substring(0, 8);
        var request = new
        {
            username = username,
            email = "dup@example.com",
            displayName = "Duplicate",
            password = "Password123!"
        };

        await _client.PostAsJsonAsync("/api/Auth/register", request);
        var response = await _client.PostAsJsonAsync("/api/Auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_With_Valid_Credentials_Should_Return_Token()
    {
        var username = "loginuser_" + Guid.NewGuid().ToString().Substring(0, 8);
        var registerRequest = new
        {
            username = username,
            email = $"{username}@example.com",
            displayName = "Login User",
            password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new { username, password = "Password123!" };
        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        result.Should().ContainKey("token");
        result?["token"].Should().NotBeNullOrEmpty();

        var token = new JwtSecurityTokenHandler().ReadJwtToken(result!["token"]);
        token.Claims.Single(claim => claim.Type == "displayName").Value.Should().Be("Login User");
    }

    [Fact]
    public async Task Login_With_Invalid_Password_Should_Return_Unauthorized()
    {
        var username = "wrongpass_" + Guid.NewGuid().ToString().Substring(0, 8);
        var registerRequest = new
        {
            username = username,
            email = $"{username}@example.com",
            displayName = "Wrong Password",
            password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new { username, password = "WrongPassword!" };
        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
