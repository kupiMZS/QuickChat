using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickChat.Infrastructure.Services;

namespace QuickChat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CacheController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ILogger<CacheController> _logger;

    public CacheController(IMessageService messageService, ILogger<CacheController> logger)
    {
        _messageService = messageService;
        _logger = logger;
    }

    [HttpPost("invalidate/{roomId}")]
    public async Task<IActionResult> InvalidateCache(int roomId)
    {
        _logger.LogInformation("🧹 Manually invalidating cache for room {RoomId}", roomId);
        await _messageService.InvalidateCacheAsync(roomId);
        return Ok(new { message = $"Cache invalidated for room {roomId}" });
    }
}
