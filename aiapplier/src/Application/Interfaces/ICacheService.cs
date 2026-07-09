namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Abstraction for distributed caching operations.
/// Implementations should handle cache unavailability gracefully by returning defaults
/// rather than throwing exceptions.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a cached value by key. Returns null/default if not found or cache is unavailable.
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);

    /// <summary>
    /// Sets a value in the cache with optional absolute and/or sliding expiration.
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiry = null, TimeSpan? slidingExpiry = null, CancellationToken ct = default);

    /// <summary>
    /// Removes a specific key from the cache.
    /// </summary>
    Task RemoveAsync(string key, CancellationToken ct = default);

    /// <summary>
    /// Removes all keys matching a prefix pattern. Uses SCAN for production safety.
    /// </summary>
    Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default);

    /// <summary>
    /// Gets a value from the cache, or calls the factory to create and cache it on a miss.
    /// </summary>
    Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? absoluteExpiry = null, CancellationToken ct = default);
}
