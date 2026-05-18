using Project10.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Project10.Reports;

/// <summary>
/// 生產日報表（QuestPDF）
///
/// Python 對比：
///   相當於用 Python reportlab 建立 PDF：
///     from reportlab.platypus import SimpleDocTemplate, Table
///     doc = SimpleDocTemplate("report.pdf")
///     doc.build([table, paragraph])
///
///   QuestPDF 用 Fluent API（方法鏈結）設計版面，語法更直覺。
///   Python 版：需要手動計算位置
///   C# 版：聲明式（宣告你要什麼，不管位置）
/// </summary>
public class ProductionDailyReportDocument : IDocument
{
    private readonly ProductionDailyReport _data;

    // 定義顏色
    private static readonly string PrimaryColor  = "#1565C0";
    private static readonly string HeaderBg      = "#E3F2FD";
    private static readonly string AlternateBg   = "#F9F9F9";
    private static readonly string GreenText     = "#2E7D32";
    private static readonly string OrangeText    = "#E65100";
    private static readonly string RedText       = "#C62828";

    public ProductionDailyReportDocument(ProductionDailyReport data) => _data = data;

    public DocumentMetadata GetMetadata()
    {
        var meta = DocumentMetadata.Default;
        meta.Title   = $"生產日報表_{_data.ReportDate:yyyyMMdd}";
        meta.Author  = _data.PreparedBy;
        meta.Creator = "MES System";
        return meta;
    }

