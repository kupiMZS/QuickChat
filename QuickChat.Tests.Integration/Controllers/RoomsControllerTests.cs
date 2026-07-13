using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace QuickChat.Tests.Integration.Controllers;

public class RoomsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public RoomsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRooms_Without_Token_Should_Return_Unauthorized()
    {
        var response = await _client.GetAsync("/api/Rooms");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetRooms_With_Token_Should_Return_Ok()
    {
        var username = "roomsuser_" + Guid.NewGuid().ToString().Substring(0, 8);
        var registerRequest = new
        {
            username = username,
            email = $"{username}@example.com",
            displayName = "Rooms User",
            password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new { username, password = "Password123!" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        var token = loginResult?["token"];

        _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        var response = await _client.GetAsync("/api/Rooms");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var rooms = await response.Content.ReadFromJsonAsync<List<object>>();
        rooms.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateRoom_Without_Token_Should_Return_Unauthorized()
    {
        var newRoom = new { name = "TestRoom", description = "Test", isPrivate = false };
        var response = await _client.PostAsJsonAsync("/api/Rooms", newRoom);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}