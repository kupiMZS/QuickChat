using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;  // ← Add this for ILogger
using QuickChat.Core.Interfaces;

namespace QuickChat.Infrastructure.Services;

public class OllamaAiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaAiService> _logger;
    private const string OLLAMA_URL = "http://localhost:11434/api/generate";

    public OllamaAiService(HttpClient httpClient, ILogger<OllamaAiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string?> GenerateSmartReplyAsync(string message)
    {
        try
        {
            var request = new
            {
                model = "llama3.2:3b",
                prompt = $"Generate a brief, friendly smart reply (maximum 5 words) to this message: \"{message}\". Only respond with the reply, nothing else.",
                stream = false,
                temperature = 0.7
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(OLLAMA_URL, content);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Ollama returned error: {StatusCode}", response.StatusCode);
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OllamaResponse>(responseJson);

            return result?.response?.Trim() ?? null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to connect to Ollama. Is it running?");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating smart reply");
            return null;
        }
    }
}

public class OllamaResponse
{
    public string response { get; set; } = string.Empty;
}