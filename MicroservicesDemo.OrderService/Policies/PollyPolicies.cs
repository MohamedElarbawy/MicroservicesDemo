using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;
using Polly.Bulkhead;

namespace MicroservicesDemo.OrderService.Policies;

/// <summary>
/// Polly resilience policies for HTTP calls to AuthService
/// Implements: Retry, Circuit Breaker, Timeout, Bulkhead
/// </summary>
public static class PollyPolicies
{
    /// <summary>
    /// Retry policy: 3 attempts with exponential backoff (2^attempt seconds)
    /// </summary>
    public static AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy(ILogger logger)
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .Or<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timeSpan, retryCount, context) =>
                {
                    logger.LogWarning(
                        "Retry {RetryCount} after {Delay}s. Status: {StatusCode}",
                        retryCount,
                        timeSpan.TotalSeconds,
                        outcome.Result?.StatusCode.ToString() ?? "Exception");
                });
    }

    /// <summary>
    /// Circuit Breaker: Break after 5 consecutive failures, 30s break duration
    /// </summary>
    public static AsyncCircuitBreakerPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ILogger logger)
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .Or<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (result, duration) =>
                {
                    logger.LogWarning(
                        "Circuit breaker opened for {Duration}s. Status: {StatusCode}",
                        duration.TotalSeconds,
                        result.Result?.StatusCode.ToString() ?? "Exception");
                },
                onReset: () =>
                {
                    logger.LogInformation("Circuit breaker reset");
                },
                onHalfOpen: () =>
                {
                    logger.LogInformation("Circuit breaker half-open");
                });
    }

    /// <summary>
    /// Timeout policy: 10 seconds per request
    /// </summary>
    public static AsyncTimeoutPolicy<HttpResponseMessage> GetTimeoutPolicy()
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(10));
    }

    /// <summary>
    /// Bulkhead policy: Maximum 10 concurrent calls
    /// </summary>
    public static AsyncBulkheadPolicy<HttpResponseMessage> GetBulkheadPolicy(ILogger logger)
    {
        return Policy
            .BulkheadAsync<HttpResponseMessage>(
                maxParallelization: 10,
                maxQueuingActions: 5,
                onBulkheadRejectedAsync: (context) =>
                {
                    logger.LogWarning("Bulkhead rejected request");
                    return Task.CompletedTask;
                });
    }

    /// <summary>
    /// Combined policy: Retry -> Circuit Breaker -> Timeout -> Bulkhead
    /// </summary>
    public static IAsyncPolicy<HttpResponseMessage> GetCombinedPolicy(ILogger logger)
    {
        return Policy.WrapAsync(
            GetBulkheadPolicy(logger),
            GetTimeoutPolicy(),
            GetCircuitBreakerPolicy(logger),
            GetRetryPolicy(logger)
        );
    }
}
