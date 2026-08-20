using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickChat.Core.Entities;
using QuickChat.Core.Interfaces;
using QuickChat.Infrastructure.Data;
using System.Security.Claims;

namespace QuickChat.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IMessageService _messageService;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(
        AppDbContext dbContext,
        IMessageService messageService,
        ILogger<MessagesController> logger)
    {
        _dbContext = dbContext;
        _messageService = messageService;
        _logger = logger;
    }

    [HttpGet("room/{roomId}")]
    public async Task<IActionResult> GetRoomMessages(
        int roomId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue) return Unauthorized();

        // Check if user is in this room
        var isMember = await _dbContext.UserRooms
            .AnyAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);

        if (!isMember)
            return Forbid("You are not a member of this room");

        // Use cached message service
        var result = await _messageService.GetRoomMessagesAsync(roomId, page, pageSize);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest(new { error = "Message content is required" });

        var user = await _dbContext.Users.FindAsync(userId.Value);
        if (user == null)
            return Unauthorized();

        var message = new Message
        {
            Content = request.Content,
            UserId = userId.Value,
            RoomId = request.RoomId,
            SentAt = DateTime.UtcNow
        };

        _dbContext.Messages.Add(message);
        await _dbContext.SaveChangesAsync();

        // Invalidate cache for this room
        await _messageService.InvalidateRoomMessagesAsync(request.RoomId);
        _logger.LogInformation("Cache invalidated for room {RoomId} after new message", request.RoomId);

        return Ok(new
        {
            id = message.Id,
            content = message.Content,
            sentAt = message.SentAt,
            userId = userId.Value,
            userDisplayName = user.DisplayName,
            roomId = request.RoomId
        });
    }

    private async Task<int?> GetUserIdAsync()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("nameid")?.Value
            ?? User.FindFirst("userId")?.Value;

        if (int.TryParse(idClaim, out var userId))
            return userId;

        var username = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value
            ?? User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst("unique_name")?.Value;

        if (string.IsNullOrWhiteSpace(username))
            return null;

        return await _dbContext.Users
            .Where(user => user.UserName == username)
            .Select(user => (int?)user.Id)
            .FirstOrDefaultAsync();
    }
}

public class SendMessageRequest
{
    public int RoomId { get; set; }
    public string Content { get; set; } = string.Empty;
}
