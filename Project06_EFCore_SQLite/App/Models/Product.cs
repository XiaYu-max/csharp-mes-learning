namespace Project06.Models;

/// <summary>
/// EF Core Entity（資料庫實體）
///
/// Odoo 對比：
///   相當於 Odoo 的 models.Model。
///   屬性 = Odoo 的 fields.Char / fields.Integer 等。
///   [Key] 等 Attribute = Odoo 的欄位參數（required=True, index=True）。
/// </summary>
public class Product
{
    public int     Id            { get; set; }  // EF Core 自動識別為 Primary Key
    public string  Name          { get; set; } = string.Empty;
    public string  Category      { get; set; } = string.Empty;
    public decimal UnitPrice     { get; set; }
    public int     StockQuantity { get; set; }
    public bool    IsActive      { get; set; } = true;
    public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;

    // Navigation Property（一對多關聯：一個產品有多張工單）
    // Odoo 對比：相當於 fields.One2many('sale.order.line', 'product_id')
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
