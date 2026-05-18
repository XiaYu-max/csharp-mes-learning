using Project10.Models;
using Project10.Reports;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

// QuestPDF 授權設定（社群版，免費且開源）
QuestPDF.Settings.License = LicenseType.Community;

Console.WriteLine("═══════════════════════════════════════");
Console.WriteLine("  Project 10 — QuestPDF 報表系統");
Console.WriteLine("═══════════════════════════════════════");
Console.WriteLine();

// ── 建立測試資料（模擬從 API / DB 取得）───────────────
var report = new ProductionDailyReport(
    ReportDate: DateTime.Today,
    PreparedBy: "系統管理員",
    WorkOrders:
    [
        new("WO-2024-001", "螺絲 M8×20", 500, 500, 100.0, "Completed",    "CNC-01", DateTime.Today.AddHours(-8)),
        new("WO-2024-002", "馬達外殼",   200, 150,  75.0, "InProgress",   "CNC-02", DateTime.Today.AddHours(-6)),
        new("WO-2024-003", "控制面板",   100,  30,  30.0, "InProgress",   "ASSEMBLY-01", DateTime.Today.AddHours(-4)),
        new("WO-2024-004", "感測器支架",  300, 300, 100.0, "Completed",   "CNC-03", DateTime.Today.AddHours(-10)),
        new("WO-2024-005", "軸承座",      80,   0,   0.0, "Pending",      "CNC-01", DateTime.Today),
    ],
    Products:
    [
        new(1, "螺絲 M8×20",  "緊固件",   2.5m,  1200, 3000m,  "正常"),
        new(2, "馬達外殼",    "機械零件", 450m,     30, 13500m, "不足"),
        new(3, "控制面板",    "電子零件", 1200m,     5,  6000m, "危急"),
        new(4, "感測器支架",  "機械零件",  80m,   500, 40000m, "正常"),
        new(5, "軸承座",      "機械零件", 150m,    20,  3000m, "不足"),
    ]
);

// ── 生成 PDF ─────────────────────────────────────────
// Python 對比：
//   doc = SimpleDocTemplate("report.pdf")
//   doc.build(story)
//
// QuestPDF 只需要：
//   document.GeneratePdf("output.pdf")
//
var outputPath = Path.Combine(AppContext.BaseDirectory, "production_report.pdf");
var document   = new ProductionDailyReportDocument(report);
document.GeneratePdf(outputPath);

Console.WriteLine($"✅ PDF 已生成：{outputPath}");
Console.WriteLine();
Console.WriteLine("📊 報表摘要：");
Console.WriteLine($"   - 工單數量：{report.WorkOrders.Count} 筆");
Console.WriteLine($"   - 產品數量：{report.Products.Count} 筆");
Console.WriteLine($"   - 完工工單：{report.WorkOrders.Count(w => w.Status == "Completed")} 筆");
Console.WriteLine($"   - 庫存預警：{report.Products.Count(p => p.StockStatus != "正常")} 項");
Console.WriteLine();
Console.WriteLine("請到以下路徑開啟 PDF 檔案：");
Console.WriteLine($"   {outputPath}");

// 選擇性：自動開啟（Windows 限定）
try
{
    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
    {
        FileName  = outputPath,
        UseShellExecute = true
    });
}
catch
{
    // 靜默忽略（Linux/Mac 上可能無法開啟）
}
