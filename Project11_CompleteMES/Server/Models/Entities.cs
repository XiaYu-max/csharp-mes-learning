using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project11.Server.Models;

// ── 產品實體 ──────────────────────────────────────────
// Python 對比：class Product(models.Model): ...
public class Product
{
    public int     Id            { get; set; }
    [Required, MaxLength(100)]
    public string  Name          { get; set; } = "";
    [MaxLength(50)]
    public string  Category      { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice     { get; set; }
    public int     StockQuantity { get; set; }
    public bool    IsActive      { get; set; } = true;
    public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt   { get; set; }

    // 導航屬性（相當於 Odoo 的 One2many）
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    // 計算屬性（不對映到 DB）
    [NotMapped]
    public decimal TotalValue   => UnitPrice * StockQuantity;
    [NotMapped]
    public string  StockStatus  => StockQuantity <= 0 ? "危急" : StockQuantity < 50 ? "不足" : "正常";
}

// ── 工單實體 ──────────────────────────────────────────
public class WorkOrder
{
    public int     Id              { get; set; }
    [Required, MaxLength(20)]
    public string  OrderNumber     { get; set; } = "";
    public int     ProductId       { get; set; }
    public Product Product         { get; set; } = null!;
    public int     PlannedQty      { get; set; }
    public int     CompletedQty    { get; set; }
    [MaxLength(20)]
    public string  Status          { get; set; } = "Pending";   // Pending/InProgress/Completed
    [MaxLength(50)]
    public string  AssignedMachine { get; set; } = "";
    public DateTime CreatedAt      { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt     { get; set; }
    public DateTime? CompletedAt   { get; set; }

    [NotMapped]
    public double CompletionRate   => PlannedQty > 0 ? (double)CompletedQty / PlannedQty * 100 : 0;
}

// ── 庫存異動記錄 ─────────────────────────────────────
public class StockMovement
{
    public int      Id          { get; set; }
    public int      ProductId   { get; set; }
    public Product  Product     { get; set; } = null!;
    public int      Quantity    { get; set; }   // 正數=入庫，負數=出庫
    [MaxLength(20)]
    public string   Type        { get; set; } = "";  // In/Out/Adjustment
    [MaxLength(200)]
    public string   Note        { get; set; } = "";
    public DateTime CreatedAt   { get; set; } = DateTime.UtcNow;
}
