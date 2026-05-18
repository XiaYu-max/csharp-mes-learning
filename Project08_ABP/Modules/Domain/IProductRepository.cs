using Volo.Abp.Domain.Repositories;

namespace Project08.Domain;

/// <summary>
/// Product Repository 介面（繼承 ABP 的 IRepository，自動獲得基礎 CRUD）
///
/// ABP IRepository&lt;T, TKey&gt; 已包含：
///   GetAsync(id), InsertAsync, UpdateAsync, DeleteAsync,
///   GetListAsync, CountAsync, AnyAsync
///
/// 這裡只需要加入「自訂」的查詢方法
/// </summary>
public interface IProductRepository : IRepository<Product, int>
{
    Task<List<Product>> GetByCategoryAsync(string category);
    Task<List<Product>> GetLowStockAsync(int threshold = 50);
    Task<bool>          NameExistsAsync(string name, int? excludeId = null);
}
