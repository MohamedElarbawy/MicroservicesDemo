using System.Security.Claims;

namespace MicroservicesDemo.AuthService.Services;

/// <summary>
/// JWT token service interface
/// </summary>
public interface IJwtService
{
    string GenerateToken(Guid userId, string username);
    ClaimsPrincipal? ValidateToken(string token);
}
