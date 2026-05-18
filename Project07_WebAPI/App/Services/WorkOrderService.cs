using Microsoft.EntityFrameworkCore;
using Project07.Data;
using Project07.DTOs;
using Project07.Models;

namespace Project07.Services;

public interface IWorkOrderService
{
    Task<List<WorkOrderDto>> GetAllAsync(string? status = null);
    Task<WorkOrderDto?>      GetByIdAsync(int id);
    Task<WorkOrderDto>       CreateAsync(CreateWorkOrderDto dto);
    Task<WorkOrderDto?>      ReportAsync(int id, ReportWorkOrderDto dto);
    Task<WorkOrderDto?>      StartAsync(int id);
}

public class WorkOrderService : IWorkOrderService
{
    private readonly MesDbContext _db;
    public WorkOrderService(MesDbContext db) => _db = db;

    private static WorkOrderDto ToDto(WorkOrder wo) => new(
        wo.Id, wo.OrderNumber, wo.ProductId,
        wo.Product?.Name ?? "",
        wo.PlannedQty, wo.CompletedQty,
        wo.PlannedQty > 0 ? (double)wo.CompletedQty / wo.PlannedQty * 100 : 0,
        wo.Status.ToString(), wo.AssignedMachine, wo.CreatedAt
    );

    public async Task<List<WorkOrderDto>> GetAllAsync(string? status = null)
    {
        var query = _db.WorkOrders.Include(w => w.Product).AsQueryable();
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<WorkOrderStatus>(status, out var s))
            query = query.Where(w => w.Status == s);
        return await query.OrderByDescending(w => w.CreatedAt).Select(w => ToDto(w)).ToListAsync();
    }

    public async Task<WorkOrderDto?> GetByIdAsync(int id)
    {
        var wo = await _db.WorkOrders.Include(w => w.Product).FirstOrDefaultAsync(w => w.Id == id);
        return wo is null ? null : ToDto(wo);
    }

    public async Task<WorkOrderDto> CreateAsync(CreateWorkOrderDto dto)
    {
        var orderNo = $"WO-{DateTime.Now:yyyyMMdd}-{_db.WorkOrders.Count() + 1:D3}";
        var wo = new WorkOrder
        {
            OrderNumber = orderNo, ProductId = dto.ProductId,
            PlannedQty = dto.PlannedQty, AssignedMachine = dto.AssignedMachine
        };
        _db.WorkOrders.Add(wo);
        await _db.SaveChangesAsync();
        await _db.Entry(wo).Reference(w => w.Product).LoadAsync();
        return ToDto(wo);
    }

    public async Task<WorkOrderDto?> ReportAsync(int id, ReportWorkOrderDto dto)
    {
        var wo = await _db.WorkOrders.Include(w => w.Product).FirstOrDefaultAsync(w => w.Id == id);
        if (wo is null) return null;
        wo.CompletedQty = Math.Min(wo.CompletedQty + dto.Quantity, wo.PlannedQty);
        if (wo.CompletedQty >= wo.PlannedQty) wo.Status = WorkOrderStatus.Completed;
        else if (wo.Status == WorkOrderStatus.Pending) wo.Status = WorkOrderStatus.InProgress;
        await _db.SaveChangesAsync();
        return ToDto(wo);
    }

    public async Task<WorkOrderDto?> StartAsync(int id)
    {
        var wo = await _db.WorkOrders.Include(w => w.Product).FirstOrDefaultAsync(w => w.Id == id);
        if (wo is null || wo.Status != WorkOrderStatus.Pending) return null;
        wo.Status = WorkOrderStatus.InProgress;
        await _db.SaveChangesAsync();
        return ToDto(wo);
    }
}
