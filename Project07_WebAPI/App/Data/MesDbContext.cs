using Microsoft.EntityFrameworkCore;
using Project07.Models;

namespace Project07.Data;

public class MesDbContext : DbContext
{
    public MesDbContext(DbContextOptions<MesDbContext> options) : base(options) { }

    public DbSet<Product>   Products   { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id=1, Name="PCB 主板 A型",    Category="電路板",   UnitPrice=850m,  StockQuantity=150 },
            new Product { Id=2, Name="PCB 主板 B型",    Category="電路板",   UnitPrice=1200m, StockQuantity=30  },
            new Product { Id=3, Name="散熱風扇 60mm",   Category="散熱器件", UnitPrice=45m,   StockQuantity=500 },
            new Product { Id=4, Name="電源供應器 500W", Category="電源",     UnitPrice=650m,  StockQuantity=80  }
        );
        modelBuilder.Entity<WorkOrder>().HasData(
            new WorkOrder { Id=1, OrderNumber="WO-001", PlannedQty=100, CompletedQty=100, Status=WorkOrderStatus.Completed,  AssignedMachine="SMT-01", ProductId=1 },
            new WorkOrder { Id=2, OrderNumber="WO-002", PlannedQty=200, CompletedQty=150, Status=WorkOrderStatus.InProgress, AssignedMachine="CNC-01", ProductId=3 }
        );
    }
}
