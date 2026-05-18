# 🏭 MES 系統 C# 學習計畫

> **起點**：C# 零基礎　→　**終點**：WPF + ABP + SQL Server + 報表 完整 MES 系統  
> 共 **11 個專案**，循序漸進，每個專案都是下一個的基礎

---

## 給 Python / Odoo 開發者的說明

你已有 Python 與 Odoo 開發經驗，C# 的學習曲線遠比從零開始低！以下是快速對應表：

| Python / Odoo | C# / ABP | 備註 |
|---------------|----------|------|
| `dict` | `Dictionary<K,V>` | 一樣的概念 |
| `list` | `List<T>` | `<T>` 是泛型，等於 Python 的型別提示 |
| `def func(x: int) -> str` | `public string Func(int x)` | 型別強制宣告 |
| `self` | 不需要（隱含） | C# 方法裡直接用屬性名 |
| `__init__` | Constructor（建構子） | `public Product(string name) { ... }` |
| `@property` | `{ get; set; }` | C# 屬性語法 |
| `@abstractmethod` | `abstract` 關鍵字 | |
| `class Protocol` | `interface` | 定義「合約」 |
| `f"Hello {name}"` | `$"Hello {name}"` | 幾乎一模一樣！ |
| `async def / await` | `async Task<> / await` | 語法幾乎相同 |
| `try / except` | `try / catch` | |
| `None` | `null` | |
| Odoo `fields.Char` | `string Name { get; set; }` | |
| Odoo `fields.Integer` | `int Quantity { get; set; }` | |
| Odoo `fields.Float` | `decimal Price { get; set; }` | ⚠ 金額用 `decimal`！ |
| Odoo `@api.depends` | `get => 計算表達式` | Computed property |
| Odoo `Product.objects.filter()` | `_db.Products.Where(p => ...)` | LINQ = ORM |
| Odoo `self.env['model'].search()` | `_repository.GetList(filter)` | |
| Odoo `record.write({...})` | `entity.Field = value; _db.SaveChanges()` | |
| Django `urls.py + views.py` | ASP.NET Core `Controller + Route` | |
| Odoo `ir.rule` (存取規則) | ABP Permission + Policy | |
| Odoo `res.users` | ABP Identity `AppUser` | |
| Odoo Module (`__manifest__`) | ABP Module (`AbpModule`) | 概念完全對應！ |

> **最大差異**：C# 是**強型別靜態語言**，一切都要宣告型別。但 VS Code 的 IntelliSense 會自動補全，你很快就會適應的。

---

## 技術棧總覽

| 層次 | 技術 | 用途 |
|------|------|------|
| 桌面前端 | WPF (.NET 8) + XAML | MES 操作介面 |
| UI 美化 | MaterialDesignInXaml | 現代化介面風格 |
| 架構模式 | MVVM | 前端邏輯分離 |
| 後端 API | ASP.NET Core + ABP Framework | 業務邏輯與 REST API |
| 資料庫 | SQL Server + Entity Framework Core | 資料持久化 |
| 認證授權 | ABP Identity + OpenIddict (OAuth2) | 登入與權限管理 |
| 報表 | FastReport.Net | 生產報表列印 |
| IoC / DI | Autofac | 依賴注入容器 |
| 日誌 | Serilog | 系統錯誤記錄 |
| API 文件 | Swagger / OpenAPI | 後端 API 測試介面 |

---

## 學習路徑圖

```
Phase 1：C# 基礎          Phase 2：WPF          Phase 3：資料庫      Phase 4：後端           Phase 5：整合+報表      Phase 6：完整MES
──────────────────        ──────────────        ────────────────     ─────────────────       ─────────────────────   ─────────────
P01 語言基礎
   ↓
P02 OOP 物件導向
   ↓
P03 LINQ + 集合  →→→  P04 WPF 基礎  →→→  P05 MVVM  →→→  P06 EF Core  →→→  P07 Web API  →→→  P08 ABP  →→→  P09 整合  →→→  P10 報表  →→→  P11 MES
```

---

## 各專案說明

### ⚡ Project 01 — C# 語言基礎 `[手動建立]`
| | |
|---|---|
| **類型** | Console App |
| **難度** | ⭐ |
| **學習重點** | 變數、型別、條件判斷、迴圈、方法、List |
| **練習情境** | 庫存計算、工單編號產生、生產進度顯示 |

---

### ⚡ Project 02 — C# OOP 物件導向 `[手動建立]`
| | |
|---|---|
| **類型** | Console App |
| **難度** | ⭐⭐ |
| **學習重點** | Class、Property、Constructor、Interface、繼承、多型、Enum |
| **練習情境** | 設計 Product / WorkOrder / Machine 資料模型 |

---

### 🤖 Project 03 — LINQ + 集合操作 `[已自動生成]`
| | |
|---|---|
| **類型** | Console App |
| **難度** | ⭐⭐ |
| **學習重點** | List、Dictionary、LINQ (Where / Select / GroupBy / OrderBy / Sum) |
| **練習情境** | 查詢工單狀態、庫存報表、產品分類統計 |

---

### 🤖 Project 04 — WPF 基礎介面 `[待生成]`
| | |
|---|---|
| **類型** | WPF App |
| **難度** | ⭐⭐ |
| **學習重點** | Window、Grid、StackPanel、TextBox、Button、DataGrid、Data Binding |
| **練習情境** | 靜態產品清單介面（無後端，資料寫死） |

---

