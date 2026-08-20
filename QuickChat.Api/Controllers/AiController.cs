using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QuickChat.Core.Interfaces;

namespace QuickChat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;
    private readonly ILogger<AiController> _logger;
    private readonly bool _aiEnabled;

    public AiController(
        IAiService aiService,
        ILogger<AiController> logger,
        IConfiguration configuration)
    {
        _aiService = aiService;
        _logger = logger;
        _aiEnabled = configuration.GetValue("AiSettings:Enabled", false);
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var available = _aiEnabled &&
            await _aiService.IsAvailableAsync(HttpContext.RequestAborted);
        return Ok(new { enabled = _aiEnabled, available });
    }

    [HttpPost("smartreply")]
    [EnableRateLimiting("AiRateLimit")]
    public async Task<IActionResult> GetSmartReply([FromBody] SmartReplyRequest request)
    {
        if (!_aiEnabled)
        {
            return StatusCode(503, new { error = "AI suggestions are disabled" });
        }

        if (string.IsNullOrWhiteSpace(request.Message) &&
            request.Messages?.Any(item => !string.IsNullOrWhiteSpace(item.Content)) != true)
        {
            return BadRequest(new { error = "A message or conversation context is required" });
        }

        try
        {
            var context = request.Messages?
                .Where(item => !string.IsNullOrWhiteSpace(item.Content))
                .TakeLast(5)
                .Select(item => $"{NormalizeRole(item.Role)} ({Limit(item.Sender, 50)}): {Limit(item.Content, 500)}")
                .ToArray() ?? [];

            if (context.Length == 0)
            {
                context = [$"Incoming: {Limit(request.Message, 500)}"];
            }

            var suggestions = await _aiService.GenerateSmartRepliesAsync(
                context,
                HttpContext.RequestAborted);

            if (suggestions.Count == 0)
            {
                return StatusCode(503, new { error = "AI service currently unavailable" });
            }

            return Ok(new
            {
                reply = suggestions[0].Text,
                suggestions = suggestions.Select(item => new { tone = item.Tone, text = item.Text })
            });
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            return StatusCode(499);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate smart reply");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    private static string NormalizeRole(string? role) =>
        role?.Equals("outgoing", StringComparison.OrdinalIgnoreCase) == true
            ? "You"
            : "Incoming";

    private static string Limit(string? value, int maxLength)
    {
        var normalized = value?.Trim() ?? string.Empty;
        return normalized.Length <= maxLength ? normalized : normalized[..maxLength];
    }
}

public class SmartReplyRequest
{
    public string Message { get; set; } = string.Empty;
    public List<SmartReplyContextMessage>? Messages { get; set; }
}

public class SmartReplyContextMessage
{
    public string Role { get; set; } = "incoming";
    public string Sender { get; set; } = "User";
    public string Content { get; set; } = string.Empty;
}
