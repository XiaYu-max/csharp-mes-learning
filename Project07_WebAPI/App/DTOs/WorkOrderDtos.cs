namespace Project07.DTOs;

public record CreateWorkOrderDto(
    int    ProductId,
    int    PlannedQty,
    string AssignedMachine
);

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

public record ReportWorkOrderDto(int Quantity);
