# Project 08：ABP Framework 入門

> 🎯 **目標**：理解 ABP 模組系統與 DDD 架構，這是最終 MES 系統的後端架構  
> 📁 **類型**：ABP API（需要 ABP CLI）  
> 🤖 **建立方式**：半自動（需跑幾個 CLI 指令，模組程式碼已生成）

---

## 🐍 Odoo 開發者：你已經懂 80% 了！

| Odoo 概念 | ABP 對應 | 說明 |
|---------|---------|------|
| `__manifest__.py` | `AbpModule` 類別 | 宣告模組依賴關係 |
| `models.Model` | `Entity` + `IRepository<T>` | 資料實體與倉儲 |
| `@api.model def create()` | `AppService.CreateAsync()` | 業務邏輯層 |
| `fields.Char/Integer/Float` | C# 屬性（`string/int/decimal`）| |
| `@api.depends` | Computed property | |
| `ir.rule`（存取規則） | ABP Permission（權限） | |
| `res.users` | `AppUser`（繼承 ABP Identity）| |
| Odoo 分層（Model/View/Controller） | ABP 分層（Domain/Application/HttpApi）| |

---

## ABP 分層架構圖（對比 Odoo）

```
你的請求（HTTP）
       ↓
┌──────────────────────┐
│   HttpApi Layer      │  ← ASP.NET Core Controller（= Odoo routes）
│   ProductController  │
└──────────┬───────────┘
           ↓
┌──────────────────────┐
│  Application Layer   │  ← AppService（= Odoo @api.model 方法）
│  ProductAppService   │    負責業務邏輯、DTO 轉換
└──────────┬───────────┘
           ↓
┌──────────────────────┐
│   Domain Layer       │  ← Entity + Repository Interface（= Odoo models.Model）
│   Product Entity     │    只定義「是什麼」，不管「怎麼存」
│   IProductRepository │
└──────────┬───────────┘
           ↓
┌──────────────────────┐
│  Infrastructure      │  ← EF Core 實作（= Odoo PostgreSQL ORM 底層）
│  EfCoreProductRepo   │
└──────────────────────┘
```

---

## 步驟 1：安裝 ABP CLI

```bash
dotnet tool install -g Volo.Abp.Cli
```

驗證安裝：
```bash
abp --version
```

---

## 步驟 2：建立新的 ABP 專案

```bash
cd c:\Users\user\Desktop\git_project\repo\Learning

# 建立一個最精簡的 ABP API 專案（no UI，SQLite）
abp new Project08AbpDemo -t app-nolayers --ui none --dbms sqlite -o Project08_ABP\App
```

> **說明**：
> - `app-nolayers`：單層架構（適合學習，不需要分 5 個專案）
> - `--ui none`：只有 API，不含 MVC/Blazor
> - `--dbms sqlite`：使用 SQLite 資料庫

---

## 步驟 3：執行預設專案

```bash
cd Project08_ABP\App

# 更新資料庫
dotnet ef database update

# 啟動
dotnet run

# 打開 Swagger：http://localhost:5000/swagger
```

你應該看到 ABP 自動生成的 Identity、Permission 等 API。

---

## 步驟 4：加入自訂的 Products 模組

把下方資料夾 `Modules/` 的所有程式碼複製到你的 ABP 專案對應位置（詳見各檔案說明）。

執行 Migration：
```bash
dotnet ef migrations add AddProductsModule
dotnet ef database update
```

---

## 程式碼結構（已生成，複製到 ABP 專案後使用）

```
Modules/
├── Domain/
│   ├── Product.cs                    ← ABP Entity（繼承 AuditedAggregateRoot）
│   └── IProductRepository.cs        ← Repository 介面（ABP 規範）
├── Application/
│   ├── Products/
│   │   ├── ProductDto.cs             ← Response DTO
│   │   ├── CreateUpdateProductDto.cs ← Request DTO
│   │   ├── IProductAppService.cs     ← AppService 介面
│   │   └── ProductAppService.cs     ← AppService 實作
└── Infrastructure/
    └── EfCoreProductRepository.cs   ← EF Core 實作
```

---

## 練習題

### 練習 1：理解模組依賴
打開 ABP 生成的 `*Module.cs`，找到 `DependsOn` Attribute，列出所有依賴的模組。  
對比：Odoo `__manifest__.py` 的 `depends` 欄位。

### 練習 2：新增一個欄位
在 `Product` Entity 加入 `string Supplier { get; set; }` 欄位，  
然後更新 DTO 並建立新的 Migration。

### 練習 3：加入 Permission
在 `ProductAppService` 的 Delete 方法加入：
```csharp
await AuthorizationService.CheckAsync("Products.Delete");
```
了解 ABP Permission 系統如何運作。

---

## 完成後的下一步

告訴 AI：「Project08 完成，進入 Project09（WPF + API 整合）」
