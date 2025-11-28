using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs;

/// <summary>
/// Ürün oluşturma/güncelleme için DTO
/// </summary>
public class ProductDto
{
    [Required(ErrorMessage = "Ürün adı zorunludur")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Fiyat zorunludur")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır")]
    public decimal Price { get; set; }
    
    [Required(ErrorMessage = "Stok miktarı zorunludur")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz")]
    public int Stock { get; set; }
}
