using Project03.Models;

namespace Project03.Services;

/// <summary>
/// 提供測試用的假資料（模擬資料庫）
/// </summary>
public static class DataService
{
    public static List<Product> GetSampleProducts()
    {
        return new List<Product>
        {
            new() { Id = 1, Name = "PCB 主板 A型",       Category = "電路板",   StockQuantity = 150, UnitPrice = 850.00m,  IsActive = true  },
            new() { Id = 2, Name = "PCB 主板 B型",       Category = "電路板",   StockQuantity = 30,  UnitPrice = 1200.00m, IsActive = true  },
            new() { Id = 3, Name = "散熱風扇 60mm",      Category = "散熱器件", StockQuantity = 500, UnitPrice = 45.00m,   IsActive = true  },
            new() { Id = 4, Name = "散熱風扇 80mm",      Category = "散熱器件", StockQuantity = 8,   UnitPrice = 75.00m,   IsActive = true  },
            new() { Id = 5, Name = "電源供應器 500W",    Category = "電源",     StockQuantity = 80,  UnitPrice = 650.00m,  IsActive = true  },
            new() { Id = 6, Name = "電源供應器 750W",    Category = "電源",     StockQuantity = 0,   UnitPrice = 950.00m,  IsActive = false },
            new() { Id = 7, Name = "記憶體模組 8GB",     Category = "記憶體",   StockQuantity = 200, UnitPrice = 320.00m,  IsActive = true  },
            new() { Id = 8, Name = "記憶體模組 16GB",    Category = "記憶體",   StockQuantity = 120, UnitPrice = 580.00m,  IsActive = true  },
            new() { Id = 9, Name = "固態硬碟 256GB",     Category = "儲存器",   StockQuantity = 45,  UnitPrice = 1100.00m, IsActive = true  },
            new() { Id = 10, Name = "固態硬碟 512GB",    Category = "儲存器",   StockQuantity = 0,   UnitPrice = 1800.00m, IsActive = true  },
        };
    }

    public static List<WorkOrder> GetSampleWorkOrders()
    {
        return new List<WorkOrder>
        {
            new() { OrderNumber = "WO-2024-001", ProductName = "PCB 主板 A型",     PlannedQuantity = 100, CompletedQuantity = 100, Status = WorkOrderStatus.Completed,  StartDate = DateTime.Now.AddDays(-10), AssignedMachine = "SMT-01" },
            new() { OrderNumber = "WO-2024-002", ProductName = "散熱風扇 60mm",    PlannedQuantity = 200, CompletedQuantity = 150, Status = WorkOrderStatus.InProgress,  StartDate = DateTime.Now.AddDays(-3),  AssignedMachine = "CNC-01" },
            new() { OrderNumber = "WO-2024-003", ProductName = "電源供應器 500W",  PlannedQuantity = 50,  CompletedQuantity = 0,   Status = WorkOrderStatus.Pending,     StartDate = DateTime.Now.AddDays(1),   AssignedMachine = "PACK-01" },
            new() { OrderNumber = "WO-2024-004", ProductName = "記憶體模組 8GB",   PlannedQuantity = 150, CompletedQuantity = 150, Status = WorkOrderStatus.Completed,  StartDate = DateTime.Now.AddDays(-15), AssignedMachine = "SMT-02" },
            new() { OrderNumber = "WO-2024-005", ProductName = "PCB 主板 B型",     PlannedQuantity = 80,  CompletedQuantity = 20,  Status = WorkOrderStatus.InProgress,  StartDate = DateTime.Now.AddDays(-2),  AssignedMachine = "SMT-01" },
            new() { OrderNumber = "WO-2024-006", ProductName = "散熱風扇 80mm",    PlannedQuantity = 100, CompletedQuantity = 0,   Status = WorkOrderStatus.Cancelled,   StartDate = DateTime.Now.AddDays(-5),  AssignedMachine = "CNC-02" },
            new() { OrderNumber = "WO-2024-007", ProductName = "固態硬碟 256GB",   PlannedQuantity = 60,  CompletedQuantity = 10,  Status = WorkOrderStatus.InProgress,  StartDate = DateTime.Now.AddDays(-9),  AssignedMachine = "PACK-02" },
            new() { OrderNumber = "WO-2024-008", ProductName = "記憶體模組 16GB",  PlannedQuantity = 90,  CompletedQuantity = 90,  Status = WorkOrderStatus.Completed,  StartDate = DateTime.Now.AddDays(-20), AssignedMachine = "SMT-02" },
        };
    }
}
