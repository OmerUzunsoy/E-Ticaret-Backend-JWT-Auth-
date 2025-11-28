using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs;

/// <summary>
/// Kullanıcı kayıt isteği için DTO
/// </summary>
public class RegisterDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
    [MinLength(3, ErrorMessage = "Kullanıcı adı en az 3 karakter olmalıdır")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Şifre zorunludur")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Kullanıcı giriş isteği için DTO
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Şifre zorunludur")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Başarılı giriş sonrası dönen token bilgisi
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
}
