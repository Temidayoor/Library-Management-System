using Library_Management_System.DTOs;

namespace Library_Management_System.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
    }
}
