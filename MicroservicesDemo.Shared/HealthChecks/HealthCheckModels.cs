namespace MicroservicesDemo.Shared.HealthChecks;

/// <summary>
/// Health check response model
/// </summary>
public class HealthCheckResponse
{
    public string Status { get; set; } = string.Empty;
    public Dictionary<string, HealthCheckEntry> Checks { get; set; } = new();
    public TimeSpan TotalDuration { get; set; }
}

/// <summary>
/// Individual health check entry
/// </summary>
public class HealthCheckEntry
{
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TimeSpan Duration { get; set; }
    public Dictionary<string, object>? Data { get; set; }
}
