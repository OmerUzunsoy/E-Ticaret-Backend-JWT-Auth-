using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Services;

/// <summary>
/// JWT Token üretimi ve kullanıcı doğrulama servisi
/// Bu sınıf sistemin "güvenlik görevlisi" gibi çalışır
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    /// <summary>
    /// Kullanıcı girişi - Doğruysa JWT Token döner
    /// </summary>
    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        // Kullanıcıyı bul
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username.ToLower() == loginDto.Username.ToLower());

        if (user == null)
            return null; // Kullanıcı bulunamadı

        // Şifreyi doğrula (BCrypt ile)
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            return null; // Şifre yanlış

        // Her şey doğru! Token üret
        return GenerateToken(user);
    }

    /// <summary>
    /// Yeni kullanıcı kaydı
    /// </summary>
    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        // Kullanıcı adı zaten var mı kontrol et
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username.ToLower() == registerDto.Username.ToLower());

        if (existingUser != null)
            return null; // Kullanıcı adı zaten alınmış

        // Yeni kullanıcı oluştur
        var user = new User
        {
            Username = registerDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password), // Şifreyi hashle!
            Role = "User", // Varsayılan rol
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Kayıt başarılı, token döndür
        return GenerateToken(user);
    }

    /// <summary>
    /// JWT Token üretir - Bu fonksiyon sistemin kalbi!
    /// </summary>
    private AuthResponseDto GenerateToken(User user)
    {
        // 1. Token'a eklenecek bilgiler (Claims)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Benzersiz token ID
        };

        // 2. Şifreleme anahtarını al (appsettings.json'dan)
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        // 3. İmza bilgilerini oluştur
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 4. Token'ın geçerlilik süresi
        var expiration = DateTime.UtcNow.AddHours(
            double.Parse(_configuration["Jwt:ExpireHours"] ?? "24"));

        // 5. Token'ı oluştur
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        // 6. Token'ı string'e çevir ve döndür
        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Username = user.Username,
            Role = user.Role,
            Expiration = expiration
        };
    }
}
