using System.Net;
using FluentAssertions;
using Xunit;

namespace QuickChat.Tests.Integration;

public class HealthCheckTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthCheckTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Endpoint_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Healthy");
        content.Should().Contain("version");
    }

    [Fact]
    public async Task Detailed_Health_Endpoint_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/api/health/detailed");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Healthy");
        content.Should().Contain("database");
    }

    [Fact]
    public async Task OpenAPI_Endpoint_Should_Return_Json()
    {
        var response = await _client.GetAsync("/openapi/v1.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var contentType = response.Content.Headers.ContentType?.MediaType;
        contentType.Should().Contain("json");
    }

    [Fact]
    public async Task Scalar_Endpoint_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/scalar/v1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var contentType = response.Content.Headers.ContentType?.MediaType;
        contentType.Should().Contain("html");
    }

    [Fact]
    public async Task Root_Endpoint_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("QuickChat API");
        content.Should().Contain("documentation");
    }
}