using BCrypt.Net;
using SalesChatbot.Application.DTOs;
using SalesChatbot.Application.Interfaces;
using SalesChatbot.Domain.Entities;
using SalesChatbot.Domain.Interfaces;

namespace SalesChatbot.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var users = await _unitOfWork.Repository<User>().FindAsync(u => u.Email == loginDto.Email);
        var user = users.FirstOrDefault();

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return new AuthResponseDto { Success = false, Message = "Invalid email or password." };
        }

        var role = await _unitOfWork.Repository<Role>().GetByIdAsync(user.RoleId);
        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            Success = true,
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = role?.Name ?? "User"
            }
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var existingUsers = await _unitOfWork.Repository<User>().FindAsync(u => u.Email == registerDto.Email);
        if (existingUsers.Any())
        {
            return new AuthResponseDto { Success = false, Message = "Email already registered." };
        }

        var roles = await _unitOfWork.Repository<Role>().FindAsync(r => r.Name == registerDto.Role);
        var role = roles.FirstOrDefault();
        if (role == null)
        {
            return new AuthResponseDto { Success = false, Message = "Invalid role." };
        }

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            RoleId = role.Id
        };

        await _unitOfWork.Repository<User>().AddAsync(user);
        await _unitOfWork.CompleteAsync();

        return new AuthResponseDto { Success = true, Message = "User registered successfully." };
    }
}
