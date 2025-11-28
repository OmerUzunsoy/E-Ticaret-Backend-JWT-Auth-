namespace ECommerceAPI.Models;

/// <summary>
/// Ürün modeli - E-ticaret sistemindeki ürünleri temsil eder
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Ürün fiyatı (TL)
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Stok miktarı
    /// </summary>
    public int Stock { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
