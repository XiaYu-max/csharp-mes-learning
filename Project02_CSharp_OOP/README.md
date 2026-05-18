# Project 02：C# OOP 物件導向

> 🎯 **目標**：理解物件導向的核心概念，用 Class 建立 MES 系統的資料模型  
> 📁 **類型**：Console App  
> 🔨 **建立方式**：手動建立（延續 Project01 的技巧）

---

## 🐍 Python / Odoo 開發者快速對比

| Python / Odoo | C# | 說明 |
|--------------|----|---------|
| `class Product:` | `public class Product { }` | |
| `def __init__(self, name):` | `public Product(string name) { }` | 建構子，無 `self` |
| `self.name = name` | `Name = name;`（在建構子內） | 直接屬性名 |
| `@property def total(self):` | `public decimal Total => Price * Qty;` | Computed property |
| Odoo `fields.Char` | `public string Name { get; set; }` | 強型別，確保型別安全 |
| Odoo `fields.Integer` | `public int Quantity { get; set; }` | |
| Odoo `fields.Float` | `public decimal Price { get; set; }` | |
| Odoo `fields.Selection` | `public enum Status { ... }` | Enum 更安全 |
| Python Protocol / ABC | `interface` | C# 接口定義「能力合約」 |
| Python 繼承 `class B(A):` | `class B : A { }` | |
| `@abstractmethod` | `abstract` 關鍵字 | |

> **Odoo 開發者小提醒**：ABP Entity 跟 Odoo `models.Model` 概念完全相同，都是定義資料結構 + 行為。

---

## 建立專案

```bash
cd c:\Users\user\Desktop\git_project\repo\Learning

dotnet new console -n App --output Project02_CSharp_OOP\App

cd Project02_CSharp_OOP\App
dotnet run
```

---

## 為什麼要學 OOP？

當程式越來越複雜，把所有程式碼都塞在 `Program.cs` 會讓人抓狂。

**物件導向（OOP, Object-Oriented Programming）** 讓我們把相關的「資料」和「行為」打包成一個「類別（Class）」，就像把工廠的每種東西都製作一份完整的說明書：

| MES 情境 | Class 對應 |
|---------|-----------|
| 一個產品 | `Product` |
| 一張工單 | `WorkOrder` |
| 一台設備 | `Machine` |
| 一筆 QC 記錄 | `QualityRecord` |

---

## 學習主題

### 主題 1：Class 與 Object（類別與物件）

> **類別（Class）** = 藍圖  
> **物件（Object）** = 依照藍圖製造出來的東西

在 `App/` 資料夾中新建一個檔案 `Product.cs`：

```csharp
// Product.cs
public class Product
{
    // 欄位（Field）：直接存放資料
    public int Id;
    public string Name = string.Empty;
    public int StockQuantity;
}
```

然後在 `Program.cs` 使用它：

```csharp
// 建立物件（new = 依照藍圖造一個實體）
var product1 = new Product();
product1.Id = 1;
product1.Name = "PCB 主板 A型";
product1.StockQuantity = 150;

var product2 = new Product();
product2.Id = 2;
product2.Name = "散熱風扇 60mm";
product2.StockQuantity = 25;

Console.WriteLine($"[{product1.Id}] {product1.Name}  庫存：{product1.StockQuantity}");
Console.WriteLine($"[{product2.Id}] {product2.Name}  庫存：{product2.StockQuantity}");
```

---

### 主題 2：Property 屬性（業界標準寫法）

欄位（Field）暴露太多細節，業界通常用**屬性（Property）**，可以加入驗證：

修改 `Product.cs`：

```csharp
public class Product
{
    // 自動屬性（最簡單的寫法）
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    // 帶驗證的屬性
    private int _stockQuantity;
    public int StockQuantity
    {
        get => _stockQuantity;
        set
        {
            if (value < 0)
                throw new ArgumentException("庫存數量不能為負數");
            _stockQuantity = value;
        }
    }

    // 唯讀計算屬性（不需要 set，自動計算）
    public bool IsLowStock => StockQuantity < 50;
    public decimal TotalValue => UnitPrice * StockQuantity;
}
```

---

### 主題 3：Constructor 建構子

建構子讓你在建立物件時就設定好初始值，避免忘記設定：

新建 `WorkOrder.cs`：

```csharp
public class WorkOrder
{
    public string OrderNumber { get; set; }
    public string ProductName { get; set; }
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public DateTime CreatedAt { get; set; }

    // 建構子：建立 WorkOrder 時必須提供這幾個值
    public WorkOrder(string orderNumber, string productName, int plannedQuantity)
    {
        OrderNumber = orderNumber;
        ProductName = productName;
        PlannedQuantity = plannedQuantity;
        CompletedQuantity = 0;
        CreatedAt = DateTime.Now;
    }

    // 方法：報工
    public void Report(int qty)
    {
        CompletedQuantity += qty;
        if (CompletedQuantity > PlannedQuantity)
            CompletedQuantity = PlannedQuantity;  // 不能超過計畫量
    }

    // 方法：計算完工率
    public double GetCompletionRate()
    {
        return PlannedQuantity > 0
            ? (double)CompletedQuantity / PlannedQuantity * 100
            : 0;
    }
}
```

在 `Program.cs` 使用：

```csharp
var order = new WorkOrder("WO-2024-001", "PCB 主板 A型", 100);
order.Report(60);
order.Report(40);
Console.WriteLine($"{order.OrderNumber}  完工率：{order.GetCompletionRate():F1}%");
```

---

### 主題 4：Enum 列舉（不要用魔法數字！）

新建 `Enums.cs`：

