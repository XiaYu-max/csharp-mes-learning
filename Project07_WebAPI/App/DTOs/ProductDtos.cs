namespace Project07.DTOs;

// ── Request DTOs（接收前端送來的資料）──────────────────
// Odoo 對比：相當於 wizard fields 或 api.onchange 的輸入參數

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

// ── Response DTOs（回傳給前端的資料）──────────────────
// Odoo 對比：相當於 fields.read() 的回傳格式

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

public record ProductSummaryDto(
    int     TotalCount,
    int     ActiveCount,
    int     LowStockCount,
    decimal TotalInventoryValue
);
