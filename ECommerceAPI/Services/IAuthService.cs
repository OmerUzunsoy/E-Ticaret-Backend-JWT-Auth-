using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services;

/// <summary>
/// Authentication servisi interface'i
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
}
