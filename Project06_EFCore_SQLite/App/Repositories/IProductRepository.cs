using Project06.Models;

namespace Project06.Repositories;

/// <summary>
/// Repository Interface（倉儲介面）
/// 定義「能做什麼」但不寫「怎麼做」→ 讓 EF Core 實作細節可替換。
///
/// Odoo 對比：
///   相當於抽象化 self.env['product.product'] 的常用操作，
///   讓上層程式碼不直接依賴 Odoo ORM。
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?>      GetByIdAsync(int id);
    Task<List<Product>> SearchAsync(string keyword);
    Task<Product>       CreateAsync(Product product);
    Task                UpdateAsync(Product product);
    Task                DeleteAsync(int id);
    Task<bool>          ExistsAsync(int id);
}
