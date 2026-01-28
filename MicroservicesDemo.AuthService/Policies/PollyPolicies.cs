using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace MicroservicesDemo.AuthService.Policies;

/// <summary>
/// Polly resilience policies for database operations
/// </summary>
public static class PollyPolicies
{
    /// <summary>
    /// Retry policy: 3 attempts with exponential backoff
    /// </summary>
    public static AsyncRetryPolicy GetRetryPolicy(ILogger logger)
    {
        return Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    logger.LogWarning(
                        "Retry {RetryCount} after {Delay}s due to: {Exception}",
                        retryCount,
                        timeSpan.TotalSeconds,
                        exception.Message);
                });
    }
}