### 🤖 Project 05 — WPF MVVM 模式 `[待生成]`
| | |
|---|---|
| **類型** | WPF App |
| **難度** | ⭐⭐⭐ |
| **學習重點** | MVVM 架構、INotifyPropertyChanged、RelayCommand、ObservableCollection |
| **練習情境** | 工單管理介面（帶 ViewModel，有新增、刪除功能） |

---

### 🤖 Project 06 — SQL + EF Core `[待生成]`
| | |
|---|---|
| **類型** | Console + EF Core |
| **難度** | ⭐⭐⭐ |
| **學習重點** | DbContext、Entity、Migration (Code First)、Repository Pattern、CRUD |
| **練習情境** | 建立 MES 資料庫、產品與工單的 CRUD 操作 |
| **前置** | 安裝 SQL Server Express（免費版） |

---

### 🤖 Project 07 — ASP.NET Core Web API `[待生成]`
| | |
|---|---|
| **類型** | Web API |
| **難度** | ⭐⭐⭐ |
| **學習重點** | Controller、Route、DTO、Swagger、Dependency Injection |
| **練習情境** | 工單 REST API（GET / POST / PUT / DELETE） |

---

### 🤖 Project 08 — ABP Framework 入門 `[待生成]`
| | |
|---|---|
| **類型** | ABP API |
| **難度** | ⭐⭐⭐⭐ |
| **學習重點** | Module 系統、AppService、Repository、DDD 基礎、ABP 慣例 |
| **練習情境** | ABP 架構下的產品管理模組 |

---

### 🤖 Project 09 — WPF + API 整合 `[待生成]`
| | |
|---|---|
| **類型** | Full-stack（WPF + API） |
| **難度** | ⭐⭐⭐⭐ |
| **學習重點** | HttpClient、async/await、Token 認證、Service Layer |
| **練習情境** | WPF 客戶端呼叫後端 API 完成工單管理 CRUD |

---

### 🤖 Project 10 — 報表功能 `[待生成]`
| | |
|---|---|
| **類型** | WPF + FastReport |
| **難度** | ⭐⭐⭐⭐ |
| **學習重點** | FastReport.Net 整合、報表設計器、資料繫結、匯出 PDF |
| **練習情境** | 生產日報表、工單完工統計報表 |

---

### 🤖 Project 11 — 完整 MES 系統 `[待生成]`
| | |
|---|---|
| **類型** | Full MES（WPF + ABP + SQL + 報表） |
| **難度** | ⭐⭐⭐⭐⭐ |
| **功能模組** | 登入權限、工單管理、BOM 物料、設備管理、QC 品質、生產報表、監控 Dashboard |

---

## 最終 MES 系統架構圖

```
┌──────────────────────────────────────────────────────────┐
│                  WPF 桌面客戶端                           │
│                                                           │
│   Views (XAML)  ←→  ViewModels (MVVM)                    │
│         ↕                                                 │
│   Services Layer (HttpClient + Token)                     │
│         ↕                                                 │
│   DTO Models (共用)                                       │
└──────────────────────────┬───────────────────────────────┘
                           │  HTTP REST API
┌──────────────────────────▼───────────────────────────────┐
│                ABP Framework 後端                         │
│                                                           │
│   HttpApi Layer   (Controller / Route)                    │
│   Application     (AppService / DTO)                      │
│   Domain          (Entity / Repository Interface)         │
│   Infrastructure  (EF Core / SQL / Repository Impl)       │
│   AuthServer      (OpenIddict / JWT Token)                │
└──────────────────────────┬───────────────────────────────┘
                           │
┌──────────────────────────▼───────────────────────────────┐
│               SQL Server 資料庫                           │
│   Tables: Products / WorkOrders / BOM / Machines / QC    │
└──────────────────────────────────────────────────────────┘
```

---

## MES 最終系統功能模組

| 模組 | 功能 |
|------|------|
| 🔐 登入 / 權限 | 多角色（管理員、操作員、品管員），JWT 認證 |
| 📋 工單管理 | 開單、發料、報工、完工、作廢 |
| 🧩 BOM 物料清單 | 產品結構維護、物料需求計算 |
| 🔧 設備管理 | 設備資訊、保養記錄、稼動率統計 |
| ✅ 品質管理 | QC 檢驗記錄、不良品追蹤、CPK 計算 |
| 📊 生產報表 | 日報、月報、工單完工報表（PDF 匯出） |
| 🖥 監控 Dashboard | 即時生產進度、設備狀態、良率趨勢 |

---

## 開發環境設定

### 必要安裝

```bash
# 1. 確認 .NET 8 SDK
dotnet --version   # 應顯示 8.x.xxx 以上

# 2. VS Code 擴充套件（必裝）
#    - C# DevKit（Microsoft）
#    - C# (OmniSharp) —— C# DevKit 會自動安裝
#    - SQLTools（資料庫檢視，可選）
```

### 後期需要（Project 06 起）
- **SQL Server Express**（免費）：https://www.microsoft.com/sql-server/sql-server-downloads
- **SQL Server Management Studio (SSMS)**（免費，圖形管理工具）

---

## 使用說明

1. 從 `Project01_CSharp_Basics/README.md` 開始，按照指示手動建立
2. 完成每個專案的**所有練習題**才進入下一個
3. 開新 AI 對話時，複製 `CONTINUE_PROMPT.md` 全部內容貼到對話框
4. 每次完成一個專案，更新 `CONTINUE_PROMPT.md` 的「目前進度」區塊
