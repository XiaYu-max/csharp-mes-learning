namespace Project06.Models;

public enum WorkOrderStatus { Pending, InProgress, Completed, Cancelled }

public class WorkOrder
{
    public int              Id              { get; set; }
    public string           OrderNumber     { get; set; } = string.Empty;
    public int              PlannedQty      { get; set; }
    public int              CompletedQty    { get; set; }
    public WorkOrderStatus  Status          { get; set; } = WorkOrderStatus.Pending;
    public DateTime         CreatedAt       { get; set; } = DateTime.UtcNow;

    // Foreign Key（外鍵）→ Odoo 的 fields.Many2one('product.product')
    public int ProductId { get; set; }
    public Product? Product { get; set; }  // Navigation Property（EF Core 自動 JOIN）
}
