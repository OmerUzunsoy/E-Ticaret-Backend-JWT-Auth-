using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Controllers;

/// <summary>
/// Ürün yönetimi controller'ı
/// GET: Herkese açık
/// POST/PUT/DELETE: Token gerekli (Authorize)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tüm ürünleri listeler - HERKESE AÇIK
    /// </summary>
    /// <remarks>
    /// Token gerektirmez! Herkes ürünleri görebilir.
    /// </remarks>
    [HttpGet]
    [AllowAnonymous] // Token şart değil
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _context.Products.ToListAsync();
        return Ok(products);
    }

    /// <summary>
    /// ID'ye göre tek bir ürün getirir - HERKESE AÇIK
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        
        if (product == null)
            return NotFound(new { message = "Ürün bulunamadı!" });
        
        return Ok(product);
    }

    /// <summary>
    /// Yeni ürün ekler - TOKEN GEREKLİ! 🔐
    /// </summary>
    /// <remarks>
    /// Bu endpoint'e erişmek için Header'da geçerli bir JWT Token olmalı:
    /// Authorization: Bearer {token}
    /// 
    /// Örnek istek:
    /// 
    ///     POST /api/products
    ///     {
    ///         "name": "Samsung Galaxy S24",
    ///         "price": 49999.99,
    ///         "stock": 25
    ///     }
    /// </remarks>
    [HttpPost]
    [Authorize] // 🔐 TOKEN ŞART!
    public async Task<ActionResult<Product>> CreateProduct([FromBody] ProductDto productDto)
    {
        var product = new Product
        {
            Name = productDto.Name,
            Price = productDto.Price,
            Stock = productDto.Stock,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    /// <summary>
    /// Ürün günceller - TOKEN GEREKLİ! 🔐
    /// </summary>
    [HttpPut("{id}")]
    [Authorize] // 🔐 TOKEN ŞART!
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto productDto)
    {
        var product = await _context.Products.FindAsync(id);
        
        if (product == null)
            return NotFound(new { message = "Ürün bulunamadı!" });

        product.Name = productDto.Name;
        product.Price = productDto.Price;
        product.Stock = productDto.Stock;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Ürün güncellendi!", product });
    }

    /// <summary>
    /// Ürün siler - SADECE ADMİN! 🔐👑
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // 🔐👑 SADECE ADMİN!
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        
        if (product == null)
            return NotFound(new { message = "Ürün bulunamadı!" });

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ürün silindi!", deletedProduct = product });
    }
}
