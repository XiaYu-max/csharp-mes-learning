using Microsoft.EntityFrameworkCore;
using Project11.Server.Models;

namespace Project11.Server.Data;

public class MesDbContext : DbContext
{
    public MesDbContext(DbContextOptions<MesDbContext> options) : base(options) { }

    public DbSet<Product>       Products       => Set<Product>();
    public DbSet<WorkOrder>     WorkOrders     => Set<WorkOrder>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed Data（初始資料，相當於 Odoo data XML）
        modelBuilder.Entity<Product>().HasData(
            new Product { Id=1, Name="螺絲 M8×20",   Category="緊固件",   UnitPrice=2.5m,   StockQuantity=1200, CreatedAt=DateTime.UtcNow },
            new Product { Id=2, Name="馬達外殼",      Category="機械零件", UnitPrice=450m,   StockQuantity=30,   CreatedAt=DateTime.UtcNow },
            new Product { Id=3, Name="控制面板",      Category="電子零件", UnitPrice=1200m,  StockQuantity=5,    CreatedAt=DateTime.UtcNow },
            new Product { Id=4, Name="感測器支架",    Category="機械零件", UnitPrice=80m,    StockQuantity=500,  CreatedAt=DateTime.UtcNow },
            new Product { Id=5, Name="軸承座",        Category="機械零件", UnitPrice=150m,   StockQuantity=20,   CreatedAt=DateTime.UtcNow }
        );

        modelBuilder.Entity<WorkOrder>().HasData(
            new WorkOrder { Id=1, OrderNumber="WO-2024-001", ProductId=1, PlannedQty=500, CompletedQty=500, Status="Completed",  AssignedMachine="CNC-01", CreatedAt=DateTime.UtcNow },
            new WorkOrder { Id=2, OrderNumber="WO-2024-002", ProductId=2, PlannedQty=200, CompletedQty=150, Status="InProgress", AssignedMachine="CNC-02", CreatedAt=DateTime.UtcNow },
            new WorkOrder { Id=3, OrderNumber="WO-2024-003", ProductId=3, PlannedQty=100, CompletedQty=30,  Status="InProgress", AssignedMachine="ASSY-01", CreatedAt=DateTime.UtcNow },
            new WorkOrder { Id=4, OrderNumber="WO-2024-004", ProductId=4, PlannedQty=300, CompletedQty=0,   Status="Pending",    AssignedMachine="CNC-03", CreatedAt=DateTime.UtcNow }
        );
    }
}
