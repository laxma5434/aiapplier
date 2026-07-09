using AIJobCopilot.Application;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain;
using AIJobCopilot.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace AIJobCopilot.Infrastructure;

/// <summary>
/// Extension methods to register infrastructure services in the DI container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the service collection.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Ensures assembly references are emitted for Application and Domain layers.
        _ = typeof(ApplicationMarker);
        _ = typeof(DomainMarker);

        services.AddRedisCache(configuration);

        // Infrastructure service registrations will be added in subsequent tasks.
        return services;
    }

    private static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";

        // Register IConnectionMultiplexer as singleton.
        // Handle connection failure gracefully — app shouldn't crash if Redis is down.
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<RedisCacheService>>();
            try
            {
                var options = ConfigurationOptions.Parse(redisConnectionString);
                options.AbortOnConnectFail = false; // Don't throw if Redis is unavailable at startup
                options.ConnectRetry = 3;
                options.ConnectTimeout = 5000;

                var multiplexer = ConnectionMultiplexer.Connect(options);

                multiplexer.ConnectionFailed += (_, args) =>
                    logger.LogWarning("Redis connection failed: {FailureType} - {Exception}",
                        args.FailureType, args.Exception?.Message);

                multiplexer.ConnectionRestored += (_, args) =>
                    logger.LogInformation("Redis connection restored: {EndPoint}", args.EndPoint);

                return multiplexer;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to connect to Redis at startup. Caching will be unavailable until connection is restored.");
                // Return a multiplexer that will retry connections in the background
                var options = ConfigurationOptions.Parse(redisConnectionString);
                options.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(options);
            }
        });

        // Register ICacheService as singleton
        services.AddSingleton<ICacheService, RedisCacheService>();

        return services;
    }
}
