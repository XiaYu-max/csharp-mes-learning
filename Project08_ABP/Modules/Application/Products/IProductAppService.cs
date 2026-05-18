using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Project08.Application.Products;

// ── DTOs ─────────────────────────────────────────────
// Odoo 對比：相當於 wizard fields 或 JSON-RPC 的 kwargs/return value

public class ProductDto : AuditedEntityDto<int>   // 包含 CreationTime 等審計欄位
{
    public string  Name          { get; set; } = string.Empty;
    public string  Category      { get; set; } = string.Empty;
    public decimal UnitPrice     { get; set; }
    public int     StockQuantity { get; set; }
    public bool    IsActive      { get; set; }
    public decimal TotalValue    => UnitPrice * StockQuantity;
}

public class CreateUpdateProductDto
{
    public string  Name          { get; set; } = string.Empty;
    public string  Category      { get; set; } = string.Empty;
    public decimal UnitPrice     { get; set; }
    public int     StockQuantity { get; set; }
}

// ── AppService 介面 ──────────────────────────────────
// 繼承 ICrudAppService 自動獲得 CRUD 方法（相當於 Odoo 的 @api.model 方法集合）
public interface IProductAppService
    : ICrudAppService<ProductDto, int, PagedAndSortedResultRequestDto, CreateUpdateProductDto>
{
    Task<List<ProductDto>> GetByCategoryAsync(string category);
    Task                   AddStockAsync(int id, int quantity);
}
