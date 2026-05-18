using Microsoft.EntityFrameworkCore;
using Project06.Data;
using Project06.Models;
using Project06.Repositories;

Console.OutputEncoding = System.Text.Encoding.UTF8;

PrintHeader("Project 06：EF Core + SQLite   MES 資料庫操作");

// ── 初始化資料庫 ────────────────────────────────────────
// Odoo 對比：相當於 odoo-bin -d database --update=module
await using var db = new MesDbContext();
await db.Database.EnsureDeletedAsync();   // 每次執行都重建（學習用）
await db.Database.MigrateAsync();         // 套用 Migrations（建立資料表 + Seed Data）

PrintSection("資料庫初始化完成（SQLite: mes_learning.db）");

// ── Repository 使用（相當於 Odoo 的 self.env['model']）──
IProductRepository repo = new ProductRepository(db);

// 1. 查詢所有產品
PrintSection("① 查詢所有產品（GetAllAsync）");
var products = await repo.GetAllAsync();
foreach (var p in products)
    Console.WriteLine($"  [{p.Id}] {p.Name,-22} {p.Category,-8}  NT${p.UnitPrice,6}  庫存：{p.StockQuantity,4}");

// 2. 新增產品
PrintSection("② 新增產品（CreateAsync）");
var newProduct = new Product
{
    Name          = "散熱膏 8W/mK",
    Category      = "散熱器件",
    UnitPrice     = 120m,
    StockQuantity = 300
};
await repo.CreateAsync(newProduct);
Console.WriteLine($"  ✅ 新增成功！ID = {newProduct.Id}，名稱 = {newProduct.Name}");

// 3. 搜尋
PrintSection("③ 搜尋「散熱」（SearchAsync）");
var results = await repo.SearchAsync("散熱");
results.ForEach(p => Console.WriteLine($"  找到：[{p.Id}] {p.Name}"));

// 4. 更新
PrintSection("④ 更新庫存（UpdateAsync）");
var toUpdate = await repo.GetByIdAsync(1);
if (toUpdate is not null)
{
    int oldQty = toUpdate.StockQuantity;
    toUpdate.StockQuantity += 50;
    await repo.UpdateAsync(toUpdate);
    Console.WriteLine($"  ✅ {toUpdate.Name} 庫存：{oldQty} → {toUpdate.StockQuantity}");
}

// 5. 刪除
PrintSection("⑤ 刪除產品（DeleteAsync）");
await repo.DeleteAsync(newProduct.Id);
Console.WriteLine($"  ✅ ID={newProduct.Id} 已刪除");

// 6. 顯示工單（JOIN 查詢）
PrintSection("⑥ 含工單的產品清單（Include = SQL JOIN）");
var withOrders = await repo.GetAllAsync();
foreach (var p in withOrders)
{
    Console.WriteLine($"  📦 {p.Name}  (工單數：{p.WorkOrders.Count})");
    foreach (var wo in p.WorkOrders)
        Console.WriteLine($"       └─ {wo.OrderNumber}  {wo.Status}  {wo.CompletedQty}/{wo.PlannedQty}");
}

// 7. 進階 LINQ（直接操作 DbContext，不透過 Repository）
PrintSection("⑦ 進階查詢：依類別統計庫存（GroupBy + Sum）");
var grouped = await db.Products
    .GroupBy(p => p.Category)
    .Select(g => new { Category = g.Key, Count = g.Count(), TotalStock = g.Sum(p => p.StockQuantity) })
    .OrderByDescending(g => g.TotalStock)
    .ToListAsync();

foreach (var g in grouped)
    Console.WriteLine($"  [{g.Category,-8}]  {g.Count} 項  總庫存：{g.TotalStock}");

Console.WriteLine();
Console.WriteLine("  ✅ 所有操作完成！資料庫檔案：mes_learning.db");
Console.WriteLine(new string('═', 60));

static void PrintHeader(string title)
{
    Console.WriteLine(new string('═', 60));
    Console.WriteLine($"  {title}");
    Console.WriteLine(new string('═', 60));
}
static void PrintSection(string title) => Console.WriteLine($"\n【{title}】");
