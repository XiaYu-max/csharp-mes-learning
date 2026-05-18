using Microsoft.EntityFrameworkCore;
using Project07.Data;
using Project07.DTOs;
using Project07.Models;

namespace Project07.Services;

/// <summary>
/// 產品業務邏輯（相當於 Odoo 的 @api.model 方法集合）
/// </summary>
public class ProductService : IProductService
{
    private readonly MesDbContext _db;
    public ProductService(MesDbContext db) => _db = db;

    // 將 Entity → DTO（相當於 Odoo record.read(['name','price']) 的轉換）
    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.Category, p.UnitPrice, p.StockQuantity, p.IsActive,
        p.UnitPrice * p.StockQuantity,
        p.StockQuantity == 0 ? "缺料" : p.StockQuantity < 50 ? "不足" : "正常"
    );

    public async Task<List<ProductDto>> GetAllAsync(string? category = null, string? keyword = null)
    {
        var query = _db.Products.AsQueryable();
        if (!string.IsNullOrEmpty(category)) query = query.Where(p => p.Category == category);
        if (!string.IsNullOrEmpty(keyword))  query = query.Where(p => p.Name.Contains(keyword));
        return await query.OrderBy(p => p.Name).Select(p => ToDto(p)).ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name, Category = dto.Category,
            UnitPrice = dto.UnitPrice, StockQuantity = dto.StockQuantity
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;
        product.Name = dto.Name; product.Category = dto.Category;
        product.UnitPrice = dto.UnitPrice; product.StockQuantity = dto.StockQuantity;
        product.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return false;
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<ProductSummaryDto> GetSummaryAsync()
    {
        var products = await _db.Products.ToListAsync();
        return new ProductSummaryDto(
            products.Count,
            products.Count(p => p.IsActive),
            products.Count(p => p.StockQuantity < 50),
            products.Sum(p => p.UnitPrice * p.StockQuantity)
        );
    }
}
