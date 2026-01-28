using System.Security.Claims;
using MicroservicesDemo.Shared.Constants;
using MicroservicesDemo.Shared.Extensions;

namespace MicroservicesDemo.OrderService.Middleware;

/// <summary>
/// Middleware to validate JWT token and extract user claims
/// </summary>
public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtValidationMiddleware> _logger;

    public JwtValidationMiddleware(RequestDelegate next, ILogger<JwtValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health checks and swagger
        if (context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

        if (string.IsNullOrEmpty(token))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized: Token is required");
            return;
        }

        // Token validation is handled by ASP.NET Core authentication middleware
        // This middleware just ensures the token is present
        await _next(context);
    }
}
