using Microsoft.EntityFrameworkCore;
using Project06.Models;

namespace Project06.Data;

/// <summary>
/// 資料庫 Context：EF Core 的核心類別，管理所有資料表與連線。
///
/// Odoo 對比：
///   相當於 self.env（存取所有 model 的入口）。
///   DbSet<T> = 一個資料表（相當於 self.env['model.name']）。
///   SaveChanges() = Odoo 的 self._cr.commit()（把暫存的異動寫入資料庫）。
/// </summary>
public class MesDbContext : DbContext
{
    // DbSet = 資料表（EF Core 用這個對應 SQL Table）
    public DbSet<Product>   Products   { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // 使用 SQLite，檔案存在目前目錄（學習用）
        // 生產環境改成：options.UseSqlServer("connection string")
        options.UseSqlite("Data Source=mes_learning.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 設定 Product 資料表的 Seed Data（初始測試資料）
        // Odoo 對比：相當於在模組安裝時執行 demo data
        modelBuilder.Entity<Product>().HasData(
            new Product { Id=1, Name="PCB 主板 A型",    Category="電路板",   UnitPrice=850m,  StockQuantity=150 },
            new Product { Id=2, Name="PCB 主板 B型",    Category="電路板",   UnitPrice=1200m, StockQuantity=30  },
            new Product { Id=3, Name="散熱風扇 60mm",   Category="散熱器件", UnitPrice=45m,   StockQuantity=500 },
            new Product { Id=4, Name="電源供應器 500W", Category="電源",     UnitPrice=650m,  StockQuantity=80  }
        );

        modelBuilder.Entity<WorkOrder>().HasData(
            new WorkOrder { Id=1, OrderNumber="WO-001", PlannedQty=100, CompletedQty=100, Status=WorkOrderStatus.Completed,  ProductId=1 },
            new WorkOrder { Id=2, OrderNumber="WO-002", PlannedQty=200, CompletedQty=150, Status=WorkOrderStatus.InProgress, ProductId=3 },
            new WorkOrder { Id=3, OrderNumber="WO-003", PlannedQty=50,  CompletedQty=0,   Status=WorkOrderStatus.Pending,    ProductId=4 }
        );
    }
}
