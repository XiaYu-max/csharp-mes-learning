using Microsoft.EntityFrameworkCore;
using Project06.Data;
using Project06.Models;

namespace Project06.Repositories;

/// <summary>
/// EF Core 實作（實際對 SQLite 操作）
///
/// Odoo 對比：
///   GetAllAsync()   = self.env['product.product'].search([])
///   GetByIdAsync()  = self.env['product.product'].browse(id)
///   SearchAsync()   = self.env['product.product'].search([('name', 'ilike', keyword)])
///   CreateAsync()   = self.env['product.product'].create({...})
///   UpdateAsync()   = record.write({...})
///   DeleteAsync()   = record.unlink()
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly MesDbContext _db;

    // Dependency Injection（相當於 Odoo 的 self.env，由框架自動注入）
    public ProductRepository(MesDbContext db) => _db = db;

    public async Task<List<Product>> GetAllAsync()
        => await _db.Products
                    .Include(p => p.WorkOrders)  // JOIN WorkOrders（Odoo: fields.One2many）
                    .OrderBy(p => p.Name)
                    .ToListAsync();

    public async Task<Product?> GetByIdAsync(int id)
        => await _db.Products
                    .Include(p => p.WorkOrders)
                    .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Product>> SearchAsync(string keyword)
        => await _db.Products
                    .Where(p => p.Name.Contains(keyword) || p.Category.Contains(keyword))
                    .ToListAsync();

    public async Task<Product> CreateAsync(Product product)
    {
        _db.Products.Add(product);       // 加入追蹤（暫存）
        await _db.SaveChangesAsync();    // 寫入資料庫（相當於 Odoo 的 create 自動 commit）
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is not null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
        => await _db.Products.AnyAsync(p => p.Id == id);
}
