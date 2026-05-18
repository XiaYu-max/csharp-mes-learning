namespace Project04.Models;

/// <summary>
/// 產品資料模型
/// Odoo 對比：相當於 Odoo 的 product.product 模型
/// </summary>
public class Product
{
    public int    Id            { get; set; }
    public string Name         { get; set; } = string.Empty;
    public string Category     { get; set; } = string.Empty;
    public decimal UnitPrice   { get; set; }
    public int    StockQuantity{ get; set; }
    public bool   IsActive     { get; set; }

    // 計算屬性（相當於 Odoo @api.depends computed field）
    public decimal TotalValue      => UnitPrice * StockQuantity;
    public bool    IsLowStock      => StockQuantity < 50;

    // 供 DataGrid 顯示用的格式化文字
    public string StockStatusText  =>
        StockQuantity == 0    ? "❌ 缺料" :
        StockQuantity < 50    ? "⚠  不足" :
                                "✅ 正常";

    public string ActiveText       => IsActive ? "✅ 啟用" : "❌ 停用";
}
