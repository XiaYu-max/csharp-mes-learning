# Project 01：C# 語言基礎

> 🎯 **目標**：熟悉 C# 基本語法，能夠自行閱讀並撰寫簡單程式  
> 📁 **類型**：Console App（終端機應用程式）  
> 🔨 **建立方式**：手動建立（跟著以下步驟操作）

---

## 🐍 Python 開發者快速對比

| Python | C# | 說明 |
|--------|----|---------|
| `name = "ABC"` | `string name = "ABC";` | C# 要宣告型別，每行加 `;` |
| `qty = 100` | `int qty = 100;` | |
| `price = 99.9` | `decimal price = 99.9m;` | 金額必用 `decimal`！ˊ |
| `active = True` | `bool active = true;` | 小寫 `true`/`false` |
| `f"Hello {name}"` | `$"Hello {name}"` | 幾乎一樣！ |
| `if x > 0:` | `if (x > 0) { }` | 有括號和大括號 |
| `for i in range(5):` | `for (int i = 0; i < 5; i++) { }` | |
| `for item in list:` | `foreach (var item in list) { }` | `var` 自動推斷型別 |
| `def calculate(x):` | `static int Calculate(int x) { }` | 要宣告回傳型別 |
| `my_list = []` | `var list = new List<string>();` | |
| `my_list.append(x)` | `list.Add(x);` | |

> **記住**：C# 最大不同是「型別強制」，但 VS Code IntelliSense 會著你补全，很快就會習慣。

---

## 前置準備

### 步驟 1：確認 .NET SDK 已安裝

在 VS Code 的終端機（Terminal → New Terminal）輸入：

```bash
dotnet --version
```

看到 `8.x.xxx` 或以上版本即可。  
若未安裝，請下載：https://dotnet.microsoft.com/download

### 步驟 2：安裝 VS Code 擴充套件

在 VS Code 左側擴充套件（Extensions，`Ctrl+Shift+X`）搜尋並安裝：

- **C# DevKit**（Microsoft 官方）

---

## 建立專案

在 VS Code 終端機依序輸入：

```bash
# 切換到 Learning 資料夾
cd c:\Users\user\Desktop\git_project\repo\Learning

# 建立 Console 專案（在 Project01_CSharp_Basics\App 資料夾）
dotnet new console -n App --output Project01_CSharp_Basics\App

# 進入專案
cd Project01_CSharp_Basics\App

# 執行看看
dotnet run
```

應該會看到輸出：`Hello, World!`  
這樣代表環境正常！

---

## 認識專案結構

建立後你會看到以下檔案：

```
App/
├── App.csproj     ← 專案設定檔（暫時不用管）
├── obj/           ← 編譯暫存資料夾（不用理會）
└── Program.cs     ← 主程式（我們主要改這個）
```

用 VS Code 打開 `Program.cs`，你會看到：

```csharp
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
```

> **說明**：`Console.WriteLine()` 是「在畫面印出一行文字」的指令，這是所有程式的起點。

---

## 學習主題

### 主題 1：變數與型別

把 `Program.cs` 的內容全部換成以下程式碼，然後執行 `dotnet run`：

```csharp
// ── 整數（int）：用於數量
int quantity = 100;

// ── 小數（double）：一般浮點計算
double weight = 1.75;

// ── 高精度小數（decimal）：金額務必用這個！
decimal price = 1250.50m;   // 注意結尾有 m

// ── 文字（string）
string productName = "PCB 主板 A型";

// ── 布林（bool）：true 或 false
bool isActive = true;

// ── 輸出（$ 符號讓你在字串裡嵌入變數）
Console.WriteLine($"產品名稱：{productName}");
Console.WriteLine($"庫存數量：{quantity} 個");
Console.WriteLine($"單  價：{price:C}");     // :C 自動格式化成貨幣
Console.WriteLine($"是否啟用：{isActive}");
Console.WriteLine($"重    量：{weight:F2} kg");  // F2 = 顯示 2 位小數
```

> **重點**：`$"...{變數名}..."` 叫做**字串插值**，大括號內的變數值會自動帶入字串。

---

### 主題 2：條件判斷（if / else）

```csharp
int stockQuantity = 25;
int minimumStock = 50;

if (stockQuantity == 0)
{
    Console.WriteLine("❌ 庫存為零，立即補料！");
}
else if (stockQuantity < minimumStock)
{
    Console.WriteLine($"⚠  庫存不足（現有 {stockQuantity}，安全量 {minimumStock}）");
}
else
{
    Console.WriteLine($"✅ 庫存正常（現有 {stockQuantity}）");
}
```

> **試試看**：把 `stockQuantity` 改成 `0`、`30`、`100`，觀察三種不同輸出。

---

### 主題 3：迴圈（for / foreach）

```csharp
// for 迴圈：已知次數
Console.WriteLine("=== 今日生產批次 ===");
for (int i = 1; i <= 5; i++)
{
    string batchNo = $"BATCH-{DateTime.Now:yyyyMMdd}-{i:D3}";  // D3 補零：001、002...
    Console.WriteLine($"  批次編號：{batchNo}");
}

// foreach 迴圈：逐一遍歷陣列
string[] machines = { "CNC-01", "CNC-02", "SMT-01", "AOI-01", "PACK-01" };
Console.WriteLine("\n=== 設備清單 ===");
foreach (string machine in machines)
{
    Console.WriteLine($"  設備：{machine}");
}
```

---

### 主題 4：方法（Method）

把重複的邏輯包成方法，程式碼才整潔：

