using System.Text;
using System.Text.Json;
using QuickChat.Tests.Integration.Fixtures;
using Xunit;

namespace QuickChat.Tests.Integration;

[Collection("Integration")]
public class AuthTests : BaseIntegrationTest
{
    public AuthTests(SqlServerFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task RegisterAndLogin_ShouldSucceed()
    {
        // Arrange
        var registerRequest = new
        {
            username = "testuser",
            email = "test@example.com",
            displayName = "Test User",
            password = "Password123!"
        };

        var json = JsonSerializer.Serialize(registerRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act - Register
        var registerResponse = await Client.PostAsync("/api/Auth/register", content);
        
        // Assert - Register
        Assert.Equal(System.Net.HttpStatusCode.OK, registerResponse.StatusCode);

        // Act - Login
        var loginRequest = new
        {
            username = "testuser",
            password = "Password123!"
        };
        var loginJson = JsonSerializer.Serialize(loginRequest);
        var loginContent = new StringContent(loginJson, Encoding.UTF8, "application/json");

        var loginResponse = await Client.PostAsync("/api/Auth/login", loginContent);

        // Assert - Login
        Assert.Equal(System.Net.HttpStatusCode.OK, loginResponse.StatusCode);
        
        var loginResult = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(
            await loginResponse.Content.ReadAsStreamAsync());
        
        Assert.NotNull(loginResult);
        Assert.Contains("token", loginResult.Keys);
        Assert.NotEmpty(loginResult["token"]);
    }
}