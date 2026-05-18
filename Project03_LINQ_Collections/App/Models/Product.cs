namespace Project03.Models;

/// <summary>
/// 產品資料模型
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }

    // 計算屬性：庫存是否不足（低於 50）
    public bool IsLowStock => StockQuantity < 50;

    // 計算屬性：總庫存金額
    public decimal TotalStockValue => UnitPrice * StockQuantity;
}
