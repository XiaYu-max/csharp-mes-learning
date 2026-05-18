# Project 11 — 完整 MES 系統

## 🎯 學習目標

這是最終專案，整合前 10 個專案的所有技能：

| 技術          | 來源      | 用途               |
|---------------|-----------|--------------------|
| C# / .NET 8   | P01–P03   | 程式語言基礎       |
| WPF + MVVM    | P04–P05   | 桌面 UI            |
| EF Core       | P06       | 資料庫存取         |
| Web API       | P07       | 後端服務           |
| ABP 架構概念  | P08       | 專案分層           |
| HttpClient    | P09       | 前後端連接         |
| QuestPDF      | P10       | 報表輸出           |

---

## 🏗 系統架構

```
Project11_CompleteMES/
├── Server/                    ← ASP.NET Core Web API 後端
│   ├── Server.csproj
│   ├── Program.cs
│   ├── Data/MesDbContext.cs
│   ├── Models/                ← 實體（EF Core）
│   ├── DTOs/                  ← 資料傳輸物件
│   ├── Services/              ← 業務邏輯
│   ├── Controllers/           ← API 端點
│   └── appsettings.json
│
└── Client/                    ← WPF 桌面客戶端
    ├── Client.csproj
    ├── App.xaml / App.xaml.cs
    ├── MainWindow.xaml / .cs
    ├── Models/Dtos.cs
    ├── Services/              ← API 呼叫服務
    ├── ViewModels/            ← MVVM ViewModels
    │   ├── Base.cs
    │   ├── MainViewModel.cs
    │   ├── ProductViewModel.cs
    │   ├── WorkOrderViewModel.cs
    │   └── ReportViewModel.cs
    └── Views/                 ← 各功能頁面 (UserControl)
        ├── ProductView.xaml
        ├── WorkOrderView.xaml
        └── ReportView.xaml
```

---

## 🚀 快速啟動

### 1. 啟動後端 API

```bash
cd Learning/Project11_CompleteMES/Server
dotnet run
# API 啟動於 http://localhost:5001
```

### 2. 啟動前端客戶端

```bash
# 開新終端機
cd Learning/Project11_CompleteMES/Client
dotnet run
```

---

## 📊 功能模組

### Dashboard（儀表板）
- KPI 卡片（今日產量、完工率、庫存預警數）
- 近期工單進度條
- 庫存不足警示列表

### 產品管理
- 新增 / 編輯 / 刪除產品
- 分類篩選 + 關鍵字搜尋
- 即時庫存狀態（正常 / 不足 / 危急）
- 庫存異動記錄

### 工單管理
- 建立工單（選擇產品、設定數量、指派機台）
- 工單狀態流程：Pending → InProgress → Completed
- 進度更新（完成數量）
- 工單歷史記錄

### 報表系統（QuestPDF）
- 生產日報表（今日工單統計）
- 庫存狀態報表
- 自動開啟 PDF

---

## 🔧 技術規格

```
後端：
  框架：ASP.NET Core 8 Web API
  ORM：Entity Framework Core 8
  DB：SQLite（可切換 SQL Server）
  文件：Swagger / OpenAPI

前端：
  框架：WPF .NET 8
  UI：MaterialDesignThemes 5.1.0
  模式：MVVM（INotifyPropertyChanged + RelayCommand）
  HTTP：HttpClient + System.Net.Http.Json
  報表：QuestPDF 2024
```

---

## 📚 Python / Odoo 對照（完整版）

| 概念           | Odoo Python                                | C# .NET                                      |
|----------------|--------------------------------------------|----------------------------------------------|
| 模型定義       | `class Product(models.Model)`              | `class Product { ... }`（EF Core）           |
| 欄位           | `name = fields.Char(required=True)`        | `public string Name { get; set; } = "";`     |
| 資料庫遷移     | `odoo -u module_name`                      | `dotnet ef migrations add; dotnet ef database update` |
| ORM 查詢       | `env['product.product'].search([...])`     | `dbContext.Products.Where(...).ToList()`     |
| 控制器         | `@http.route('/api/...')`                  | `[ApiController] [Route("api/...")]`         |
| DI 容器        | Odoo registry / Environment               | `services.AddScoped<IService, Service>()`    |
| 前端框架       | Odoo Web (JavaScript/OWL)                  | WPF (XAML + C#)                              |
| 資料繫結       | `t-field="record.name"`                    | `Text="{Binding Name}"`                      |
| 非同步         | `async def` + `await`                      | `async Task` + `await`                       |
| 報表           | QWeb XML 模板                              | QuestPDF Fluent API                          |