    // ── 主要渲染方法（相當於 Python reportlab 的 build）──
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.DefaultTextStyle(t => t.FontFamily("Microsoft JhengHei").FontSize(10));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Background(PrimaryColor).Padding(12).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("🏭 MES 生產日報表")
                        .FontSize(20).FontColor(Colors.White).Bold();
                    c.Item().Text($"報表日期：{_data.ReportDate:yyyy 年 MM 月 dd 日}")
                        .FontSize(11).FontColor("#BBDEFB");
                });
                row.ConstantItem(200).AlignRight().AlignMiddle().Text($"製表人：{_data.PreparedBy}")
                    .FontColor(Colors.White).FontSize(10);
            });

            // KPI 摘要列
            col.Item().Background(HeaderBg).Padding(10).Row(row =>
            {
                var completedOrders = _data.WorkOrders.Count(w => w.Status == "Completed");
                var totalOrders     = _data.WorkOrders.Count;
                var lowStock        = _data.Products.Count(p => p.StockStatus != "正常");
                var totalValue      = _data.Products.Sum(p => p.TotalValue);

                KpiCard(row, "工單完工率", $"{(totalOrders > 0 ? (double)completedOrders / totalOrders * 100 : 0):F1}%");
                KpiCard(row, "完工工單",   $"{completedOrders} / {totalOrders}");
                KpiCard(row, "庫存預警",   $"{lowStock} 項");
                KpiCard(row, "庫存總值",   $"NT${totalValue:#,##0}");
            });
        });
    }

    private static void KpiCard(RowDescriptor row, string label, string value)
    {
        row.RelativeItem().Border(1).BorderColor("#90CAF9").Padding(8).Column(c =>
        {
            c.Item().Text(label).FontSize(9).FontColor("#555");
            c.Item().Text(value).FontSize(16).Bold().FontColor("#1565C0");
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(16);

            // ── 工單進度表 ─────────────────────────────
            col.Item().Element(ComposeWorkOrderSection);

            // ── 庫存狀態表 ─────────────────────────────
            col.Item().Element(ComposeInventorySection);
        });
    }

    private void ComposeWorkOrderSection(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Text("📋 工單進度").FontSize(14).Bold().FontColor(PrimaryColor);
            col.Item().Height(1).Background(PrimaryColor);
            col.Item().Height(4);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(110); // 工單編號
                    c.RelativeColumn();    // 產品名稱
                    c.ConstantColumn(55);  // 計劃
                    c.ConstantColumn(55);  // 完成
                    c.ConstantColumn(80);  // 完工率
                    c.ConstantColumn(80);  // 狀態
                    c.ConstantColumn(80);  // 機台
                });

                // 表頭
                table.Header(h =>
                {
                    h.Cell().Background(PrimaryColor).Padding(6).Text("工單編號").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).Text("產品名稱").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).AlignCenter().Text("計劃").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).AlignCenter().Text("完成").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).AlignCenter().Text("完工率").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).AlignCenter().Text("狀態").FontColor(Colors.White).Bold();
                    h.Cell().Background(PrimaryColor).Padding(6).AlignCenter().Text("機台").FontColor(Colors.White).Bold();
                });

                // 資料列
                bool alt = false;
                foreach (var wo in _data.WorkOrders)
                {
                    string bg      = alt ? AlternateBg : Colors.White;
                    string statusColor = wo.Status == "Completed" ? GreenText :
                                        wo.Status == "InProgress" ? "#1565C0" : "#555";
                    alt = !alt;

                    table.Cell().Background(bg).Padding(5).Text(wo.OrderNumber);
                    table.Cell().Background(bg).Padding(5).Text(wo.ProductName);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(wo.PlannedQty.ToString());
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(wo.CompletedQty.ToString());
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                         .Text($"{wo.CompletionRate:F1}%").FontColor(wo.CompletionRate >= 100 ? GreenText : "#333");
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                         .Text(wo.Status).FontColor(statusColor);
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(wo.AssignedMachine);
                }
            });
        });
    }

    private void ComposeInventorySection(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Text("📦 庫存狀態").FontSize(14).Bold().FontColor(PrimaryColor);
            col.Item().Height(1).Background(PrimaryColor);
            col.Item().Height(4);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(3);   // 產品名稱
                    c.RelativeColumn(1.5f);// 類別
                    c.ConstantColumn(90);  // 單價
                    c.ConstantColumn(65);  // 庫存量
                    c.ConstantColumn(100); // 庫存值
                    c.ConstantColumn(70);  // 狀態
                });

                table.Header(h =>
                {
                    h.Cell().Background("#37474F").Padding(6).Text("產品名稱").FontColor(Colors.White).Bold();
                    h.Cell().Background("#37474F").Padding(6).Text("類別").FontColor(Colors.White).Bold();
                    h.Cell().Background("#37474F").Padding(6).AlignRight().Text("單價").FontColor(Colors.White).Bold();
                    h.Cell().Background("#37474F").Padding(6).AlignCenter().Text("庫存量").FontColor(Colors.White).Bold();
                    h.Cell().Background("#37474F").Padding(6).AlignRight().Text("庫存值").FontColor(Colors.White).Bold();
                    h.Cell().Background("#37474F").Padding(6).AlignCenter().Text("狀態").FontColor(Colors.White).Bold();
                });

                bool alt = false;
                foreach (var p in _data.Products)
                {
                    string bg = alt ? AlternateBg : Colors.White;
                    string statusColor = p.StockStatus == "正常" ? GreenText :
                                        p.StockStatus == "不足" ? OrangeText : RedText;
                    alt = !alt;

                    table.Cell().Background(bg).Padding(5).Text(p.Name);
                    table.Cell().Background(bg).Padding(5).Text(p.Category);
                    table.Cell().Background(bg).Padding(5).AlignRight().Text($"NT${p.UnitPrice:#,##0}");
                    table.Cell().Background(bg).Padding(5).AlignCenter().Text(p.StockQuantity.ToString());
                    table.Cell().Background(bg).Padding(5).AlignRight().Text($"NT${p.TotalValue:#,##0}");
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                         .Text(p.StockStatus).FontColor(statusColor).Bold();
                }
            });
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.BorderTop(1).BorderColor("#CCC").PaddingTop(6).Row(row =>
        {
            row.RelativeItem().Text($"MES 系統生成  |  {DateTime.Now:yyyy/MM/dd HH:mm}").FontSize(9).FontColor("#888");
            row.ConstantItem(80).AlignRight().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(9).FontColor("#888"));
                t.CurrentPageNumber();
                t.Span(" / ");
                t.TotalPages();
            });
        });
    }
}
