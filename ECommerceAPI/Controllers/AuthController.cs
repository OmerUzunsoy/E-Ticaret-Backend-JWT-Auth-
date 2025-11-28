using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.DTOs;
using ECommerceAPI.Services;

namespace ECommerceAPI.Controllers;

/// <summary>
/// Kimlik doğrulama controller'ı
/// Kayıt ve Giriş işlemlerini yönetir
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Yeni kullanıcı kaydı oluşturur
    /// </summary>
    /// <remarks>
    /// Örnek istek:
    /// 
    ///     POST /api/auth/register
    ///     {
    ///         "username": "yenikullanici",
    ///         "password": "sifre123"
    ///     }
    /// </remarks>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.RegisterAsync(registerDto);
        
        if (result == null)
            return BadRequest(new { message = "Bu kullanıcı adı zaten alınmış!" });
        
        return Ok(result);
    }

    /// <summary>
    /// Kullanıcı girişi yapar ve JWT Token döner
    /// </summary>
    /// <remarks>
    /// Örnek istek:
    /// 
    ///     POST /api/auth/login
    ///     {
    ///         "username": "admin",
    ///         "password": "admin123"
    ///     }
    /// 
    /// Başarılı girişte dönen Token'ı diğer isteklerde kullanın:
    /// Header: Authorization: Bearer {token}
    /// </remarks>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        
        if (result == null)
            return Unauthorized(new { message = "Kullanıcı adı veya şifre hatalı!" });
        
        return Ok(result);
    }
}
