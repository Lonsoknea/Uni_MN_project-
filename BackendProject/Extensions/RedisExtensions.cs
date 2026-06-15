using BackendProject.Redis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace BackendProject.Extensions;

public static class RedisExtensions
{
    public static IServiceCollection AddRedisCaching(this IServiceCollection services, IConfiguration config)
    {
        var host = config["Redis:Host"] ?? "localhost:6379";
        var instanceName = config["Redis:InstanceName"] ?? "BackendProject:";

        // InstanceName is commonly used as a prefix.
        var mux = ConnectionMultiplexer.Connect(new ConfigurationOptions
        {
            EndPoints = { host },
            AbortOnConnectFail = false
        });

        services.AddSingleton<IConnectionMultiplexer>(_ => mux);
        services.AddSingleton<IRedisCacheService, RedisCacheService>();
        services.AddSingleton(new RedisPrefix(instanceName));

        return services;
    }

    public sealed record RedisPrefix(string Value);
}

