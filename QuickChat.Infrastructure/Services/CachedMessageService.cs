using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuickChat.Core.DTOs;
using QuickChat.Core.Interfaces;
using QuickChat.Infrastructure.Data;

namespace QuickChat.Infrastructure.Services;

public class CachedMessageService : IMessageService
{
    private readonly AppDbContext _dbContext;
    private readonly ICacheService _cache;
    private readonly ILogger<CachedMessageService> _logger;

    private const string VersionKeyPrefix = "room:{0}:messages:version";
    private const string CacheKeyTemplate = "room:{0}:messages:v{1}:page:{2}:size:{3}";
    private const int DefaultPageSize = 50;
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

    public CachedMessageService(
        AppDbContext dbContext,
        ICacheService cache,
        ILogger<CachedMessageService> logger)
    {
        _dbContext = dbContext;
        _cache = cache;
        _logger = logger;
    }

    public async Task<PagedResult<MessageDto>> GetRoomMessagesAsync(
        int roomId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = DefaultPageSize;

        // Get current version for this room
        var versionKey = string.Format(VersionKeyPrefix, roomId);
        var version = await _cache.GetAsync<int?>(versionKey) ?? 0;

        var cacheKey = string.Format(CacheKeyTemplate, roomId, version, page, pageSize);

        try
        {
            // Try cache
            var cached = await _cache.GetAsync<PagedResult<MessageDto>>(cacheKey);
            if (cached != null)
            {
                _logger.LogInformation("Cache HIT for room {RoomId}, page {Page}", roomId, page);
                return cached;
            }

            _logger.LogInformation("Cache MISS for room {RoomId}, page {Page}", roomId, page);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache error for room {RoomId}, falling back to database", roomId);
        }

        // Query database
        var query = _dbContext.Messages
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize + 1)
            .Include(m => m.User)
            .Select(m => new MessageDto(
                m.Id,
                m.Content,
                m.SentAt,
                m.UserId,
                m.User.DisplayName,
                m.RoomId))
            .AsNoTracking();

        var items = await query.ToListAsync(cancellationToken);

        // ✅ Fixed: Handle empty data properly
        var hasMore = items.Count > pageSize;
        var data = hasMore ? items.Take(pageSize).ToList() : items;
        int? nextCursor = null;
        if (hasMore && data.Any())
        {
            nextCursor = data.Last().Id;
        }

        var result = new PagedResult<MessageDto>(data, nextCursor, hasMore);

        // Store in cache
        try
        {
            await _cache.SetAsync(cacheKey, result, CacheExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to cache messages for room {RoomId}", roomId);
        }

        return result;
    }

    public async Task InvalidateRoomMessagesAsync(
        int roomId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var versionKey = string.Format(VersionKeyPrefix, roomId);
            var currentVersion = await _cache.GetAsync<int?>(versionKey) ?? 0;
            await _cache.SetAsync(versionKey, currentVersion + 1, TimeSpan.FromDays(30));

            _logger.LogInformation(
                "Invalidated cache version for room {RoomId}, new version: {Version}",
                roomId,
                currentVersion + 1);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to invalidate cache for room {RoomId}", roomId);
        }
    }
}