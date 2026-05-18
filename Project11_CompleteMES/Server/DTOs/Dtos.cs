namespace Project11.Server.DTOs;

// ── Product DTOs ─────────────────────────────────────
// Python 對比：Pydantic BaseModel 或 Odoo 的 _fields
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

public record UpdateProductDto(
    string  Name,
    string  Category,
    decimal UnitPrice,
    int     StockQuantity,
    bool    IsActive
);

// ── WorkOrder DTOs ───────────────────────────────────
public record WorkOrderDto(
    int    Id,
    string OrderNumber,
    int    ProductId,
    string ProductName,
    int    PlannedQty,
    int    CompletedQty,
    double CompletionRate,
    string Status,
    string AssignedMachine,
    DateTime CreatedAt
);

public record CreateWorkOrderDto(
    int    ProductId,
    int    PlannedQty,
    string AssignedMachine
);

public record UpdateProgressDto(int CompletedQty);

// ── Dashboard DTO ────────────────────────────────────
public record DashboardDto(
    int     TotalProducts,
    int     TotalWorkOrders,
    int     ActiveWorkOrders,
    int     CompletedToday,
    int     LowStockCount,
    decimal TotalInventoryValue,
    IReadOnlyList<WorkOrderDto> RecentWorkOrders,
    IReadOnlyList<ProductDto>   LowStockProducts
);
