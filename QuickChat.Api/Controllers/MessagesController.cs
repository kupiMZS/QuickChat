using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace QuickChat.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(AppDbContext dbContext, ILogger<MessagesController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get messages for a specific room with pagination
    /// </summary>
    /// <param name="roomId">The room ID</param>
    /// <param name="page">Page number (starts at 1)</param>
    /// <param name="pageSize">Number of messages per page (max 100)</param>
    [HttpGet("room/{roomId}")]
    public async Task<IActionResult> GetRoomMessages(int roomId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        // Validate room exists
        var roomExists = await _dbContext.Rooms.AnyAsync(r => r.Id == roomId);
        if (!roomExists)
            return NotFound(new { error = $"Room {roomId} does not exist" });

        // Check if user is in this room
        var isMember = await _dbContext.UserRooms
            .AnyAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);
        
        if (!isMember)
            return Forbid("You are not a member of this room");

        // Validate pagination
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        // Get total count for pagination metadata
        var totalCount = await _dbContext.Messages
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .CountAsync();

        // Get messages with pagination
        var messages = await _dbContext.Messages
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(m => m.User)
            .Select(m => new
            {
                m.Id,
                m.Content,
                m.SentAt,
                m.UserId,
                UserDisplayName = m.User.DisplayName,
                m.RoomId
            })
            .OrderBy(m => m.SentAt) // Return in chronological order
            .ToListAsync();

        // Build response with pagination metadata
        var response = new
        {
            Data = messages,
            Pagination = new
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                HasNextPage = page * pageSize < totalCount,
                HasPreviousPage = page > 1
            }
        };

        return Ok(response);
    }

    private async Task<int?> GetUserIdAsync()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("nameid")?.Value
            ?? User.FindFirst("userId")?.Value;

        if (int.TryParse(idClaim, out var userId))
            return userId;

        var username = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst("unique_name")?.Value;

        if (!string.IsNullOrWhiteSpace(username))
        {
            return await _dbContext.Users
                .Where(user => user.UserName == username)
                .Select(user => (int?)user.Id)
                .FirstOrDefaultAsync();
        }

        return null;
    }
}
