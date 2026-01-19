using BCrypt.Net;
using Library_Management_System.DTOs;
using Library_Management_System.Interfaces.Repositories;
using Library_Management_System.Interfaces.Services;
using Library_Management_System.Models;

namespace Library_Management_System.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> RegisterAsync(RegisterDto registerDto)
        {
            // Check if username already exists
            if (await _userRepository.UsernameExistsAsync(registerDto.Username))
            {
                return null; // Username already exists
            }

            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(registerDto.Email))
            {
                return null; // Email already exists
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // Create new user
            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);

            // Generate JWT token
            var token = _jwtService.GenerateToken(createdUser.Id, createdUser.Username);

            return new LoginResponseDto
            {
                Token = token,
                Expires = DateTime.UtcNow.AddMinutes(20)
            };
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            // Find user by username
            var user = await _userRepository.GetByUsernameAsync(loginDto.Username);
            if (user == null)
            {
                return null; // User not found
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return null; // Invalid password
            }

            // Generate JWT token
            var token = _jwtService.GenerateToken(user.Id, user.Username);

            return new LoginResponseDto
            {
                Token = token,
                Expires = DateTime.UtcNow.AddMinutes(20)
            };
        }
    }
}
