# Project 03：LINQ + 集合操作（已自動生成）

> 🎯 **目標**：掌握 C# 集合型別與 LINQ 查詢，這是後端開發的日常工具  
> 📁 **類型**：Console App  
> 🤖 **建立方式**：已自動生成，直接執行即可

---

## 如何執行

```bash
cd c:\Users\user\Desktop\git_project\repo\Learning\Project03_LINQ_Collections\App
dotnet run
```

---

## 為什麼要學 LINQ？

在 MES 系統中，你幾乎每天都在做這些事：

- 「撈出所有進行中的工單」
- 「依類別統計庫存數量」  
- 「找出完工率最低的前三張工單」

這些都是資料查詢，LINQ 讓你在 C# 裡寫出接近自然語言的查詢，完全不需要 SQL：

```csharp
// 沒有 LINQ（命令式，又長又醜）
var result = new List<WorkOrder>();
foreach (var wo in workOrders)
    if (wo.Status == WorkOrderStatus.InProgress)
        result.Add(wo);

// 有 LINQ（宣告式，清楚易讀）
var result = workOrders.Where(wo => wo.Status == WorkOrderStatus.InProgress).ToList();
```

---

## 程式碼結構

```
App/
├── App.csproj
├── Program.cs                  ← 主程式（7 個 LINQ 示範）
├── Models/
│   ├── Product.cs              ← 產品資料模型
│   └── WorkOrder.cs            ← 工單資料模型（含 Enum）
└── Services/
    └── DataService.cs          ← 靜態測試資料來源
```

---

## LINQ 常用方法速查表

| 方法 | 說明 | 範例 |
|------|------|------|
| `Where` | 過濾 | `products.Where(p => p.IsActive)` |
| `Select` | 投影 / 轉換 | `products.Select(p => p.Name)` |
| `OrderBy` | 升冪排序 | `products.OrderBy(p => p.UnitPrice)` |
| `OrderByDescending` | 降冪排序 | `products.OrderByDescending(p => p.StockQuantity)` |
| `GroupBy` | 分組 | `products.GroupBy(p => p.Category)` |
| `First` / `FirstOrDefault` | 取第一筆 | `products.FirstOrDefault(p => p.Id == 3)` |
| `Count` | 計算筆數 | `products.Count(p => p.IsActive)` |
| `Sum` | 加總 | `products.Sum(p => p.StockQuantity)` |
| `Average` | 平均 | `products.Average(p => (double)p.UnitPrice)` |
| `Any` | 是否存在 | `products.Any(p => p.StockQuantity == 0)` |
| `All` | 全部符合？ | `products.All(p => p.IsActive)` |
| `Take` | 取前 N 筆 | `products.Take(3)` |
| `ToDictionary` | 轉成字典 | `products.ToDictionary(p => p.Id)` |

---

## Lambda 表達式說明

LINQ 大量使用 **Lambda**（`=>` 符號）：

```csharp
// 完整寫法
products.Where((Product p) => { return p.StockQuantity < 50; });

// 簡化寫法（省略型別和大括號）
products.Where(p => p.StockQuantity < 50);

// p 是「每一筆資料」的代號，你可以取任何名字
products.Where(product => product.StockQuantity < 50);  // 一樣
```

---

## 練習題

執行程式、看懂 7 個示範後，在 `Program.cs` 底部加入以下練習：

### 練習 1
找出所有狀態為 `Completed`（已完工）的工單，印出工單編號和完成數量。

### 練習 2
計算每個產品類別的**平均單價**，印出：`[類別名] 平均單價：$XXX`

### 練習 3
找出庫存量**最多的前 3 名**產品。  
提示：`OrderByDescending(...).Take(3)`

### 練習 4
用 LINQ 計算所有「進行中（InProgress）」工單的**平均完工率**。

### 練習 5（挑戰題）
建立一個 `Dictionary<string, int>`：
- Key = 產品類別名稱  
- Value = 該類別所有產品的總庫存量  

不可用 `foreach`，全程用 LINQ 和 `ToDictionary`。

---

## 完成後的下一步

更新 `CONTINUE_PROMPT.md`，告訴 AI 進入 **Project04（WPF 基礎介面）**。  
Project04 將自動生成，首次接觸真正的圖形介面！
