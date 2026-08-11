using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using QuickChat.Core.Entities;
using QuickChat.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace QuickChat.Api.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<ChatHub> _logger;
    private static readonly Dictionary<int, string> _userConnections = new();

    public ChatHub(AppDbContext dbContext, ILogger<ChatHub> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = await GetUserIdAsync();
        if (userId.HasValue)
        {
            _userConnections[userId.Value] = Context.ConnectionId;
            
            var user = await _dbContext.Users.FindAsync(userId.Value);
            if (user != null)
            {
                user.IsOnline = true;
                user.LastActiveAt = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();
                await Clients.All.SendAsync("UserOnline", userId.Value, user.DisplayName);
            }
        }
        
        _logger.LogInformation($"✅ Client connected: {Context.ConnectionId}, UserId: {userId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = await GetUserIdAsync();
        if (userId.HasValue)
        {
            _userConnections.Remove(userId.Value);
            var user = await _dbContext.Users.FindAsync(userId.Value);
            if (user != null)
            {
                user.IsOnline = false;
                await _dbContext.SaveChangesAsync();
                await Clients.All.SendAsync("UserOffline", userId.Value);
            }
        }
        
        _logger.LogInformation($"❌ Client disconnected: {Context.ConnectionId}, UserId: {userId}");
        await base.OnDisconnectedAsync(exception);
    }

public async Task<object> SendMessage(int roomId, string content)
    {
        var userId = await GetUserIdAsync();
        _logger.LogInformation($"📩 SendMessage called: roomId={roomId}, content='{content}', userId={userId}");

        if (!userId.HasValue)
        {
            throw new HubException("User is not authenticated.");
        }

        content = content?.Trim() ?? string.Empty;
        if (content.Length == 0)
            throw new HubException("Message cannot be empty.");

        var hasJoinedRoom = await _dbContext.UserRooms
            .AnyAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);
        if (!hasJoinedRoom)
            throw new HubException($"Join room {roomId} before sending a message.");

        var user = await _dbContext.Users.FindAsync(userId.Value);
        if (user == null)
        {
            throw new HubException("User account was not found.");
        }

        var message = new Message
        {
            Content = content,
            UserId = userId.Value,
            RoomId = roomId,
            SentAt = DateTime.UtcNow
        };

        _dbContext.Messages.Add(message);
        await _dbContext.SaveChangesAsync();

        var messageData = new
        {
            id = message.Id,
            content = message.Content,
            sentAt = message.SentAt,
            userId = userId.Value,
            displayName = user?.DisplayName,
            roomId = roomId
        };

        _logger.LogInformation($"📤 Broadcasting to room-{roomId}: '{content}' from {user?.DisplayName}");

        // Other members receive the broadcast. The caller gets the saved message
        // as the invocation result, so its UI does not depend on its own broadcast.
        await Clients.OthersInGroup($"room-{roomId}").SendAsync("ReceiveMessage", messageData);

        await ProcessMentions(content, message, user);
        return messageData;
    }

    public async Task JoinRoom(int roomId)
    {
        var userId = await GetUserIdAsync();
        _logger.LogInformation($"🚪 JoinRoom called: roomId={roomId}, userId={userId}, connectionId={Context.ConnectionId}");

        if (!userId.HasValue)
            throw new HubException("User is not authenticated.");

        if (roomId < 1)
            throw new HubException("Room ID must be greater than zero.");

        // A fresh database has no rooms. Create the default room on first use
        var roomExists = await _dbContext.Rooms.AnyAsync(r => r.Id == roomId);
        if (!roomExists && roomId == 1 && !await _dbContext.Rooms.AnyAsync())
        {
            _dbContext.Rooms.Add(new Room
            {
                Name = "Room 1",
                CreatedByUserId = userId.Value,
                CreatedAt = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();
            roomExists = true;
        }

        if (!roomExists)
            throw new HubException($"Room {roomId} does not exist.");

        await Groups.AddToGroupAsync(Context.ConnectionId, $"room-{roomId}");
        _logger.LogInformation($"✅ Added connection {Context.ConnectionId} to group room-{roomId}");

        var exists = await _dbContext.UserRooms
            .AnyAsync(ur => ur.UserId == userId.Value && ur.RoomId == roomId);
        
        if (!exists)
        {
            _dbContext.UserRooms.Add(new UserRoom
            {
                UserId = userId.Value,
                RoomId = roomId,
                JoinedAt = DateTime.UtcNow,
                LastReadAt = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation($"✅ Added UserRoom record for userId={userId}, roomId={roomId}");
        }

        await Clients.Caller.SendAsync("JoinedRoom", roomId);
        
        // ✅ NEW: Load message history when joining
        await LoadMessageHistory(roomId, 50);
    }

    public async Task LeaveRoom(int roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"room-{roomId}");
        await Clients.Caller.SendAsync("LeftRoom", roomId);
    }

    private async Task ProcessMentions(string content, Message message, User? sender)
    {
        var words = content.Split(' ');
        var mentionedUsers = new List<User>();

        foreach (var word in words)
        {
            if (word.StartsWith("@"))
            {
                var username = word.TrimStart('@');
                var user = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.UserName == username || u.DisplayName == username);
                
                if (user != null && user.Id != message.UserId)
                {
                    mentionedUsers.Add(user);
                }
            }
        }

        foreach (var user in mentionedUsers)
        {
            if (_userConnections.TryGetValue(user.Id, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("Mentioned", new
                {
                    messageId = message.Id,
                    content = message.Content,
                    sender = sender?.DisplayName,
                    roomId = message.RoomId,
                    sentAt = message.SentAt
                });
            }
        }
    }

    private async Task<int?> GetUserIdAsync()
    {
        var principal = Context.User;
        if (principal == null)
            return null;

        // JWT handlers can expose the same claim under mapped or short names.
        var idClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst("nameid")?.Value
            ?? principal.FindFirst("userId")?.Value;

        if (int.TryParse(idClaim, out var userId))
            return userId;

        // Older tokens contain the authenticated username in sub/name but no
        // numeric ID. Resolve that username without asking the user to re-login.
        var username = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? principal.FindFirst(ClaimTypes.Name)?.Value
            ?? principal.FindFirst("unique_name")?.Value;

        if (!string.IsNullOrWhiteSpace(username))
        {
            return await _dbContext.Users
                .Where(user => user.UserName == username)
                .Select(user => (int?)user.Id)
                .FirstOrDefaultAsync();
        }

        return null;
    }

    public async Task LoadMessageHistory(int roomId, int count = 50)
    {
        var userId = await GetUserIdAsync();
        if (!userId.HasValue) return;

        var messages = await _dbContext.Messages
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.SentAt)
            .Take(count)
            .OrderBy(m => m.SentAt)
            .Include(m => m.User)
            .Select(m => new
            {
                m.Id,
                m.Content,
                m.SentAt,
                m.UserId,
                DisplayName = m.User.DisplayName,
                m.RoomId
            })
            .ToListAsync();

        _logger.LogInformation($"📚 Loading {messages.Count} messages for room {roomId}");

        await Clients.Caller.SendAsync("ReceiveMessageHistory", messages);
    }
}
