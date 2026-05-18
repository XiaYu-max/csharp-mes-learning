namespace Project03.Models;

public enum WorkOrderStatus
{
    Pending,     // 待執行
    InProgress,  // 進行中
    Completed,   // 已完工
    Cancelled    // 已取消
}

/// <summary>
/// 工單資料模型
/// </summary>
public class WorkOrder
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public WorkOrderStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public string AssignedMachine { get; set; } = string.Empty;

    // 計算屬性：完工率（%）
    public double CompletionRate =>
        PlannedQuantity > 0
            ? (double)CompletedQuantity / PlannedQuantity * 100
            : 0;

    // 計算屬性：是否逾期（已過 StartDate 超過 7 天但未完工）
    public bool IsOverdue =>
        Status != WorkOrderStatus.Completed &&
        Status != WorkOrderStatus.Cancelled &&
        DateTime.Now > StartDate.AddDays(7);
}
