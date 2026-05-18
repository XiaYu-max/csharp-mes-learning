namespace Project10.Models;

public record ProductReportItem(
    int     Id,
    string  Name,
    string  Category,
    decimal UnitPrice,
    int     StockQuantity,
    decimal TotalValue,
    string  StockStatus
);

public record WorkOrderReportItem(
    string   OrderNumber,
    string   ProductName,
    int      PlannedQty,
    int      CompletedQty,
    double   CompletionRate,
    string   Status,
    string   AssignedMachine,
    DateTime CreatedAt
);

public record ProductionDailyReport(
    DateTime   ReportDate,
    string     PreparedBy,
    List<WorkOrderReportItem> WorkOrders,
    List<ProductReportItem>   Products
);
