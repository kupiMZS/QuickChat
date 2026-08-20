using System.Net;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using QuickChat.Infrastructure.Services;
using Xunit;

namespace QuickChat.Tests.Integration.Services;

public class OllamaAiServiceTests
{
    [Theory]
    [InlineData("  \"Yes, I'd be happy to!\"  ", "Yes, I'd be happy to!")]
    [InlineData("“That sounds great!”", "That sounds great!")]
    [InlineData("I'll check and let you know.", "I'll check and let you know.")]
    public async Task GenerateSmartReplyAsync_NormalizesWrappingQuotes(
        string ollamaReply,
        string expectedReply)
    {
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    $$"""{"response":{{System.Text.Json.JsonSerializer.Serialize(ollamaReply)}}}""",
                    Encoding.UTF8,
                    "application/json")
            });
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:11434/")
        };
        var service = new OllamaAiService(
            httpClient,
            NullLogger<OllamaAiService>.Instance);

        var reply = await service.GenerateSmartReplyAsync("Can you join tomorrow?");

        reply.Should().Be(expectedReply);
    }

    [Fact]
    public async Task GenerateSmartRepliesAsync_ParsesThreeToneOptions()
    {
        const string ollamaReply = """
            Friendly: "I'd love to join you!"
            Concise: Yes, what time?
            Professional: Thank you; I would be happy to attend.
            """;
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    $$"""{"response":{{System.Text.Json.JsonSerializer.Serialize(ollamaReply)}}}""",
                    Encoding.UTF8,
                    "application/json")
            });
        var service = new OllamaAiService(
            new HttpClient(handler) { BaseAddress = new Uri("http://localhost:11434/") },
            NullLogger<OllamaAiService>.Instance);

        var suggestions = await service.GenerateSmartRepliesAsync(
            ["Incoming (Alice): Would you like to join tomorrow?"]);

        suggestions.Should().HaveCount(3);
        suggestions.Select(item => item.Tone).Should()
            .Equal("Friendly", "Concise", "Professional");
        suggestions[0].Text.Should().Be("I'd love to join you!");
    }

    private sealed class StubHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(response);
        }
    }
}
