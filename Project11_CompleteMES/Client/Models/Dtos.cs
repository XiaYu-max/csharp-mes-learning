namespace Project11.Client.Models;

// 與 Server DTOs 相同的 record 型別（用於 HTTP 反序列化）
public record ProductDto(int Id, string Name, string Category, decimal UnitPrice,
    int StockQuantity, bool IsActive, decimal TotalValue, string StockStatus);
public record CreateProductDto(string Name, string Category, decimal UnitPrice, int StockQuantity);
public record UpdateProductDto(string Name, string Category, decimal UnitPrice, int StockQuantity, bool IsActive);

public record WorkOrderDto(int Id, string OrderNumber, int ProductId, string ProductName,
    int PlannedQty, int CompletedQty, double CompletionRate, string Status,
    string AssignedMachine, DateTime CreatedAt);
public record CreateWorkOrderDto(int ProductId, int PlannedQty, string AssignedMachine);
public record UpdateProgressDto(int CompletedQty);

public record DashboardDto(int TotalProducts, int TotalWorkOrders, int ActiveWorkOrders,
    int CompletedToday, int LowStockCount, decimal TotalInventoryValue,
    List<WorkOrderDto> RecentWorkOrders, List<ProductDto> LowStockProducts);
