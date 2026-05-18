using Microsoft.EntityFrameworkCore;
using Project11.Server.Data;
using Project11.Server.DTOs;
using Project11.Server.Models;

namespace Project11.Server.Services;

// ── 產品服務 ──────────────────────────────────────────
public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ProductService : IProductService
{
    private readonly MesDbContext _db;
    public ProductService(MesDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
        => await _db.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Category).ThenBy(p => p.Name)
            .Select(p => ToDto(p))
            .ToListAsync();

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name          = dto.Name,
            Category      = dto.Category,
            UnitPrice     = dto.UnitPrice,
            StockQuantity = dto.StockQuantity
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;

        product.Name          = dto.Name;
        product.Category      = dto.Category;
        product.UnitPrice     = dto.UnitPrice;
        product.StockQuantity = dto.StockQuantity;
        product.IsActive      = dto.IsActive;
        product.UpdatedAt     = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return false;
        product.IsActive = false;   // 軟刪除（相當於 Odoo 的 active = False）
        await _db.SaveChangesAsync();
        return true;
    }

    internal static ProductDto StaticToDto(Product p) => new(
        p.Id, p.Name, p.Category, p.UnitPrice, p.StockQuantity,
        p.IsActive, p.TotalValue, p.StockStatus);
    private static ProductDto ToDto(Product p) => StaticToDto(p);
}

// ── 工單服務 ──────────────────────────────────────────
public interface IWorkOrderService
{
    Task<IReadOnlyList<WorkOrderDto>> GetAllAsync();
    Task<WorkOrderDto?> GetByIdAsync(int id);
    Task<WorkOrderDto>  CreateAsync(CreateWorkOrderDto dto);
    Task<WorkOrderDto?> StartAsync(int id);
    Task<WorkOrderDto?> UpdateProgressAsync(int id, UpdateProgressDto dto);
    Task<WorkOrderDto?> CompleteAsync(int id);
}

public class WorkOrderService : IWorkOrderService
{
    private readonly MesDbContext _db;
    public WorkOrderService(MesDbContext db) => _db = db;

    private IQueryable<WorkOrder> WithProduct() => _db.WorkOrders.Include(w => w.Product);

    public async Task<IReadOnlyList<WorkOrderDto>> GetAllAsync()
        => await WithProduct().OrderByDescending(w => w.CreatedAt)
            .Select(w => ToDto(w)).ToListAsync();

    public async Task<WorkOrderDto?> GetByIdAsync(int id)
    {
        var wo = await WithProduct().FirstOrDefaultAsync(w => w.Id == id);
        return wo is null ? null : ToDto(wo);
    }

    public async Task<WorkOrderDto> CreateAsync(CreateWorkOrderDto dto)
    {
        var count = await _db.WorkOrders.CountAsync();
        var wo = new WorkOrder
        {
            OrderNumber     = $"WO-{DateTime.Now:yyyy}-{count + 1:D3}",
            ProductId       = dto.ProductId,
            PlannedQty      = dto.PlannedQty,
            AssignedMachine = dto.AssignedMachine,
            Status          = "Pending"
        };
        _db.WorkOrders.Add(wo);
        await _db.SaveChangesAsync();
        await _db.Entry(wo).Reference(w => w.Product).LoadAsync();
        return ToDto(wo);
    }

    public async Task<WorkOrderDto?> StartAsync(int id)
    {
        var wo = await WithProduct().FirstOrDefaultAsync(w => w.Id == id);
        if (wo is null || wo.Status != "Pending") return null;
        wo.Status    = "InProgress";
        wo.StartedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ToDto(wo);
    }

    public async Task<WorkOrderDto?> UpdateProgressAsync(int id, UpdateProgressDto dto)
    {
        var wo = await WithProduct().FirstOrDefaultAsync(w => w.Id == id);
        if (wo is null) return null;
        wo.CompletedQty = dto.CompletedQty;
        if (wo.CompletedQty >= wo.PlannedQty)
        {
            wo.Status      = "Completed";
            wo.CompletedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return ToDto(wo);
    }

    public async Task<WorkOrderDto?> CompleteAsync(int id)
    {
        var wo = await WithProduct().FirstOrDefaultAsync(w => w.Id == id);
        if (wo is null) return null;
        wo.Status       = "Completed";
        wo.CompletedQty = wo.PlannedQty;
        wo.CompletedAt  = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ToDto(wo);
    }

    internal static WorkOrderDto StaticToDto(WorkOrder w) => new(
        w.Id, w.OrderNumber, w.ProductId, w.Product?.Name ?? "",
        w.PlannedQty, w.CompletedQty, w.CompletionRate,
        w.Status, w.AssignedMachine, w.CreatedAt);
    private static WorkOrderDto ToDto(WorkOrder w) => StaticToDto(w);
}

// ── Dashboard 服務 ────────────────────────────────────
public class DashboardService
{
    private readonly MesDbContext _db;
    public DashboardService(MesDbContext db) => _db = db;

    public async Task<DashboardDto> GetAsync()
    {
        var today = DateTime.UtcNow.Date;

        var products   = await _db.Products.Where(p => p.IsActive).ToListAsync();
        var workOrders = await _db.WorkOrders.Include(w => w.Product)
                                             .OrderByDescending(w => w.CreatedAt)
                                             .ToListAsync();

        var recentWOs    = workOrders.Take(5).Select(w => WorkOrderService.StaticToDto(w)).ToList();
        var lowStockProds= products.Where(p => p.StockStatus != "正常")
                                   .Select(p => ProductService.StaticToDto(p)).ToList();

        return new DashboardDto(
            TotalProducts       : products.Count,
            TotalWorkOrders     : workOrders.Count,
            ActiveWorkOrders    : workOrders.Count(w => w.Status == "InProgress"),
            CompletedToday      : workOrders.Count(w => w.Status == "Completed" && w.CompletedAt >= today),
            LowStockCount       : lowStockProds.Count,
            TotalInventoryValue : products.Sum(p => p.TotalValue),
            RecentWorkOrders    : recentWOs,
            LowStockProducts    : lowStockProds
        );
    }
}
