using System.Diagnostics;
using Serilog;

namespace BackendProject.Middleware;

public class RequestLoggingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var sw = Stopwatch.StartNew();

        // Avoid reading body for performance; log essentials.
        var path = context.Request.Path;
        var method = context.Request.Method;
        var user = context.User?.Identity?.IsAuthenticated == true ? context.User.Identity!.Name : null;

        try
        {
            await next(context);

            Log.Information("HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms. User={User}",
                method, path, context.Response.StatusCode, sw.ElapsedMilliseconds, user);
        }
        catch
        {
            Log.Error("HTTP {Method} {Path} failed in {ElapsedMs}ms", method, path, sw.ElapsedMilliseconds);
            throw;
        }
    }
}

