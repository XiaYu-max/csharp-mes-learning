using Project08.Domain;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Project08.Application.Products;

/// <summary>
/// ProductAppService：業務邏輯層
///
/// 繼承 CrudAppService 自動實作：
///   GetAsync, GetListAsync, CreateAsync, UpdateAsync, DeleteAsync
///   （相當於 Odoo 的基礎 CRUD，不用每次自己寫）
///
/// ABP 自動處理：
///   - DTO ↔ Entity 對應（透過 AutoMapper，相當於 Odoo read() 的欄位轉換）
///   - 分頁（PagedResultDto）
///   - 排序（Sorting）
///   - 錯誤處理（EntityNotFoundException）
///
/// Odoo 對比：
///   這個 class = 一個 Odoo model 的所有 @api.model 方法的集合
/// </summary>
public class ProductAppService
    : CrudAppService<Product, ProductDto, int, PagedAndSortedResultRequestDto, CreateUpdateProductDto>,
      IProductAppService
{
    private readonly IProductRepository _productRepo;

    // ABP 透過 DI 自動注入（相當於 Odoo self.env）
    public ProductAppService(IProductRepository productRepo)
        : base(productRepo)  // 傳給 CrudAppService 基底類別
    {
        _productRepo = productRepo;
    }

    // ── 自訂業務方法 ─────────────────────────────────
    public async Task<List<ProductDto>> GetByCategoryAsync(string category)
    {
        var products = await _productRepo.GetByCategoryAsync(category);
        return ObjectMapper.Map<List<Product>, List<ProductDto>>(products);
        //      ^ ABP AutoMapper：相當於 Odoo record.read(['name','price'])
    }

    public async Task AddStockAsync(int id, int quantity)
    {
        // 取得 Entity（不是 DTO！Domain 層操作要用 Entity）
        var product = await _productRepo.GetAsync(id);
        product.AddStock(quantity);  // 呼叫 Domain 的業務方法
        await _productRepo.UpdateAsync(product);
    }

    // ── Override CreateAsync 加入自訂驗證 ────────────
    public override async Task<ProductDto> CreateAsync(CreateUpdateProductDto input)
    {
        // 檢查名稱唯一性（相當於 Odoo 的 SQL constraints）
        if (await _productRepo.NameExistsAsync(input.Name))
            throw new InvalidOperationException($"產品名稱「{input.Name}」已存在");

        return await base.CreateAsync(input);
    }
}
