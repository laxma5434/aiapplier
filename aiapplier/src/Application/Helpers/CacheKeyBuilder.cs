namespace AIJobCopilot.Application.Helpers;

/// <summary>
/// Static helper for constructing cache keys following the naming convention:
/// {service}:{userId}:{resource}:{identifier}
/// </summary>
public static class CacheKeyBuilder
{
    private const char Separator = ':';

    /// <summary>
    /// Builds a cache key following the standard convention.
    /// Example: "analytics:user123:metrics:monthly"
    /// </summary>
    public static string Build(string service, string userId, string resource, string identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(service);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);

        return $"{service}{Separator}{userId}{Separator}{resource}{Separator}{identifier}";
    }

    /// <summary>
    /// Builds a prefix key for pattern-based invalidation.
    /// Example: "analytics:user123:metrics" — useful for RemoveByPrefixAsync.
    /// </summary>
    public static string BuildPrefix(string service, string userId, string resource)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(service);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);

        return $"{service}{Separator}{userId}{Separator}{resource}";
    }

    /// <summary>
    /// Builds a service-level prefix for broad invalidation.
    /// Example: "analytics:user123"
    /// </summary>
    public static string BuildUserPrefix(string service, string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(service);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return $"{service}{Separator}{userId}";
    }
}
