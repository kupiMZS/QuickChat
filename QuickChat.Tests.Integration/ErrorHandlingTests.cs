using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace QuickChat.Tests.Integration;

public class ErrorHandlingTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ErrorHandlingTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Invalid_Route_Should_Return_404()
    {
        var response = await _client.GetAsync("/api/InvalidRoute");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Invalid_Endpoint_Should_Return_404()
    {
        var response = await _client.GetAsync("/invalid-endpoint");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Register_With_Empty_Request_Should_Return_BadRequest()
    {
        var content = JsonContent.Create(new { });

        var response = await _client.PostAsync("/api/Auth/register", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_With_Invalid_Data_Should_Return_BadRequest()
    {
        var content = JsonContent.Create(new { username = "test" });

        var response = await _client.PostAsync("/api/Auth/register", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetMessages_With_Malformed_Token_Should_Return_Unauthorized()
    {
        _client.DefaultRequestHeaders.Add("Authorization", "Bearer malformed-token-without-dots");

        var response = await _client.GetAsync("/api/Messages/room/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMessages_With_Empty_RoomId_Should_Return_NotFound()
    {
        var response = await _client.GetAsync("/api/Messages/room/");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_To_NonExistent_Endpoint_Should_Return_404()
    {
        var content = JsonContent.Create(new { test = "data" });

        var response = await _client.PostAsync("/api/NonExistent", content);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Register_With_Duplicate_Username_Should_Return_BadRequest()
    {
        var username = "duplicateuser_" + Guid.NewGuid().ToString().Substring(0, 8);
        var request = new
        {
            username = username,
            email = "dup@example.com",
            displayName = "Duplicate User",
            password = "Password123!"
        };

        await _client.PostAsJsonAsync("/api/Auth/register", request);

        var response = await _client.PostAsJsonAsync("/api/Auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_With_Invalid_Password_Should_Return_Unauthorized()
    {
        var username = "testuser_" + Guid.NewGuid().ToString().Substring(0, 8);
        var registerRequest = new
        {
            username = username,
            email = "test@example.com",
            displayName = "Test User",
            password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new { username, password = "WrongPassword!" };

        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}