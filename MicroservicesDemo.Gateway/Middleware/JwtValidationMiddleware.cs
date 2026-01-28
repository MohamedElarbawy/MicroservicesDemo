using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace MicroservicesDemo.Gateway.Middleware;

/// <summary>
/// Middleware to validate JWT signature (pass-through validation)
/// Gateway validates signature but doesn't decode claims - passes through to downstream services
/// </summary>
public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtValidationMiddleware> _logger;

    public JwtValidationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<JwtValidationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip validation for health checks, swagger, and auth endpoints (login/register)
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.StartsWith("/health") ||
            path.StartsWith("/swagger") ||
            path.StartsWith("/healthchecks-ui") ||
            path.Contains("/api/auth/login") ||
            path.Contains("/api/auth/register") ||
            path.Contains("/api/auth/validate"))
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

        // Validate JWT signature only (don't decode claims)
        try
        {
            var jwtKey = _configuration["Jwt:Key"] 
                ?? throw new InvalidOperationException("JWT Key not configured");

            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(jwtKey)),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"] ?? "MicroservicesDemo.AuthService",
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"] ?? "MicroservicesDemo.Services",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // Validate token signature
            tokenHandler.ValidateToken(token, validationParameters, out _);

            // Token is valid, pass through to downstream service
            await _next(context);
        }
        catch (SecurityTokenException ex)
        {
            _logger.LogWarning("JWT validation failed: {Error}", ex.Message);
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized: Invalid token");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating JWT token");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Internal server error");
        }
    }
}
