using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuickChat.Core.Entities;
using QuickChat.Core.Interfaces;
using QuickChat.Infrastructure.Data;

namespace QuickChat.Infrastructure.Services;

public interface IMessageService
{
    Task<List<Message>> GetRecentMessagesAsync(int roomId, int count = 50);
    Task InvalidateCacheAsync(int roomId);
}

public class CachedMessageService : IMessageService
{
    private readonly AppDbContext _dbContext;
    private readonly ICacheService _cache;
    private readonly ILogger<CachedMessageService> _logger;

    public CachedMessageService(
        AppDbContext dbContext,
        ICacheService cache,
        ILogger<CachedMessageService> logger)
    {
        _dbContext = dbContext;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<Message>> GetRecentMessagesAsync(int roomId, int count = 50)
    {
        string cacheKey = $"messages:room:{roomId}:recent:{count}";

        // Try cache first
        var cached = await _cache.GetAsync<List<Message>>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("✅ Cache HIT for room {RoomId}", roomId);
            return cached;
        }

        _logger.LogInformation("❌ Cache MISS for room {RoomId}", roomId);

        // Query database
        var messages = await _dbContext.Messages
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.SentAt)
            .Take(count)
            .Include(m => m.User)
            .ToListAsync();

        // Cache for 5 minutes
        await _cache.SetAsync(cacheKey, messages, TimeSpan.FromMinutes(5));

        return messages;
    }

    public async Task InvalidateCacheAsync(int roomId)
    {
        await _cache.RemoveByPatternAsync($"messages:room:{roomId}:recent:*");
        _logger.LogInformation("🗑️ Cache invalidated for room {RoomId}", roomId);
    }
}
