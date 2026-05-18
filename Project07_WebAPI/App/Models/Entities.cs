namespace Project07.Models;

public class Product
{
    public int      Id            { get; set; }
    public string   Name          { get; set; } = string.Empty;
    public string   Category      { get; set; } = string.Empty;
    public decimal  UnitPrice     { get; set; }
    public int      StockQuantity { get; set; }
    public bool     IsActive      { get; set; } = true;
    public DateTime CreatedAt     { get; set; } = DateTime.UtcNow;
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

public enum WorkOrderStatus { Pending, InProgress, Completed, Cancelled }

public class WorkOrder
{
    public int             Id              { get; set; }
    public string          OrderNumber     { get; set; } = string.Empty;
    public int             PlannedQty      { get; set; }
    public int             CompletedQty    { get; set; }
    public WorkOrderStatus Status          { get; set; } = WorkOrderStatus.Pending;
    public string          AssignedMachine { get; set; } = string.Empty;
    public DateTime        CreatedAt       { get; set; } = DateTime.UtcNow;
    public int             ProductId       { get; set; }
    public Product?        Product         { get; set; }
}
