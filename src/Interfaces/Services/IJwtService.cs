using System.Security.Claims;

namespace Library_Management_System.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string username);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
