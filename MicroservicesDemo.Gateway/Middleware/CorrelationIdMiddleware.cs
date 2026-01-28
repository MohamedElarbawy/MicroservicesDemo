namespace MicroservicesDemo.Gateway.Middleware;

/// <summary>
/// Middleware to generate and propagate correlation IDs for distributed tracing
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Generate correlation ID if not present
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        // Add to response headers
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        // Add to HttpContext.Items for logging
        context.Items["CorrelationId"] = correlationId;

        // Add to Activity baggage for OpenTelemetry
        System.Diagnostics.Activity.Current?.SetBaggage("correlation.id", correlationId);

        await _next(context);
    }
}
