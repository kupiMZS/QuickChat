using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace QuickChat.Tests.Integration.Controllers;

public class MessagesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public MessagesControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetMessages_Without_Token_Should_Return_Unauthorized()
    {
        var response = await _client.GetAsync("/api/Messages/room/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMessages_With_Valid_Token_Should_Return_Ok()
    {
        var username = "msguser_" + Guid.NewGuid().ToString().Substring(0, 8);
        var registerRequest = new
        {
            username = username,
            email = $"{username}@example.com",
            displayName = "Message User",
            password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new { username, password = "Password123!" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        var token = loginResult?["token"];

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var roomResponse = await _client.PostAsJsonAsync("/api/Rooms", new
        {
            name = $"Message Room {Guid.NewGuid():N}"[..32],
            description = "Room created by the message-history integration test",
            isPrivate = false
        });
        roomResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        using var roomJson = JsonDocument.Parse(await roomResponse.Content.ReadAsStringAsync());
        var roomId = roomJson.RootElement.GetProperty("id").GetInt32();

        var response = await _client.GetAsync($"/api/Messages/room/{roomId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var responseJson = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        responseJson.RootElement.GetProperty("data").ValueKind.Should().Be(JsonValueKind.Array);
    }

    [Fact]
    public async Task GetMessages_With_Invalid_Token_Should_Return_Unauthorized()
    {
        _client.DefaultRequestHeaders.Add("Authorization", "Bearer invalid_token");

        var response = await _client.GetAsync("/api/Messages/room/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
