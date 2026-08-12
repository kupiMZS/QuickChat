using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QuickChat.Core.Interfaces;
using StackExchange.Redis;

namespace QuickChat.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisCacheService> _logger;
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly string _instanceName;

    public RedisCacheService(
        IDistributedCache cache,
        IConnectionMultiplexer connectionMultiplexer,
        IConfiguration configuration,
        ILogger<RedisCacheService> logger)
    {
        _cache = cache;
        _connectionMultiplexer = connectionMultiplexer;
        _instanceName = configuration["CacheSettings:InstanceName"] ?? "QuickChat_";
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var data = await _cache.GetStringAsync(key);
            if (string.IsNullOrEmpty(data))
                return default;

            return JsonSerializer.Deserialize<T>(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting cache key: {key}");
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        try
        {
            var options = new DistributedCacheEntryOptions();
            if (expiry.HasValue)
                options.AbsoluteExpirationRelativeToNow = expiry;
            else
                options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

            var data = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(key, data, options);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error setting cache key: {key}");
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await _cache.RemoveAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error removing cache key: {key}");
        }
    }

    public async Task<bool> ExistsAsync(string key)
    {
        try
        {
            var data = await _cache.GetStringAsync(key);
            return !string.IsNullOrEmpty(data);
        }
        catch
        {
            return false;
        }
    }

    public async Task RemoveByPatternAsync(string pattern)
    {
        try
        {
            var server = GetServer();
            if (server == null)
            {
                _logger.LogWarning("Redis server not available for pattern deletion: {Pattern}", pattern);
                return;
            }

            // IDistributedCache prefixes application keys with InstanceName.
            // Also include the raw pattern so keys created manually with
            // redis-cli can be invalidated during diagnostics.
            var prefixedPattern = $"{_instanceName}{pattern}";
            var keys = server.Keys(pattern: prefixedPattern)
                .Concat(server.Keys(pattern: pattern))
                .Distinct()
                .ToArray();
            if (keys.Length == 0)
            {
                _logger.LogInformation(
                    "No keys found matching cache patterns {PrefixedPattern} or {RawPattern}",
                    prefixedPattern,
                    pattern);
                return;
            }

            var db = _connectionMultiplexer.GetDatabase();
            var removed = await db.KeyDeleteAsync(keys);

            _logger.LogInformation(
                "Removed {Count} keys matching cache patterns {PrefixedPattern} or {RawPattern}",
                removed,
                prefixedPattern,
                pattern);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error removing cache keys by pattern: {pattern}");
        }
    }

    private IServer? GetServer()
    {
        try
        {
            var endpoints = _connectionMultiplexer.GetEndPoints();
            if (endpoints.Length == 0)
                return null;

            return _connectionMultiplexer.GetServer(endpoints.First());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not get Redis server for pattern deletion");
            return null;
        }
    }
}
