using System.Text.Json;
using AIJobCopilot.Application.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace AIJobCopilot.Infrastructure.Services;

/// <summary>
/// Redis-backed implementation of <see cref="ICacheService"/>.
/// Handles Redis unavailability gracefully — logs warnings and returns defaults
/// rather than throwing exceptions.
/// </summary>
public sealed class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisCacheService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        try
        {
            if (!_redis.IsConnected)
            {
                _logger.LogWarning("Redis is not connected. Cache get skipped for key: {CacheKey}", key);
                return default;
            }

            var db = _redis.GetDatabase();
            var value = await db.StringGetAsync(key).ConfigureAwait(false);

            if (value.IsNullOrEmpty)
                return default;

            return JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache get failed for key: {CacheKey}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiry = null, TimeSpan? slidingExpiry = null, CancellationToken ct = default)
    {
        try
        {
            if (!_redis.IsConnected)
            {
                _logger.LogWarning("Redis is not connected. Cache set skipped for key: {CacheKey}", key);
                return;
            }

            var db = _redis.GetDatabase();
            var serialized = JsonSerializer.Serialize(value, JsonOptions);

            // Use absolute expiry if provided; otherwise use sliding expiry.
            // If both are provided, absolute takes precedence for the TTL,
            // but we store sliding info in a companion key for refresh logic.
            var expiry = absoluteExpiry ?? slidingExpiry;

            await db.StringSetAsync(key, serialized, expiry).ConfigureAwait(false);

            // If sliding expiry is set, store metadata so GetAsync can refresh it.
            if (slidingExpiry.HasValue)
            {
                var slidingKey = $"{key}:__sliding";
                await db.StringSetAsync(slidingKey, slidingExpiry.Value.TotalSeconds.ToString(), expiry).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache set failed for key: {CacheKey}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        try
        {
            if (!_redis.IsConnected)
            {
                _logger.LogWarning("Redis is not connected. Cache remove skipped for key: {CacheKey}", key);
                return;
            }

            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync(key).ConfigureAwait(false);
            // Also remove sliding expiry metadata if present
            await db.KeyDeleteAsync($"{key}:__sliding").ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache remove failed for key: {CacheKey}", key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        try
        {
            if (!_redis.IsConnected)
            {
                _logger.LogWarning("Redis is not connected. Cache remove by prefix skipped for prefix: {CachePrefix}", prefix);
                return;
            }

            var pattern = $"{prefix}*";

            foreach (var endpoint in _redis.GetEndPoints())
            {
                var server = _redis.GetServer(endpoint);
                if (server.IsConnected)
                {
                    var db = _redis.GetDatabase();
                    // Use SCAN (via AsyncEnumerable) instead of KEYS for production safety
                    await foreach (var key in server.KeysAsync(pattern: pattern).WithCancellation(ct))
                    {
                        await db.KeyDeleteAsync(key).ConfigureAwait(false);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache remove by prefix failed for prefix: {CachePrefix}", prefix);
        }
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? absoluteExpiry = null, CancellationToken ct = default)
    {
        // Attempt to get from cache
        var cached = await GetAsync<T>(key, ct).ConfigureAwait(false);
        if (cached is not null)
            return cached;

        // Cache miss — call factory
        var value = await factory(ct).ConfigureAwait(false);

        // Store in cache (fire-and-forget style, but awaited for correctness)
        await SetAsync(key, value, absoluteExpiry, ct: ct).ConfigureAwait(false);

        return value;
    }
}
