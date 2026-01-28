namespace MicroservicesDemo.Shared.Constants;

/// <summary>
/// JWT-related constants
/// </summary>
public static class JwtConstants
{
    public const string UserIdClaim = "userId";
    public const string UsernameClaim = "username";
    public const string Issuer = "MicroservicesDemo.AuthService";
    public const string Audience = "MicroservicesDemo.Services";
    public const int TokenExpirationMinutes = 60;
}
