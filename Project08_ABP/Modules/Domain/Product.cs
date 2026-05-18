using Volo.Abp.Domain.Entities.Auditing;

namespace Project08.Domain;

/// <summary>
/// ABP Entity（領域實體）
///
/// 繼承 AuditedAggregateRoot 會自動加入：
///   CreationTime, CreatorId, LastModificationTime, LastModifierId
///
/// Odoo 對比：
///   相當於繼承 models.Model，Odoo 也會自動加入 create_date, write_date, create_uid 等。
///   AggregateRoot = 聚合根（DDD 概念），代表這個 Entity 是獨立的業務單位。
/// </summary>
public class Product : AuditedAggregateRoot<int>
{
    // ABP 規範：Entity 的屬性只能透過建構子或方法修改（保護業務邏輯）
    public string  Name          { get; private set; } = string.Empty;
    public string  Category      { get; private set; } = string.Empty;
    public decimal UnitPrice     { get; private set; }
    public int     StockQuantity { get; private set; }
    public bool    IsActive      { get; private set; } = true;

    // EF Core 需要無參數建構子（不公開）
    private Product() { }

    // 公開建構子（強制傳入必填欄位）
    public Product(string name, string category, decimal unitPrice, int stockQuantity)
    {
        Name          = name;
        Category      = category;
        UnitPrice     = unitPrice;
        StockQuantity = stockQuantity;
    }

    // 業務方法（相當於 Odoo @api.multi def action_xxx）
    public void UpdateInfo(string name, string category, decimal unitPrice)
    {
        Name      = name;
        Category  = category;
        UnitPrice = unitPrice;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("補貨數量必須大於 0");
        StockQuantity += quantity;
    }

    public void ConsumeStock(int quantity)
    {
        if (quantity > StockQuantity)
            throw new InvalidOperationException($"庫存不足：現有 {StockQuantity}，需要 {quantity}");
        StockQuantity -= quantity;
    }

    public void Deactivate() => IsActive = false;
    public void Activate()   => IsActive = true;
}
