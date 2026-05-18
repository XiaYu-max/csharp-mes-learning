namespace Project05.Models;

public enum WorkOrderStatus
{
    Pending,     // 待執行
    InProgress,  // 進行中
    Completed,   // 已完工
    Cancelled    // 已取消
}

public class WorkOrder
{
    public int              Id               { get; set; }
    public string           OrderNumber      { get; set; } = string.Empty;
    public string           ProductName      { get; set; } = string.Empty;
    public int              PlannedQty       { get; set; }
    public int              CompletedQty     { get; set; }
    public WorkOrderStatus  Status           { get; set; }
    public string           AssignedMachine  { get; set; } = string.Empty;
    public DateTime         CreatedAt        { get; set; }

    public double CompletionRate =>
        PlannedQty > 0 ? (double)CompletedQty / PlannedQty * 100 : 0;

    public string StatusText => Status switch
    {
        WorkOrderStatus.Pending    => "⏳ 待執行",
        WorkOrderStatus.InProgress => "🔄 進行中",
        WorkOrderStatus.Completed  => "✅ 已完工",
        WorkOrderStatus.Cancelled  => "❌ 已取消",
        _                          => Status.ToString()
    };
}