```csharp
// ── 定義方法
static double CalculateCompletionRate(int completed, int planned)
{
    if (planned == 0) return 0;
    return (double)completed / planned * 100;
}

static void PrintWorkOrderStatus(string orderNo, int completed, int planned)
{
    double rate = CalculateCompletionRate(completed, planned);
    string status = rate >= 100 ? "✅ 完工" : rate > 0 ? "🔄 進行中" : "⏳ 未開始";
    Console.WriteLine($"  [{orderNo}]  完工率：{rate:F1}%   {status}");
}

// ── 呼叫方法
Console.WriteLine("=== 工單進度 ===");
PrintWorkOrderStatus("WO-2024-001", 100, 100);
PrintWorkOrderStatus("WO-2024-002", 60,  100);
PrintWorkOrderStatus("WO-2024-003", 0,   50);
```

> **重點**：  
> - `static` 讓方法在 Console App 的頂層可以直接呼叫  
> - `rate >= 100 ? "..." : "..."` 是三元運算子，相當於簡短的 if/else

---

### 主題 5：List 集合

```csharp
// ── 建立 List（可動態增減的清單）
var productNames = new List<string>();

// ── 新增元素
productNames.Add("PCB 主板 A型");
productNames.Add("散熱風扇 60mm");
productNames.Add("電源供應器 500W");
productNames.Add("記憶體模組 8GB");

// ── 列出所有元素
Console.WriteLine($"共 {productNames.Count} 個產品：");
foreach (string name in productNames)
{
    Console.WriteLine($"  - {name}");
}

// ── 移除元素
productNames.Remove("散熱風扇 60mm");
Console.WriteLine($"\n移除後剩 {productNames.Count} 個");

// ── 用索引存取
Console.WriteLine($"第一個產品：{productNames[0]}");
```

---

### 補充：生成子（`yield`）與 LINQ 產生器範例

以下範例示範 C# 中常用的「生成子／產生序列」與 LINQ 用法，等價於 Python 的 generator 或 list comprehension：

- 同步生成子（`yield`）：延遲產生序列
```csharp
IEnumerable<string> GenerateWorkOrders()
{
    for (int i = 1; i <= 5; i++)
        yield return $"WO-{DateTime.Now:yyyyMMdd}-{i:D3}";
}

foreach (var wo in GenerateWorkOrders())
    Console.WriteLine(wo);
```

- LINQ 產生 List（像 Python 的 list comprehension）：
```csharp
var ids = new List<int> { 1, 2, 3, 4, 5 };
var oddWorkOrders = ids
    .Where(id => id % 2 == 1)
    .Select(id => $"WO-{id:D3}")
    .ToList(); // ToList() 會把延遲序列實體化成 List

foreach (var w in oddWorkOrders) Console.WriteLine(w);
```

- 由 List 產生 Dictionary（示範 ToDictionary）：
```csharp
var products = new List<string> { "PCB-A", "Fan-60mm", "PSU-500W" };
var productIndex = products
    .Select((name, idx) => new { name, idx })
    .ToDictionary(x => x.name, x => x.idx + 1);

Console.WriteLine(productIndex["Fan-60mm"]); // 2
```

- 非同步生成子（簡介，需 C# 8+ 與 async context）：
```csharp
async IAsyncEnumerable<int> GenAsync()
{
    for (int i = 0; i < 3; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}

await foreach (var n in GenAsync())
    Console.WriteLine(n);
```

提示：這些範例可複製到 `Program.cs` 測試；若只想建立延遲序列（不立即計算），不要呼叫 `ToList()`。


## 練習題

> 完成全部 5 題，才算完成 Project 01！  
> 建議把每道題的程式碼寫在同一個 `Program.cs`，用 `Console.WriteLine("─── 練習 X ───")` 分隔。

---

### 練習 1：庫存狀態顯示器

定義以下 3 個產品的名稱與庫存數量（用變數），對每個產品用 `if/else` 判斷並輸出：

| 庫存 | 輸出 |
|------|------|
| 0 | `[產品名] 🔴 缺料` |
| 1–49 | `[產品名] 🟡 庫存不足（現有 X）` |
| 50 以上 | `[產品名] 🟢 庫存正常（現有 X）` |

---

### 練習 2：工單編號產生器

用 `for` 迴圈產生今天日期的 10 個工單編號，格式：

```
WO-20240519-001
WO-20240519-002
...
WO-20240519-010
```

提示：取今天日期用 `DateTime.Now.ToString("yyyyMMdd")`

---

### 練習 3：完工率計算機

定義一個方法 `CalculateRate(int completed, int planned)`，  
呼叫它計算以下 5 筆工單的完工率並印出：

| 工單編號 | 完成 | 計畫 |
|---------|------|------|
| WO-001 | 100 | 100 |
| WO-002 | 75 | 100 |
| WO-003 | 0 | 80 |
| WO-004 | 50 | 50 |
| WO-005 | 30 | 200 |

---

### 練習 4：設備清單掃描

用 `string[]` 陣列存放 5 台設備名稱，  
用 `foreach` 全部列出，並在每行前面加上編號（從 1 開始）。

---

### 練習 5（綜合題）：生產日報

用 `List<string>` 存放今日完工的 4 個工單編號。  
輸出：

```
=== 今日生產日報（2024/05/19）===
工單總數：4
完工清單：
  1. WO-2024-001
  2. WO-2024-002
  3. WO-2024-003
  4. WO-2024-004
```

提示：取今天用 `DateTime.Now.ToString("yyyy/MM/dd")`，List 計數用 `.Count`

---

## 完成後的下一步

1. 更新 `Learning/CONTINUE_PROMPT.md` 的「目前進度」：
   ```
   目前在做：Project02 - C# OOP 物件導向
   上次完成：Project01 - 全部 5 個練習完成
   ```

2. 告訴 AI：「Project01 完成，進入 Project02」
