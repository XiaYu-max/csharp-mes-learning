using Project03.Models;
using Project03.Services;

// 確保中文在 Windows 終端機正確顯示
Console.OutputEncoding = System.Text.Encoding.UTF8;

var products   = DataService.GetSampleProducts();
var workOrders = DataService.GetSampleWorkOrders();

PrintHeader("Project 03：LINQ + 集合操作   MES 工廠資料查詢");

// ═══════════════════════════════════════════════════════
// 示範 1：Where — 過濾
// ═══════════════════════════════════════════════════════
PrintSection("示範 1：Where — 庫存不足的啟用產品（庫存 < 50）");

var lowStock = products
    .Where(p => p.IsActive && p.StockQuantity < 50)
    .ToList();

foreach (var p in lowStock)
    Console.WriteLine($"  ⚠  {p.Name,-20} 庫存：{p.StockQuantity,4} 個");

// ═══════════════════════════════════════════════════════
// 示範 2：Select — 投影（只取需要的欄位）
// ═══════════════════════════════════════════════════════
PrintSection("示範 2：Select — 取出啟用產品的名稱清單");

var activeNames = products
    .Where(p => p.IsActive)
    .Select(p => p.Name)
    .ToList();

activeNames.ForEach(name => Console.WriteLine($"  • {name}"));

// ═══════════════════════════════════════════════════════
// 示範 3：OrderBy / OrderByDescending — 排序
// ═══════════════════════════════════════════════════════
PrintSection("示範 3：OrderBy — 依庫存量由少到多");

var sortedByStock = products
    .OrderBy(p => p.StockQuantity)
    .ToList();

foreach (var p in sortedByStock)
    Console.WriteLine($"  {p.Name,-22} 庫存：{p.StockQuantity,5} 個   單價：{p.UnitPrice,9:C}");

// ═══════════════════════════════════════════════════════
// 示範 4：GroupBy — 分組統計
// ═══════════════════════════════════════════════════════
PrintSection("示範 4：GroupBy — 依類別統計品項數與總庫存");

var grouped = products
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category   = g.Key,
        ItemCount  = g.Count(),
        TotalStock = g.Sum(p => p.StockQuantity),
        TotalValue = g.Sum(p => p.TotalStockValue)
    })
    .OrderByDescending(g => g.TotalValue);

foreach (var g in grouped)
    Console.WriteLine($"  [{g.Category,-6}]  品項：{g.ItemCount} 個   總庫存：{g.TotalStock,5}   總值：{g.TotalValue,12:C}");

// ═══════════════════════════════════════════════════════
// 示範 5：Aggregate（Count / Sum / Average）
// ═══════════════════════════════════════════════════════
PrintSection("示範 5：Aggregate — 庫存全局統計");

var activeProducts = products.Where(p => p.IsActive).ToList();

Console.WriteLine($"  總產品數     ：{products.Count}");
Console.WriteLine($"  啟用中       ：{activeProducts.Count}");
Console.WriteLine($"  停用中       ：{products.Count(p => !p.IsActive)}");
Console.WriteLine($"  庫存為零     ：{products.Count(p => p.StockQuantity == 0)}");
Console.WriteLine($"  總庫存金額   ：{activeProducts.Sum(p => p.TotalStockValue):C}");
Console.WriteLine($"  平均庫存數量 ：{activeProducts.Average(p => p.StockQuantity):F1} 個");

// ═══════════════════════════════════════════════════════
// 示範 6：工單狀態查詢（多條件 Where + OrderBy）
// ═══════════════════════════════════════════════════════
PrintSection("示範 6：工單查詢 — 進行中的工單（依完工率降序）");

var inProgress = workOrders
    .Where(wo => wo.Status == WorkOrderStatus.InProgress)
    .OrderByDescending(wo => wo.CompletionRate)
    .ToList();

foreach (var wo in inProgress)
{
    string bar = BuildProgressBar(wo.CompletionRate);
    Console.WriteLine($"  {wo.OrderNumber}  {wo.ProductName,-18} {bar}  {wo.CompletionRate:F1}%  [{wo.AssignedMachine}]");
}

// ═══════════════════════════════════════════════════════
// 示範 7：ToDictionary — 快速查找
// ═══════════════════════════════════════════════════════
PrintSection("示範 7：ToDictionary — 依 ID 建立查找字典");

var productDict = products.ToDictionary(p => p.Id);

int[] searchIds = { 1, 5, 9 };
foreach (int id in searchIds)
{
    if (productDict.TryGetValue(id, out var found))
        Console.WriteLine($"  ID={id} → {found.Name,-22} 單價：{found.UnitPrice:C}");
    else
        Console.WriteLine($"  ID={id} → 找不到");
}

// ═══════════════════════════════════════════════════════
Console.WriteLine();
Console.WriteLine("  練習題請參考 README.md，完成後更新 CONTINUE_PROMPT.md");
Console.WriteLine(new string('═', 60));

// ─── 輔助方法 ───────────────────────────────────────────

static void PrintHeader(string title)
{
    Console.WriteLine(new string('═', 60));
    Console.WriteLine($"  {title}");
    Console.WriteLine(new string('═', 60));
    Console.WriteLine();
}

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine($"【{title}】");
}

static string BuildProgressBar(double rate)
{
    int filled = (int)(rate / 10);
    return "[" + new string('█', filled) + new string('░', 10 - filled) + "]";
}
