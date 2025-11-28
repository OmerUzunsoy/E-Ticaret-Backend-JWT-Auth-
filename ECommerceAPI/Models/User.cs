namespace ECommerceAPI.Models;

/// <summary>
/// Kullanıcı modeli - Sisteme giriş yapan kullanıcıları temsil eder
/// </summary>
public class User
{
    public int Id { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    /// <summary>
    /// Şifre BCrypt ile hashlenmiş olarak saklanır
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
    
    /// <summary>
    /// Kullanıcı rolü: "Admin" veya "User"
    /// </summary>
    public string Role { get; set; } = "User";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
