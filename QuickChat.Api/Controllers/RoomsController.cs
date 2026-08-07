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
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(AppDbContext dbContext, ILogger<RoomsController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all rooms the current user is a member of
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetRooms()
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        var rooms = await _dbContext.Rooms
            .Where(r => _dbContext.UserRooms.Any(ur => ur.UserId == userId.Value && ur.RoomId == r.Id))
            .Select(r => new
            {
                r.Id,
                r.Name,
                r.Description,
                r.IsPrivate,
                r.CreatedAt,
                MemberCount = _dbContext.UserRooms.Count(ur => ur.RoomId == r.Id),
                CreatedByUser = new
                {
                    r.CreatedByUser.Id,
                    r.CreatedByUser.DisplayName,
                    r.CreatedByUser.UserName
                }
            })
            .OrderBy(r => r.Name)
            .ToListAsync();

        return Ok(rooms);
    }

    /// <summary>
    /// Create a new room
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        // Validate request
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { error = "Room name is required" });

        if (request.Name.Length < 3)
            return BadRequest(new { error = "Room name must be at least 3 characters" });

        if (request.Name.Length > 50)
            return BadRequest(new { error = "Room name cannot exceed 50 characters" });

        // Check if room name already exists
        var nameExists = await _dbContext.Rooms
            .AnyAsync(r => r.Name.ToLower() == request.Name.ToLower());
        
        if (nameExists)
            return Conflict(new { error = $"A room named '{request.Name}' already exists" });

        // Create the room
        var room = new Room
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            CreatedByUserId = userId.Value,
            CreatedAt = DateTime.UtcNow,
            IsPrivate = request.IsPrivate
        };

        _dbContext.Rooms.Add(room);
        await _dbContext.SaveChangesAsync();

        // Add creator as a member
        _dbContext.UserRooms.Add(new UserRoom
        {
            UserId = userId.Value,
            RoomId = room.Id,
            JoinedAt = DateTime.UtcNow,
            LastReadAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();

        // Return the created room with full details
        var result = new
        {
            room.Id,
            room.Name,
            room.Description,
            room.IsPrivate,
            room.CreatedAt,
            CreatedByUserId = userId.Value,
            MemberCount = 1
        };

        return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, result);
    }

    /// <summary>
    /// Get a specific room by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        var room = await _dbContext.Rooms
            .Where(r => r.Id == id)
            .Select(r => new
            {
                r.Id,
                r.Name,
                r.Description,
                r.IsPrivate,
                r.CreatedAt,
                MemberCount = _dbContext.UserRooms.Count(ur => ur.RoomId == r.Id),
                CreatedByUser = new
                {
                    r.CreatedByUser.Id,
                    r.CreatedByUser.DisplayName,
                    r.CreatedByUser.UserName
                },
                IsMember = _dbContext.UserRooms.Any(ur => ur.UserId == userId.Value && ur.RoomId == r.Id)
            })
            .FirstOrDefaultAsync();

        if (room == null)
            return NotFound(new { error = $"Room {id} not found" });

        if (room.IsPrivate && !room.IsMember)
            return Forbid("You are not a member of this room");

        return Ok(room);
    }

    /// <summary>
    /// Add a user to a room
    /// </summary>
    [HttpPost("{roomId}/join")]
    public async Task<IActionResult> JoinRoom(int roomId)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        var room = await _dbContext.Rooms.FindAsync(roomId);
        if (room == null)
            return NotFound(new { error = $"Room {roomId} not found" });

        // Check if already a member
        var alreadyMember = await _dbContext.UserRooms
            .AnyAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);
        
        if (alreadyMember)
            return Conflict(new { error = "You are already a member of this room" });

        // Add user to room
        _dbContext.UserRooms.Add(new UserRoom
        {
            UserId = userId.Value,
            RoomId = roomId,
            JoinedAt = DateTime.UtcNow,
            LastReadAt = DateTime.UtcNow
        });
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = $"Successfully joined room '{room.Name}'" });
    }

    /// <summary>
    /// Remove a user from a room
    /// </summary>
    [HttpPost("{roomId}/leave")]
    public async Task<IActionResult> LeaveRoom(int roomId)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue)
            return Unauthorized();

        var room = await _dbContext.Rooms.FindAsync(roomId);
        if (room == null)
            return NotFound(new { error = $"Room {roomId} not found" });

        // Check if user is a member
        var membership = await _dbContext.UserRooms
            .FirstOrDefaultAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);
        
        if (membership == null)
            return Conflict(new { error = "You are not a member of this room" });

        // Remove user from room
        _dbContext.UserRooms.Remove(membership);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = $"Successfully left room '{room.Name}'" });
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

public class CreateRoomRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPrivate { get; set; } = false;
}
