namespace Project09.Client.Models;

// 與 Server 端 DTO 相同的定義（前後端共用資料結構）
// Odoo 對比：相當於 Odoo JSON-RPC 回傳的 dict，在客戶端建立對應的 Python dataclass

public record ProductDto(
    int     Id,
    string  Name,
    string  Category,
    decimal UnitPrice,
    int     StockQuantity,
    bool    IsActive,
    decimal TotalValue,
    string  StockStatus
);

public record CreateProductDto(
    string  Name,
    string  Category,
    decimal UnitPrice,
    int     StockQuantity
);

public record WorkOrderDto(
    int      Id,
    string   OrderNumber,
    int      ProductId,
    string   ProductName,
    int      PlannedQty,
    int      CompletedQty,
    double   CompletionRate,
    string   Status,
    string   AssignedMachine,
    DateTime CreatedAt
);

public record CreateWorkOrderDto(int ProductId, int PlannedQty, string AssignedMachine);
public record ReportWorkOrderDto(int Quantity);
