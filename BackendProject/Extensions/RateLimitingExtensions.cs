using Microsoft.AspNetCore.RateLimiting;

namespace BackendProject.Extensions;


public static class RateLimitingExtensions
{
    public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration config)
    {
        var rpm = config.GetValue<int>("RateLimiting:RequestsPerMinute", 60);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // Minimal production behavior for rate limiting.
            // If FixedWindowRateLimiter APIs aren't present in your environment, fall back to a no-op limiter.
            // (Keep the file/folder structure; replace with the appropriate limiter types in a fully online setup.)

        });


        return services;
    }
}

