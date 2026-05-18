# Project 10 — QuestPDF 報表系統

## 學習目標
- 使用 QuestPDF 生成專業 PDF 報表
- 了解 Fluent API（方法鏈結）設計模式
- 學習 C# `record` 型別作為資料傳輸物件

---

## Python / Odoo 對比

| 功能           | Python (reportlab / weasyprint)             | C# QuestPDF                                  |
|----------------|---------------------------------------------|----------------------------------------------|
| 安裝套件       | `pip install reportlab`                     | NuGet `QuestPDF`                             |
| 建立文件       | `SimpleDocTemplate("file.pdf")`             | `document.GeneratePdf("file.pdf")`           |
| 設計頁面       | 手動計算 x/y 座標                            | 聲明式 Fluent API（Container/Row/Column）     |
| 表格           | `Table(data, colWidths=[...])`              | `table.ColumnsDefinition` + `table.Header`   |
| Odoo 報表      | QWeb XML 模板                               | QuestPDF IDocument 類別                      |

---

## 快速開始

```bash
cd Learning/Project10_Reports/App
dotnet run
```

執行後會自動在 `bin/Debug/net8.0/` 生成 `production_report.pdf` 並開啟。

---

## 核心概念：Fluent API

```csharp
// Python (reportlab) — 命令式（手動計算位置）
c = canvas.Canvas("file.pdf")
c.drawString(100, 750, "Hello World")
c.save()

// C# QuestPDF — 聲明式（Fluent）
Document.Create(container => {
    container.Page(page => {
        page.Content().Column(col => {
            col.Item().Text("Hello World");
        });
    });
}).GeneratePdf("file.pdf");
```

---

## 專案結構

```
App/
├── App.csproj
├── Program.cs              ← 建立測試資料 + 觸發 PDF 生成
├── Models/
│   └── ReportModels.cs     ← record 資料模型
└── Reports/
    └── ProductionDailyReport.cs  ← IDocument 實作（版面設計）
```

---

## QuestPDF 版面層次

```
Page                 → 頁面（大小、邊距）
  Header             → 頁首（每頁重複）
    ColorZone        → 彩色橫幅
    Row              → 水平排列
      RelativeItem   → 佔比空間
      ConstantItem   → 固定寬度
  Content            → 主內容
    Column           → 垂直堆疊
      Table          → 表格
  Footer             → 頁尾（頁碼）
```

---

## 下一步

完成後請繼續 **Project 11 — 完整 MES 系統**，將所有學到的知識整合在一起。
