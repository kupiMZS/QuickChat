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

    public AiController(IAiService aiService, ILogger<AiController> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    [HttpPost("smartreply")]
    [EnableRateLimiting("AiRateLimit")]
    public async Task<IActionResult> GetSmartReply([FromBody] SmartReplyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message is required" });
        }

        try
        {
            var reply = await _aiService.GenerateSmartReplyAsync(request.Message);

            if (string.IsNullOrEmpty(reply))
            {
                return StatusCode(503, new { error = "AI service currently unavailable" });
            }

            return Ok(new { reply });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate smart reply");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }
}

public class SmartReplyRequest
{
    public string Message { get; set; } = string.Empty;
}