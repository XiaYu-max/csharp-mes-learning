using Microsoft.EntityFrameworkCore;
using Project08.Domain;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Project08.Infrastructure;

/// <summary>
/// EF Core Repository 實作
///
/// 繼承 EfCoreRepository 自動獲得基礎 CRUD 實作。
/// 這裡只需要實作 IProductRepository 定義的「自訂」查詢。
///
/// Odoo 對比：
///   相當於底層的 PostgreSQL ORM 實作，但 ABP 已幫你包好大部分。
/// </summary>
public class EfCoreProductRepository
    : EfCoreRepository</* YourDbContext */object, Product, int>,  // 替換 object 為你的 DbContext
      IProductRepository
{
    public EfCoreProductRepository(IDbContextProvider</* YourDbContext */object> dbContextProvider)
        : base(dbContextProvider) { }

    public async Task<List<Product>> GetByCategoryAsync(string category)
    {
        var db = await GetDbSetAsync();
        return await db.Where(p => p.Category == category).ToListAsync();
    }

    public async Task<List<Product>> GetLowStockAsync(int threshold = 50)
    {
        var db = await GetDbSetAsync();
        return await db.Where(p => p.IsActive && p.StockQuantity < threshold)
                       .OrderBy(p => p.StockQuantity)
                       .ToListAsync();
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var db = await GetDbSetAsync();
        return await db.AnyAsync(p => p.Name == name && (excludeId == null || p.Id != excludeId));
    }
}