```csharp
// 工單狀態
public enum WorkOrderStatus
{
    Pending,      // 待執行
    InProgress,   // 進行中
    Completed,    // 已完工
    Cancelled     // 已取消
}

// 設備狀態
public enum MachineStatus
{
    Idle,         // 閒置
    Running,      // 運行中
    Maintenance,  // 維修中
    Error         // 故障
}
```

把狀態加入 `WorkOrder`：

```csharp
// 在 WorkOrder 類別中加入
public WorkOrderStatus Status { get; private set; } = WorkOrderStatus.Pending;

public void Start() => Status = WorkOrderStatus.InProgress;
public void Complete() => Status = WorkOrderStatus.Completed;
public void Cancel() => Status = WorkOrderStatus.Cancelled;
```

在 `Program.cs` 使用：

```csharp
var order = new WorkOrder("WO-2024-002", "散熱風扇", 200);
order.Start();
Console.WriteLine($"狀態：{order.Status}");   // 輸出：狀態：InProgress
```

---

### 主題 5：Interface 介面（定義「能力合約」）

Interface 定義「應該有哪些能力」，讓不同的 Class 都能統一使用：

新建 `IMonitorable.cs`：

```csharp
// 介面：可被監控的設備
public interface IMonitorable
{
    string DeviceName { get; }
    string GetStatusText();
    void Reset();
}
```

新建 `Machine.cs`，**實作**這個介面：

```csharp
public class Machine : IMonitorable
{
    public int Id { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public MachineStatus Status { get; set; } = MachineStatus.Idle;

    // 實作介面要求的方法
    public string GetStatusText()
    {
        return $"{DeviceName}（{Location}）：{Status}";
    }

    public void Reset()
    {
        Status = MachineStatus.Idle;
        Console.WriteLine($"{DeviceName} 已重置為閒置狀態");
    }
}
```

在 `Program.cs` 示範多型：

```csharp
// 用介面型別存放，讓程式碼更彈性
var devices = new List<IMonitorable>
{
    new Machine { Id = 1, DeviceName = "CNC-01", Location = "一廠A區", Status = MachineStatus.Running },
    new Machine { Id = 2, DeviceName = "SMT-01", Location = "一廠B區", Status = MachineStatus.Idle },
    new Machine { Id = 3, DeviceName = "AOI-01", Location = "二廠C區", Status = MachineStatus.Maintenance },
};

Console.WriteLine("=== 設備狀態監控 ===");
foreach (var device in devices)
{
    Console.WriteLine($"  {device.GetStatusText()}");
}
```

---

### 主題 6：繼承（Inheritance）

讓多個 Class 共用相同的基礎欄位：

新建 `BaseEntity.cs`：

```csharp
// 所有資料模型的共同基礎
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;

    // abstract：子類別必須自己實作這個方法
    public abstract string GetDisplayName();
}
```

讓 `Product` 繼承 `BaseEntity`（修改 `Product.cs`）：

```csharp
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }

    // 實作抽象方法（override = 覆寫父類的方法）
    public override string GetDisplayName()
        => $"[產品] {Name}（{Category}）";
}
```

---

## 練習題

> 建議在 `App/` 資料夾下，每個 Class 一個 `.cs` 檔案，保持整潔。

---

### 練習 1：完整的 Product 類別

重新設計 `Product.cs`，要求：

- **屬性**：`Id`、`Name`、`Category`、`UnitPrice`（decimal）、`StockQuantity`
- **建構子**：傳入 `name` 和 `category`，`CreatedAt` 自動設為現在
- **方法**：
  - `AddStock(int qty)`：增加庫存，qty 必須大於 0
  - `ConsumeStock(int qty)`：消耗庫存，不能讓庫存低於 0（不夠時拋出 exception）
- **唯讀屬性**：`IsLowStock`（庫存 < 50 時回傳 `true`）

---

### 練習 2：WorkOrder 類別（含狀態機）

設計 `WorkOrder.cs`，要求：

- **屬性**：`OrderNumber`、`ProductName`、`PlannedQty`、`CompletedQty`、`Status`（用 `WorkOrderStatus` enum）
- **方法**：
  - `Start()`：狀態從 `Pending` 改為 `InProgress`，若狀態不是 `Pending` 要顯示錯誤
  - `Report(int qty)`：增加 `CompletedQty`，若超過 `PlannedQty` 自動設為完工
  - `Cancel(string reason)`：取消工單，印出取消原因

---

### 練習 3：IReportable 介面

定義 `IReportable` 介面，要求一個方法：`string GenerateReport()`  
讓 `Product` 和 `WorkOrder` 都實作這個介面，各自回傳適合的報告字串。

範例輸出：

```
[產品報告] PCB 主板 A型 | 類別：電路板 | 庫存：150 | 狀態：正常
[工單報告] WO-001 | 產品：PCB 主板 | 進度：75/100（75.0%） | 狀態：InProgress
```

---

### 練習 4：整合題 — 簡易 MES 控制台

在 `Program.cs` 中：

1. 建立至少 3 個 `Product` 物件，放入 `List<Product>`
2. 建立至少 3 個 `WorkOrder` 物件，放入 `List<WorkOrder>`
3. 對每個工單呼叫 `Start()`，然後 `Report()` 一些數量
4. 逐一呼叫 `GenerateReport()` 印出所有產品和工單的報告
5. 找出庫存不足的產品，印出警告

---

## 完成後的下一步

1. 更新 `Learning/CONTINUE_PROMPT.md` 的「目前進度」：
   ```
   目前在做：Project03 - LINQ + 集合操作
   上次完成：Project02 - 全部 4 個練習完成
   ```

2. Project03 已自動生成！直接執行：
   ```bash
   cd c:\Users\user\Desktop\git_project\repo\Learning\Project03_LINQ_Collections\App
   dotnet run
   ```

3. 讀懂程式碼後完成練習題，然後告訴 AI 進入 Project04（WPF）
